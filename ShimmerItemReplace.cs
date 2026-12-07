using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Newtonsoft.Json;
using TShockAPI;
using TShockAPI.Hooks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Items;
using Terraria.ID;
using Terraria.Localization;
using TerrariaApi.Server;

namespace ShimmerItemReplace;

internal class Config
{
	[JsonProperty("进度名称")]
	public string[] progressName = new string[4] { "无 0 | 史莱姆王 1 | 克眼 2 | 世吞克脑 3 | 蜂王 4 | 骷髅王 5 | 鹿角怪 6 | 困难模式(肉山) 7 | 史莱姆皇后 8 |", "任意机械BOSS 9 | 毁灭者 10 | 双子魔眼 11 | 机械骷髅王 12 | 世纪之花 13 | 石巨人 14 | 猪鲨 15 | 光女 16 |", "教徒 17 | 日耀柱 18 | 星云柱 19 | 星璇柱 20 | 星尘柱 21 | 月总 22 | 衰木 23 | 南瓜王 24 | 常绿尖叫怪 25 |", "圣诞坦克 26 | 冰雪女王 27 | 四柱 28 | 血月小丑 29 | 哥布林入侵 30 | 海盗入侵 31 | 火星暴乱 32" };

	[JsonProperty("添加重载事件:/reload")]
	public bool AddToReload = true;

	[JsonProperty("指令名称")]
	public string[] CommandNames = new string[1] { "sirc" };

	[JsonProperty("指令权限")]
	public string CommandPermission = "sirc.admin";

	[JsonProperty("微光物品转换表")]
	public TransformInfo[] Replace = new TransformInfo[97]
	{
		new TransformInfo(1326, 5335, 22),
		new TransformInfo(779, 5134, 22),
		new TransformInfo(3031, 5364, 22),
		new TransformInfo(5364, 3031, 22),
		new TransformInfo(1533, 1156, 13),
		new TransformInfo(1534, 1571, 13),
		new TransformInfo(1535, 1569, 13),
		new TransformInfo(1536, 1260, 13),
		new TransformInfo(1537, 1572, 13),
		new TransformInfo(4714, 4607, 13),
		new TransformInfo(364, 174, 7),
		new TransformInfo(999, 182, 0),
		new TransformInfo(100, 57, 3),
		new TransformInfo(101, 57, 3),
		new TransformInfo(101, 57, 3),
		new TransformInfo(56, 880, 0),
		new TransformInfo(880, 56, 0),
		new TransformInfo(393, 18, 0),
		new TransformInfo(18, 393, 0),
		new TransformInfo(3118, 3084, 0),
		new TransformInfo(3084, 3095, 5),
		new TransformInfo(3095, 3118, 0),
		new TransformInfo(3119, 3102, 0),
		new TransformInfo(3102, 3099, 0),
		new TransformInfo(3099, 3119, 0),
		new TransformInfo(4263, 4819, 0),
		new TransformInfo(4819, 4263, 0),
		new TransformInfo(899, 900, 14),
		new TransformInfo(900, 899, 14),
		new TransformInfo(5043, 5326, 0),
		new TransformInfo(5326, 5043, 0),
		new TransformInfo(4442, 2292, 0),
		new TransformInfo(2292, 4325, 0),
		new TransformInfo(4325, 4442, 0),
		new TransformInfo(5132, 4361, 0),
		new TransformInfo(4361, 5132, 0),
		new TransformInfo(3052, 3053, 7),
		new TransformInfo(3053, 3054, 7),
		new TransformInfo(3054, 3052, 7),
		new TransformInfo(554, 535, 7),
		new TransformInfo(535, 554, 7),
		new TransformInfo(517, 3209, 7),
		new TransformInfo(3209, 517, 7),
		new TransformInfo(682, 1265, 7),
		new TransformInfo(1265, 682, 7),
		new TransformInfo(3029, 3030, 7),
		new TransformInfo(3030, 3029, 7),
		new TransformInfo(3835, 3854, 7),
		new TransformInfo(3854, 3836, 7),
		new TransformInfo(3836, 3823, 7),
		new TransformInfo(3823, 3835, 7),
		new TransformInfo(527, 528, 7),
		new TransformInfo(528, 527, 7),
		new TransformInfo(3783, 2161, 7),
		new TransformInfo(2161, 3783, 7),
		new TransformInfo(1332, 522, 7),
		new TransformInfo(522, 1332, 7),
		new TransformInfo(1330, 68, 0),
		new TransformInfo(68, 1330, 0),
		new TransformInfo(2887, 60, 0),
		new TransformInfo(60, 2887, 0),
		new TransformInfo(53, 3201, 0),
		new TransformInfo(3201, 53, 0),
		new TransformInfo(857, 987, 0),
		new TransformInfo(987, 857, 0),
		new TransformInfo(950, 3017, 0),
		new TransformInfo(3017, 950, 0),
		new TransformInfo(319, 320, 0),
		new TransformInfo(320, 319, 0),
		new TransformInfo(69, 209, 0),
		new TransformInfo(209, 69, 0),
		new TransformInfo(208, 223, 0),
		new TransformInfo(223, 208, 0),
		new TransformInfo(86, 1329, 3),
		new TransformInfo(1329, 86, 3),
		new TransformInfo(662, 4392, 13),
		new TransformInfo(4392, 662, 13),
		new TransformInfo(1513, 938, 13),
		new TransformInfo(362, 5070, 0),
		new TransformInfo(5070, 362, 0),
		new TransformInfo(59, 2171, 0),
		new TransformInfo(2171, 59, 0),
		new TransformInfo(54, 3200, 0),
		new TransformInfo(3200, 54, 0),
		new TransformInfo(977, 963, 13),
		new TransformInfo(963, 977, 13),
		new TransformInfo(953, 975, 0),
		new TransformInfo(975, 953, 0),
		new TransformInfo(3814, 3813, 3),
		new TransformInfo(3813, 3814, 3),
		new TransformInfo(4827, 4423, 0),
		new TransformInfo(4423, 4827, 0),
		new TransformInfo(1141, 2767, 9),
		new TransformInfo(2214, 2215, 0),
		new TransformInfo(2215, 2216, 0),
		new TransformInfo(2216, 2217, 0),
		new TransformInfo(2217, 2214, 0)
	};

