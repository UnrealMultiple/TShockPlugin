using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace DeathDrop;

[ApiVersion(2, 1)]
public class DeathDrop : TerrariaPlugin
{
    public static Random RandomGenerator = new Random();
    public static Configuration Config = null!;

    public override string Author => "大豆子，肝帝熙恩更新优化";
    public override string Description => GetString("怪物死亡随机和自定义掉落物品");
    public override string Name => System.Reflection.Assembly.GetExecutingAssembly().GetName().Name!;
    public override Version Version => new Version(1, 0, 6, 2);

    public DeathDrop(Main game) : base(game)
    {
    }

    public override void Initialize()
    {
        GeneralHooks.ReloadEvent += ReloadConfig;
        ServerApi.Hooks.NpcKilled.Register(this, this.NPCDead);
        LoadConfig();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GeneralHooks.ReloadEvent -= ReloadConfig;
            ServerApi.Hooks.NpcKilled.Deregister(this, this.NPCDead);
        }
        base.Dispose(disposing);
    }

    private static void LoadConfig()
    {
        Config = Configuration.Read(Configuration.FilePath);
        Config.Write(Configuration.FilePath);
    }

    private static void ReloadConfig(ReloadEventArgs args)
    {
        LoadConfig();
        args.Player?.SendSuccessMessage(GetString("[死亡掉落] 重新加载配置完毕。"));
    }

    private void NPCDead(NpcKilledEventArgs args)
    {
        var npc = args.npc;
        if (npc is null || Config is null)
        {
            return;
        }

        // 获取击杀者玩家（可能为 null）
        var player = npc.lastInteraction >= 0 && npc.lastInteraction != 255
            ? TShock.Players[npc.lastInteraction]
            : null;

        if (Config.EnableRandomDrops && Candorp(Config.RandomDropChance))
        {
            // 只取一次随机物品；取不到时不能 return，否则后面的自定义掉落也会被跳过
            var itemId = this.GetRandomItemIdFromGlobalConfig(Config);
            if (itemId > 0)
            {
                DropItem(npc, itemId, RandomAmount(Config.MinRandomDropAmount, Config.MaxRandomDropAmount), player);
            }
        }

        if (Config.EnableCustomDrops && Config.DeathDropSet is not null)
        {
            foreach (var monster in Config.DeathDropSet)
            {
                if (monster is null || monster.NPCID != npc.netID || !Candorp(monster.DropChance))
                {
                    continue;
                }

                var itemId = this.GetRandomItemIdFromMonsterConfig(monster);
                if (itemId > 0)
                {
                    DropItem(npc, itemId, RandomAmount(monster.RandomDropMinAmount, monster.RandomDropMaxAmount), player);
                }
            }
        }
    }

    private static void DropItem(NPC npc, int itemId, int stack, TSPlayer? player)
    {
        Item? item;
        try
        {
            item = TShock.Utils.GetItemById(itemId);
        }
        catch (Exception ex)
        {
            // 配置里写了非法物品 ID 时跳过，但要留下日志，否则运营分不清「ID 写错」和「其他查找失败」
            TShock.Log.Error($"[DeathDrop] 获取物品 {itemId} 失败，已跳过该掉落：{ex.Message}");
            return;
        }

        if (item is null || item.type <= 0 || stack <= 0)
        {
            return;
        }

        // 1.4.5.x 使用 (source, position, type, stack) 这一重载，避免 1.4.4 的旧签名在运行时找不到方法
        var itemNumber = Item.NewItem(
            null,
            new Microsoft.Xna.Framework.Vector2(npc.position.X + item.width / 2f, npc.position.Y + item.height / 2f),
            item.type,
            stack
        );

        // 只有当玩家不为 null 时才发送数据包
        if (player is null || itemNumber < 0)
        {
            return;
        }

        player.SendData(PacketTypes.SyncExtraValue, null, itemNumber);
        player.SendData(PacketTypes.ItemOwner, null, itemNumber);
        player.SendData(PacketTypes.TweakItem, null, itemNumber, 255f, 63f);
    }

    /// <summary>
    /// 配置里的最小值 / 最大值可能写反，这里做一次归一化，避免 Random.Next 抛异常。
    /// high + 1 用 long 计算，否则边界值 int.MaxValue 会溢出成 int.MinValue。
    /// </summary>
    private static int RandomAmount(int min, int max)
    {
        var low = Math.Max(1, Math.Min(min, max));
        var high = Math.Max(low, Math.Max(min, max));
        var exclusiveHigh = (long) high + 1;
        if (exclusiveHigh > int.MaxValue)
        {
            exclusiveHigh = int.MaxValue;
        }

        return RandomGenerator.Next(low, (int) exclusiveHigh);
    }

    private int GetRandomItemIdFromGlobalConfig(Configuration config)
    {
        if (config.FullRandomDrops)
        {
            return GetRandomAllowedItemId(config.FullRandomExcludedItems);
        }

        // 检查CommonRandomDrops列表是否非空
        if (config.CommonRandomDrops is not null && config.CommonRandomDrops.Count > 0)
        {
            var randomIndex = RandomGenerator.Next(config.CommonRandomDrops.Count);
            return config.CommonRandomDrops[randomIndex];
        }

        return 0;
    }

    private int GetRandomItemIdFromMonsterConfig(Configuration.Monster monster)
    {
        if (monster.FullRandomDrops)
        {
            return GetRandomAllowedItemId(monster.FullRandomExcludedItems);
        }

        if (monster.CommonRandomDrops is not null && monster.CommonRandomDrops.Count > 0)
        {
            var randomIndex = RandomGenerator.Next(monster.CommonRandomDrops.Count);
            return monster.CommonRandomDrops[randomIndex];
        }

        return 0;
    }

    private const int MaxRandomItemId = 5452;

    /// <summary>
    /// 从 1 ~ 5452 里随机挑一个没被排除的物品 ID。
    /// 如果排除列表覆盖了全部 ID，原来的 do/while 会永远抽不到可用 ID，
    /// 把 NPC 死亡处理卡死；这里先随机试若干次，再线性兜底，全排除时返回 0。
    /// </summary>
    private static int GetRandomAllowedItemId(IList<int>? excluded)
    {
        if (excluded is null || excluded.Count == 0)
        {
            return RandomGenerator.Next(1, MaxRandomItemId + 1);
        }

        for (var attempt = 0; attempt < 64; attempt++)
        {
            var itemId = RandomGenerator.Next(1, MaxRandomItemId + 1);
            if (!excluded.Contains(itemId))
            {
                return itemId;
            }
        }

        var start = RandomGenerator.Next(1, MaxRandomItemId + 1);
        for (var offset = 0; offset < MaxRandomItemId; offset++)
        {
            var itemId = ((start - 1 + offset) % MaxRandomItemId) + 1;
            if (!excluded.Contains(itemId))
            {
                return itemId;
            }
        }

        return 0;
    }

    /// <summary>
    /// probability 为 0 时必定不掉、为 100 时必定掉；原实现用 &lt;= 会让 0 也有 1% 的掉落率。
    /// </summary>
    private static bool Candorp(int probability)
    {
        if (probability <= 0)
        {
            return false;
        }

        if (probability >= 100)
        {
            return true;
        }

        return RandomGenerator.Next(100) < probability;
    }
}
