using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using TShockAPI;
using TShockAPI.Hooks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using TerrariaApi.Server;

namespace ShimmerItemReplace;

[ApiVersion(2, 1)]
public class ShimmerItemReplace : TerrariaPlugin
{
	internal static Config config = new Config();

	private object canShimmerHook;

	internal class RecipeBackup
	{
		public Item createItem;
		public Item[] requiredItem;
		public bool crimson;
		public bool corruption;
	}

	internal class CraftedBackup
	{
		public int crafted;
		public int crimson;
		public int corruption;
	}

	private static bool applied;
	private static int addedRecipesStart = -1;
	private static readonly Dictionary<int, int> TransformBackups = new Dictionary<int, int>();
	private static readonly Dictionary<int, CraftedBackup> CraftedBackups = new Dictionary<int, CraftedBackup>();
	internal static readonly Dictionary<int, RecipeBackup> ModifiedRecipes = new Dictionary<int, RecipeBackup>();

	internal static Func<bool>[] CanShimmerFuncs = new Func<bool>[ItemID.Count];

	private bool AddToReload;

	private Command Command;

	public override string Name => "ShimmerItemReplace";

	public override string Author => "yu、羽学";

	public override Version Version => new Version(1, 2, 2);

	public override string Description => "修改微光变换的物品";

	private bool appliedAfterWorld;

	public ShimmerItemReplace(Main game)
		: base(game)
	{
	}

	public override void Initialize()
	{
		if (!Directory.Exists(TShock.SavePath))
		{
			Directory.CreateDirectory(TShock.SavePath);
		}
		if (!File.Exists(Config.path))
		{
			File.WriteAllText(Config.path, JsonConvert.SerializeObject(new Config(), Formatting.Indented));
		}
		LoadConfig();
		if (config == null)
		{
			TShock.Log.ConsoleError("[ShimmerItemReplace] 配置文件转换失败，插件不会生效");
			return;
		}
		if (config.AddToReload)
		{
			AddToReload = true;
			GeneralHooks.ReloadEvent += ReloadConfig;
		}
		Command = new Command(config.CommandPermission, new CommandDelegate(Cmd), config.CommandNames);
		Commands.ChatCommands.Add(Command);
		InstallHook();
		ServerApi.Hooks.GamePostInitialize.Register(this, OnGamePostInitialize);
	}

	/// <summary>
	/// 通过反射装载 MonoMod 的 Hook，而不是直接引用程序集：
	/// 不同 TShock 整合包自带的 MonoMod.RuntimeDetour 版本号可能不同，编译期绑定版本会导致启动时 FileNotFoundException。
	/// 装载失败（例如运行平台不支持 detour）时只禁用「进度门槛」，不影响插件其它功能。
	/// </summary>
	private void InstallHook()
	{
		MethodInfo fromMethod = typeof(Item).GetMethod("CanShimmer", Type.EmptyTypes);
		MethodInfo toMethod = typeof(ShimmerItemReplace).GetMethod("CanShimmer", BindingFlags.Static | BindingFlags.Public);
		Type hookType = Assembly.Load("MonoMod.RuntimeDetour").GetType("MonoMod.RuntimeDetour.Hook", true);
		ConstructorInfo ctor = null;
		foreach (ConstructorInfo candidate in hookType.GetConstructors())
		{
			ParameterInfo[] parameters = candidate.GetParameters();
			// Hook 的主要构造函数是 (MethodBase source, MethodInfo target[, bool applyByDefault | DetourConfig? config])，
			// 参数越少越简单，优先选 (MethodBase, MethodInfo) 这个最短重载
			if (parameters.Length >= 2 && parameters[0].ParameterType == typeof(MethodBase) && parameters[1].ParameterType == typeof(MethodInfo))
			{
				if (ctor == null || parameters.Length < ctor.GetParameters().Length)
				{
					ctor = candidate;
				}
			}
		}
		object[] ctorArgs = new object[ctor.GetParameters().Length];
		ctorArgs[0] = fromMethod;
		ctorArgs[1] = toMethod;
		for (int i = 2; i < ctorArgs.Length; i++)
		{
			ctorArgs[i] = Type.Missing;
		}
		try
		{
			canShimmerHook = ctor.Invoke(ctorArgs);
			TShock.Log.ConsoleInfo("[ShimmerItemReplace] CanShimmer 钩子已装载");
		}
		catch (Exception ex)
		{
			TShock.Log.ConsoleError("[ShimmerItemReplace] CanShimmer 钩子装载失败，进度门槛不会生效: " + (ex.InnerException ?? ex).Message);
		}
	}