	[JsonProperty("分解配方表")]
	public RecipeInfo[] Recipe = Array.Empty<RecipeInfo>();

	public static readonly string path = Path.Combine(TShock.SavePath, "ShimmerItemReplace.json");

	public void SetDefault()
	{
	}

	public void Write()
	{
		string contents = JsonConvert.SerializeObject((object)this, Formatting.Indented);
		File.WriteAllText(path, contents);
	}

	public static Config Read()
	{
		if (!File.Exists(path))
		{
			Config config = new Config();
			config.SetDefault();
			new Config().Write();
			return config;
		}
		return JsonConvert.DeserializeObject<Config>(File.ReadAllText(path));
	}
}
public class TransformInfo
{
	[JsonProperty("来源ID")]
	public short srcType = -1;

	[JsonProperty("目标ID")]
	public short destType = -1;

	[JsonProperty("进度值")]
	public byte progress;

	[JsonProperty("阻止转换")]
	public bool clear;

	[JsonProperty("自动备注")]
	public string Text = string.Empty;

	public TransformInfo()
	{
	}

	public TransformInfo(short stype, short dtype, byte prog = 0, bool c = false)
	{
		srcType = stype;
		destType = dtype;
		progress = prog;
		clear = c;
	}
}

public class RecipeInfo
{
	[JsonProperty("进度值")]
	public byte progress;

	[JsonProperty("合成物品")]
	public ItemInfo createItem = new ItemInfo();

	[JsonProperty("合成材料")]
	public ItemInfo[] requiredItems = Array.Empty<ItemInfo>();

	[JsonProperty("需要猩红")]
	public bool crimson;

	[JsonProperty("需要腐化")]
	public bool corruption;

	[JsonProperty("需要工作台")]
	public int requiredTile = -1;

	public RecipeInfo()
	{
	}

	public RecipeInfo(byte progress, ItemInfo createItem, ItemInfo[] requiredItems, int requiredTile, bool crimson, bool corruption)
	{
		this.progress = progress;
		this.createItem = createItem;
		this.requiredItems = requiredItems ?? Array.Empty<ItemInfo>();
		this.requiredTile = requiredTile;
		this.crimson = crimson;
		this.corruption = corruption;
	}

	private void AddRecipe()
	{
		if (Recipe.numRecipes >= Recipe.maxRecipes)
		{
			return;
		}
		// 添加配方只需要写入 Recipe.currentRecipe，随后由 ApplyRecipes 统一刷新派生表。
		// 注意：服务端绝对不能调用 Recipe.UpdateRecipeList()，那是客户端 GUI 专用逻辑，
		// 在服务端调用会越界写导致 "*** stack smashing detected ***" 直接崩服。
		ShimmerItemReplace.BeginAddingRecipe();
		ShimmerItemReplace.RecordCrafted(createItem.type);
		ChangeRecipe(Recipe.currentRecipe);
		Recipe.AddRecipe();
	}

	private void ModifyRecipe(int decraftingRecipeIndex)
	{
		if (decraftingRecipeIndex < 0 || decraftingRecipeIndex >= Recipe.numRecipes)
		{
			return;
		}
		ShimmerItemReplace.BackupRecipe(decraftingRecipeIndex);
		ShimmerItemReplace.RecordCrafted(createItem.type);
		Recipe val = Main.recipe[decraftingRecipeIndex];
		ChangeRecipe(val);
		for (int i = Math.Min(Recipe.maxRequirements, requiredItems.Length); i < Recipe.maxRequirements; i++)
		{
			if (val.requiredItem[i].type != 0)
			{
				val.requiredItem[i] = new Item();
			}
		}
	}

	public void UpdateRecipe()
	{
		int num = ShimmerTransforms.GetDecraftingRecipeIndex((ItemID.Sets.ShimmerCountsAsItem[createItem.type] != -1) ? ItemID.Sets.ShimmerCountsAsItem[createItem.type] : createItem.type);
		if (num == -1)
		{
			AddRecipe();
			return;
		}
		bool flag = false;
		if (crimson)
		{
			num = ItemID.Sets.IsCraftedCrimson[createItem.type];
			if (num == -1)
			{
				AddRecipe();
				flag = true;
			}
		}
		if (corruption)
		{
			num = ItemID.Sets.IsCraftedCorruption[createItem.type];
			if (num == -1 && !flag)
			{
				AddRecipe();
				flag = true;
			}
		}
		if (!flag)
		{
			ModifyRecipe(num);
		}
	}

	private void ChangeRecipe(Recipe recipe)
	{
		recipe.createItem.SetDefaults(createItem.type, null);
		recipe.createItem.stack = createItem.stack;
		for (int i = 0; i < Math.Min(Recipe.maxRequirements, requiredItems.Length); i++)
		{
			recipe.requiredItem[i].SetDefaults(requiredItems[i].type, null);
			recipe.requiredItem[i].stack = requiredItems[i].stack;
		}
		recipe.crimson = crimson;
		recipe.corruption = corruption;
		if (requiredTile >= 0)
		{
			recipe.requiredTile = requiredTile;
		}
	}
}

public class ItemInfo
{
	[JsonProperty("物品ID")]
	public int type;