	private void OnGamePostInitialize(EventArgs args)
	{
		// 世界加载后配方表才完成初始化，这里补应用一次（插件初始化阶段配方表还是空的）
		if (!appliedAfterWorld)
		{
			appliedAfterWorld = true;
			if (config != null)
			{
				Load(TSPlayer.Server, false);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			// 卸载 / 热重载前先把本插件做过的改动还原，避免地图继续使用被改过的配方与微光表
			Reset(null);
			ServerApi.Hooks.GamePostInitialize.Deregister(this, OnGamePostInitialize);
			if (Command != null)
			{
				Commands.ChatCommands.Remove(Command);
			}
			if (canShimmerHook is IDisposable hookDisposable)
			{
				hookDisposable.Dispose();
			}
			canShimmerHook = null;
			if (AddToReload)
			{
				GeneralHooks.ReloadEvent -= ReloadConfig;
			}
		}
		base.Dispose(disposing);
	}

	private static void ReloadConfig(ReloadEventArgs args = null)
	{
		LoadConfig();
		if (applied)
		{
			Reset(null);
		}
		if (config != null && Recipe.numRecipes > 0)
		{
			Load(TSPlayer.Server, false);
		}
		(args?.Player ?? TSPlayer.Server).SendInfoMessage("[ShimmerItemReplace] 重新加载配置完毕。");
	}

	private static void LoadConfig()
	{
		config = Config.Read();
		if (config == null)
		{
			return;
		}
		ShowMess();
		config.Write();
	}

	private static void Load(TSPlayer ply, bool detailed = false)
	{
		ply ??= TSPlayer.Server;
		try
		{
			if (config == null)
			{
				ply.SendErrorMessage("配置文件转换失败");
				return;
			}
			if (!ValidateConfig(out string error))
			{
				ply.SendErrorMessage("配置有误，未应用任何修改:{0}", new object[1] { error });
				return;
			}
			if (Recipe.numRecipes <= 0)
			{
				ply.SendInfoMessage("配方表尚未初始化，世界加载后会自动应用");
				return;
			}
			ApplyTransforms(ply, detailed);
			ApplyRecipes(ply, detailed);
			applied = true;
			ply.SendInfoMessage("加载完成");
			ply.SendInfoMessage("当前配方数:{0}", new object[1] { Recipe.numRecipes - 1 });
		}
		catch (Exception ex)
		{
			ply.SendErrorMessage(ex.ToString());
			TShock.Log.Error(ex.ToString());
		}
	}

	/// <summary>
	/// 先把整份配置校验一遍，任何一条不合法就整份不应用，
	/// 避免出现「前面几条生效、后面越界抛异常」的半应用状态。
	/// </summary>
	private static bool ValidateConfig(out string error)
	{
		error = null;
		if (config.Replace != null)
		{
			foreach (TransformInfo info in config.Replace)
			{
				if (info == null)
				{
					continue;
				}
				if (info.srcType <= 0 || info.srcType >= ItemID.Count)
				{
					error = $"[微光物品转换表] 来源ID {info.srcType} 超出范围（应为 1 ~ {ItemID.Count - 1}）";
					return false;
				}
				if (!info.clear && (info.destType <= 0 || info.destType >= ItemID.Count))
				{
					error = $"[微光物品转换表] 来源ID {info.srcType} 的目标ID {info.destType} 超出范围（应为 1 ~ {ItemID.Count - 1}）";
					return false;
				}
				if (info.progress >= Progress.DownedFuncs.Length)
				{
					error = $"[微光物品转换表] 来源ID {info.srcType} 的进度值 {info.progress} 超出范围（应为 0 ~ {Progress.DownedFuncs.Length - 1}）";
					return false;
				}
			}
		}
		if (config.Recipe != null)
		{
			foreach (RecipeInfo info in config.Recipe)
			{
				if (info?.createItem == null || info.createItem.type <= 0 || info.createItem.type >= ItemID.Count)
				{
					error = $"[分解配方表] 合成物品ID {(info?.createItem?.type ?? 0)} 超出范围（应为 1 ~ {ItemID.Count - 1}）";
					return false;
				}
				if (info.progress >= Progress.DownedFuncs.Length)
				{
					error = $"[分解配方表] 合成物品 {info.createItem.type} 的进度值 {info.progress} 超出范围（应为 0 ~ {Progress.DownedFuncs.Length - 1}）";
					return false;
				}
				if (info.requiredItems != null)
				{
					foreach (ItemInfo item in info.requiredItems)
					{
						if (item == null)
						{
							continue;
						}
						if (item.type <= 0 || item.type >= ItemID.Count)
						{
							error = $"[分解配方表] 合成物品 {info.createItem.type} 的材料ID {item.type} 超出范围（应为 1 ~ {ItemID.Count - 1}）";
							return false;
						}
						if (item.stack <= 0)
						{
							error = $"[分解配方表] 合成物品 {info.createItem.type} 的材料ID {item.type} 数量必须大于 0";
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	private static void ApplyTransforms(TSPlayer ply, bool detailed)
	{
		foreach (TransformInfo transformInfo in config.Replace)
		{
			if (transformInfo == null)
			{
				continue;
			}
			int srcType = transformInfo.srcType;
			RecordTransform(srcType);
			if (transformInfo.clear)
			{
				ItemID.Sets.ShimmerTransformToItem[srcType] = -1;
				continue;
			}
			if (transformInfo.destType != -1)
			{
				ItemID.Sets.ShimmerTransformToItem[srcType] = transformInfo.destType;
				if (detailed)
				{
					ply.SendInfoMessage("Shimmer:{0} => {1}", Lang.GetItemNameValue(srcType), Lang.GetItemNameValue(transformInfo.destType));
				}
			}
			AddGate(srcType, transformInfo.progress);
		}
	}

	private static void ApplyRecipes(TSPlayer ply, bool detailed)
	{
		// 这里用配置条数做上限，不能用 Recipe.maxRequirements（那是单个配方的材料上限）
		for (int j = 0; j < config.Recipe.Length; j++)
		{
			RecipeInfo recipeInfo = config.Recipe[j];
			if (recipeInfo?.createItem == null)
			{
				continue;
			}
			recipeInfo.UpdateRecipe();
			AddGate(recipeInfo.createItem.type, recipeInfo.progress);
			if (detailed)
			{
				ply.SendInfoMessage("Recipe:{0}", Lang.GetItemNameValue(recipeInfo.createItem.type));
			}
		}
		Recipe.CreateRequiredItemQuickLookups();
		Recipe.UpdateWhichItemsAreCrafted();
		Recipe.UpdateMaterialFieldForAllRecipes();
		// 配方变了必须刷新微光分解表，否则再次 load 之前一直用旧索引
		ShimmerTransforms.UpdateRecipeSets();
	}

	/// <summary>
	/// 进度门槛按「与」叠加：同一个物品既有转换门槛又有分解门槛时，
	/// 两个条件都要满足，避免后者覆盖前者。
	/// </summary>
	private static void AddGate(int type, byte progress)
	{
		if (type <= 0 || type >= CanShimmerFuncs.Length || progress >= Progress.DownedFuncs.Length)
		{
			return;
		}
		Func<bool> func = Progress.DownedFuncs[progress];
		Func<bool> old = CanShimmerFuncs[type];
		CanShimmerFuncs[type] = ((old == null) ? func : (() => old() && func()));
	}

	private static void RecordTransform(int type)
	{
		if (type <= 0 || type >= ItemID.Sets.ShimmerTransformToItem.Length || TransformBackups.ContainsKey(type))
		{
			return;
		}
		TransformBackups[type] = ItemID.Sets.ShimmerTransformToItem[type];
	}

	internal static void RecordCrafted(int type)
	{
		if (type <= 0 || type >= ItemID.Sets.IsCrafted.Length || CraftedBackups.ContainsKey(type))
		{
			return;
		}
		CraftedBackup backup = new CraftedBackup();
		backup.crafted = ItemID.Sets.IsCrafted[type];
		backup.crimson = ItemID.Sets.IsCraftedCrimson[type];
		backup.corruption = ItemID.Sets.IsCraftedCorruption[type];
		CraftedBackups[type] = backup;
	}

	internal static void BeginAddingRecipe()
	{
		if (addedRecipesStart < 0)
		{
			addedRecipesStart = Recipe.numRecipes;
		}
	}

	/// <summary>
	/// 只还原本插件改过的内容（逐条记录的原值），不再整表复制启动快照，
	/// 避免把其他插件后来做的改动一起冲掉。
	/// </summary>
	internal static void Reset(TSPlayer ply)
	{
		foreach (KeyValuePair<int, int> item in TransformBackups)
		{
			if (item.Key > 0 && item.Key < ItemID.Sets.ShimmerTransformToItem.Length)
			{
				ItemID.Sets.ShimmerTransformToItem[item.Key] = item.Value;
			}
		}
		TransformBackups.Clear();
		Array.Fill(CanShimmerFuncs, null);
		if (!applied)
		{
			ply?.SendInfoMessage("尚未应用配置，无需重置");
			return;
		}
		foreach (KeyValuePair<int, RecipeBackup> item2 in ModifiedRecipes)
		{
			RestoreRecipe(item2.Key, item2.Value);
		}
		ModifiedRecipes.Clear();
		if (addedRecipesStart >= 0 && Recipe.numRecipes > addedRecipesStart)
		{
			Recipe.numRecipes = addedRecipesStart;
		}
		addedRecipesStart = -1;
		foreach (KeyValuePair<int, CraftedBackup> item3 in CraftedBackups)
		{
			int type = item3.Key;
			if (type > 0 && type < ItemID.Sets.IsCrafted.Length)
			{
				ItemID.Sets.IsCrafted[type] = item3.Value.crafted;
				ItemID.Sets.IsCraftedCrimson[type] = item3.Value.crimson;
				ItemID.Sets.IsCraftedCorruption[type] = item3.Value.corruption;
			}
		}
		CraftedBackups.Clear();
		if (Recipe.numRecipes > 0)
		{
			Recipe.CreateRequiredItemQuickLookups();
			Recipe.UpdateMaterialFieldForAllRecipes();
			ShimmerTransforms.UpdateRecipeSets();
		}
		applied = false;
		ply?.SendInfoMessage("重置完成");
	}

	internal static void BackupRecipe(int index)
	{
		if (ModifiedRecipes.ContainsKey(index) || index < 0 || index >= Main.recipe.Length)
		{
			return;
		}
		Recipe recipe = Main.recipe[index];
		RecipeBackup backup = new RecipeBackup();
		backup.createItem = recipe.createItem.Clone();
		backup.requiredItem = new Item[Recipe.maxRequirements];
		for (int i = 0; i < Recipe.maxRequirements; i++)
		{
			backup.requiredItem[i] = recipe.requiredItem[i].Clone();
		}
		backup.crimson = recipe.crimson;
		backup.corruption = recipe.corruption;
		ModifiedRecipes[index] = backup;
	}

	internal static void RestoreRecipe(int index, RecipeBackup backup)
	{
		if (index < 0 || index >= Main.recipe.Length)
		{
			return;
		}
		Recipe recipe = Main.recipe[index];
		recipe.createItem = backup.createItem;
		for (int i = 0; i < Recipe.maxRequirements; i++)
		{
			recipe.requiredItem[i] = backup.requiredItem[i];
		}
		recipe.crimson = backup.crimson;
		recipe.corruption = backup.corruption;
	}

	private static void Reload(TSPlayer ply, bool detailed = false)
	{
		LoadConfig();
		if (applied)
		{
			Reset(null);
		}
		Load(ply, detailed);
	}

	private void Cmd(CommandArgs args)
	{
		if (args.Parameters.Count == 0 || args.Parameters[0].Equals("help", StringComparison.OrdinalIgnoreCase))
		{
			SendHelp(args.Player);
			return;
		}
		switch (args.Parameters[0].ToLowerInvariant())
		{
		case "reset":
			Reset(args.Player);
			break;
		case "load":
			Load(args.Player, args.Parameters.Count > 1 && args.Parameters[1] == "-d");
			break;
		case "reload":
			Reload(args.Player, args.Parameters.Count > 1 && args.Parameters[1] == "-d");
			break;
		default:
			args.Player.SendErrorMessage("未知参数:{0}", new object[1] { args.Parameters[0] });
			SendHelp(args.Player);
			break;
		}
	}

	private static void SendHelp(TSPlayer ply)
	{
		string name = config.CommandNames[0];
		ply.SendInfoMessage("/{0} load [-d] 加载配置（-d 显示详细映射）", new object[1] { name });
		ply.SendInfoMessage("/{0} reset 还原为原版微光与配方", new object[1] { name });
		ply.SendInfoMessage("/{0} reload [-d] 重新读取配置文件并应用", new object[1] { name });
	}

	public static bool CanShimmer(Item item)
	{
		if (item == null)
		{
			return false;
		}
		Func<bool> func = (item.type >= 0 && item.type < CanShimmerFuncs.Length) ? CanShimmerFuncs[item.type] : null;
		if (func != null && !func())
		{
			// 配置的进度未达成：不满足，但也不跳过原版的其他限制
			return false;
		}
		int shimmerEquivalentType = item.GetShimmerEquivalentType();
		if (ShimmerTransforms.IsItemTransformLocked(shimmerEquivalentType))
		{
			return false;
		}
		if (shimmerEquivalentType == 560 && Main.slimeRain)
		{
			return false;
		}
		if ((shimmerEquivalentType != 4986 || NPC.unlockedSlimeRainbowSpawn) && ShimmerTransforms.GetTransformToItem(shimmerEquivalentType) <= 0 && !ShimmerTransforms.IsItemDecraftableAndIsDecraftUnlocked(item) && !ItemID.Sets.CommonCoin[shimmerEquivalentType])
		{
			return item.makeNPC > 0;
		}
		return true;
	}

	private static void ShowMess()
	{
		foreach (TransformInfo transformInfo in config.Replace)
		{
			transformInfo.Text = string.Empty;
			string value = (transformInfo.clear ? "并阻止原版转换" : "");
			if (string.IsNullOrEmpty(transformInfo.Text))
			{
				transformInfo.Text = $"{Progress.ProgMess(transformInfo.progress)} 将 《{Lang.GetItemNameValue((int)transformInfo.srcType)}》 转换为 《{Lang.GetItemNameValue((int)transformInfo.destType)}》{value}";
			}
		}
	}
}