	[JsonProperty("物品数量")]
	public int stack = 1;
}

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

	internal static Func<bool>[] DownedFuncs = new Func<bool>[33]
	{
		() => true,
		() => NPC.downedSlimeKing,
		() => NPC.downedBoss1,
		() => NPC.downedBoss2,
		() => NPC.downedQueenBee,
		() => NPC.downedBoss3,
		() => NPC.downedDeerclops,
		() => Main.hardMode,
		() => NPC.downedQueenSlime,
		() => NPC.downedMechBossAny,
		() => NPC.downedMechBoss1,
		() => NPC.downedMechBoss2,
		() => NPC.downedMechBoss3,
		() => NPC.downedPlantBoss,
		() => NPC.downedGolemBoss,
		() => NPC.downedFishron,
		() => NPC.downedEmpressOfLight,
		() => NPC.downedAncientCultist,
		() => NPC.downedTowerSolar,
		() => NPC.downedTowerNebula,
		() => NPC.downedTowerVortex,
		() => NPC.downedTowerStardust,
		() => NPC.downedMoonlord,
		() => NPC.downedHalloweenTree,
		() => NPC.downedHalloweenKing,
		() => NPC.downedChristmasTree,
		() => NPC.downedChristmasSantank,
		() => NPC.downedChristmasIceQueen,
		() => NPC.downedTowers,
		() => NPC.downedClown,
		() => NPC.downedGoblins,
		() => NPC.downedPirates,
		() => NPC.downedMartians
	};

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
		try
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
				TSPlayer.Server.SendErrorMessage("配置文件转换失败");
				return;
			}
			if (config.AddToReload)
			{
				AddToReload = true;
				GeneralHooks.ReloadEvent += ReloadConfig;
			}
			Command = new Command(config.CommandPermission, new CommandDelegate(Cmd), config.CommandNames);
		}
		catch (Exception ex)
		{
			TShock.Log.Error(ex.ToString());
			Console.WriteLine(ex.ToString());
		}
	}

	public override void Initialize()
	{
		Command ??= new Command("sirc.admin", new CommandDelegate(Cmd), new string[1] { "sirc" });
		Commands.ChatCommands.Add(Command);
		InstallHook();
		ServerApi.Hooks.GamePostInitialize.Register(this, OnGamePostInitialize);
	}

	private void OnGamePostInitialize(EventArgs args)
	{
		// 世界加载后配方表才完成初始化，这里补应用一次（插件构造函数阶段配方表还是空的）
		if (!appliedAfterWorld)
		{
			appliedAfterWorld = true;
			if (config != null)
			{
				Load(TSPlayer.Server, false);
			}
		}
	}

	/// <summary>
	/// 用反射去装载 MonoMod.RuntimeDetour 的 Hook。
	/// 不能直接引用该程序集：不同 TShock 版本自带的 MonoMod.RuntimeDetour 程序集版本号不同，
	/// 直接引用会在启动时抛 FileNotFoundException（Could not load file or assembly 'MonoMod.RuntimeDetour, Version=...'）。
	/// </summary>
	private void InstallHook()
	{
		MethodInfo fromMethod = typeof(Item).GetMethod("CanShimmer", Type.EmptyTypes);
		if (fromMethod == null)
		{
			throw new InvalidOperationException("Cannot find Item.CanShimmer method");
		}
		MethodInfo toMethod = typeof(ShimmerItemReplace).GetMethod("CanShimmer", BindingFlags.Static | BindingFlags.Public);

		Assembly monoMod = FindMonoModRuntimeDetour();
		if (monoMod == null)
		{
			TShock.Log.ConsoleError("[ShimmerItemReplace] 未找到 MonoMod.RuntimeDetour.dll，进度门槛（CanShimmer 钩子）将不会生效；请确认 TShock 自带的 MonoMod 系列 dll 在 ServerPlugins 里。");
			return;
		}
		Type hookType = monoMod.GetType("MonoMod.RuntimeDetour.Hook", false);
		ConstructorInfo ctor = hookType?.GetConstructor(new Type[2] { typeof(MethodBase), typeof(MethodBase) });
		if (ctor == null)
		{
			TShock.Log.ConsoleError("[ShimmerItemReplace] MonoMod.RuntimeDetour 版本不兼容（找不到 Hook(MethodBase, MethodBase)），进度门槛将不会生效。");
			return;
		}
		canShimmerHook = ctor.Invoke(new object[2] { fromMethod, toMethod });
	}

	private static Assembly FindMonoModRuntimeDetour()
	{
		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
		{
			if (assembly.GetName().Name == "MonoMod.RuntimeDetour")
			{
				return assembly;
			}
		}
		string baseDir = Path.GetDirectoryName(typeof(ShimmerItemReplace).Assembly.Location);
		if (!string.IsNullOrEmpty(baseDir))
		{
			string path = Path.Combine(baseDir, "MonoMod.RuntimeDetour.dll");
			if (File.Exists(path))
			{
				try
				{
					return Assembly.LoadFrom(path);
				}
				catch (Exception ex)
				{
					TShock.Log.Warn("[ShimmerItemReplace] 加载 MonoMod.RuntimeDetour.dll 失败:" + ex.Message);
				}
			}
		}
		try
		{
			return Assembly.Load("MonoMod.RuntimeDetour");
		}
		catch
		{
			return null;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			// 卸载 / 热重载前先把本插件做过的改动还原，避免地图继续使用被改过的配方与微光表
			try
			{
				Reset(null);
			}
			catch (Exception ex)
			{
				TShock.Log.Error(ex.ToString());
			}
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
				if (info.progress >= DownedFuncs.Length)
				{
					error = $"[微光物品转换表] 来源ID {info.srcType} 的进度值 {info.progress} 超出范围（应为 0 ~ {DownedFuncs.Length - 1}）";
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
				if (info.progress >= DownedFuncs.Length)
				{
					error = $"[分解配方表] 合成物品 {info.createItem.type} 的进度值 {info.progress} 超出范围（应为 0 ~ {DownedFuncs.Length - 1}）";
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
		TransformInfo[] replace = config.Replace;
		foreach (TransformInfo transformInfo in replace)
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
		// 配方变了必须刷新微光分解表，否则 /sirc reset / 再次 load 之前一直用旧索引
		ShimmerTransforms.UpdateRecipeSets();
	}

	/// <summary>
	/// 进度门槛按「与」叠加：同一个物品既有转换门槛又有分解门槛时，
	/// 两个条件都要满足，避免后者覆盖前者。
	/// </summary>
	private static void AddGate(int type, byte progress)
	{
		if (type <= 0 || type >= CanShimmerFuncs.Length || progress >= DownedFuncs.Length)
		{
			return;
		}
		Func<bool> func = DownedFuncs[progress];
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
		ply.SendInfoMessage("/{0} load [-d] 加载配置（-d 显示详细映射）", new object[1] { config.CommandNames[0] });
		ply.SendInfoMessage("/{0} reset 还原为原版微光与配方", new object[1] { config.CommandNames[0] });
		ply.SendInfoMessage("/{0} reload [-d] 重新读取配置文件并应用", new object[1] { config.CommandNames[0] });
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
		TransformInfo[] replace = config.Replace;
		foreach (TransformInfo transformInfo in replace)
		{
			transformInfo.Text = string.Empty;
			string value = (transformInfo.clear ? "并阻止原版转换" : "");
			if (string.IsNullOrEmpty(transformInfo.Text))
			{
				transformInfo.Text = $"{ProgMess(transformInfo.progress)} 将 《{Lang.GetItemNameValue((int)transformInfo.srcType)}》 转换为 《{Lang.GetItemNameValue((int)transformInfo.destType)}》{value}";
			}
		}
	}

	public static string ProgMess(byte prog)
	{
		return prog switch
		{
			0 => "无条件", 
			1 => "击败史王", 
			2 => "击败克眼", 
			3 => "击败世吞克脑", 
			4 => "击败蜂王", 
			5 => "击败骷髅王", 
			6 => "击败鹿角怪", 
			7 => "击败血肉墙", 
			8 => "击败史莱姆皇后", 
			9 => "击败任意机械BOSS", 
			10 => "击败毁灭者", 
			11 => "击败双子眼", 
			12 => "击败机械骷髅王", 
			13 => "击败世花", 
			14 => "击败石巨人", 
			15 => "击败猪鲨", 
			16 => "击败光女", 
			17 => "击败教徒", 
			18 => "击败日耀柱", 
			19 => "击败星云柱", 
			20 => "击败星璇柱", 
			21 => "击败星尘柱", 
			22 => "击败月总", 
			23 => "击败衰木", 
			24 => "击败南瓜王", 
			25 => "击败常绿尖叫怪", 
			26 => "击败圣诞坦克", 
			27 => "击败冰雪女王", 
			28 => "击败四柱", 
			29 => "击败血月小丑", 
			30 => "击败哥布林入侵", 
			31 => "击败海盗入侵", 
			32 => "击败火星暴乱", 
			_ => string.Empty, 
		};
	}
}
