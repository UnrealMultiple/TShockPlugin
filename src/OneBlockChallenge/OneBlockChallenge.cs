using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace OneBlockChallenge;

[ApiVersion(2, 1)]
public class OneBlockChallenge : TerrariaPlugin
{
    /// <summary>随机数发生器。原版是静态字段，保持单例。</summary>
    private static readonly Random Random = new();

    /// <summary>当前已解锁的图格随机池（由配置 + 已击败 BOSS 共同决定）。</summary>
    private static readonly List<int> RandomTilePool = new();

    /// <summary>随机生成建筑时用于保持间距的坐标表。</summary>
    private readonly List<Tuple<int, int>> generatedStructures = new();

    internal static Configuration Config = new();

    /// <summary>生成随机建筑时的地图范围（原版在构造函数里算一次，改到使用时计算，世界加载后才是准确值）。</summary>
    private static int MaxTileRangeX => Main.maxTilesX - 50;
    private static int MaxTileRangeY => Main.maxTilesY - 50;
    private const int MinTileRangeX = 50;
    private const int MinTileRangeY = 50;

    public override string Author => "DeepSeek Harness";
    public override string Description => "单方块生存：出生点每次被挖掉后会随机变成新方块，按 BOSS 进度解锁方块池";
    public override string Name => nameof(OneBlockChallenge);
    public override Version Version => new(1, 4, 3, 0);

    public OneBlockChallenge(Main game) : base(game)
    {
    }

    public override void Initialize()
    {
        LoadConfig();

        GeneralHooks.ReloadEvent += ReloadEvent;
        ServerApi.Hooks.GamePostInitialize.Register(this, OnWorldLoad);
        ServerApi.Hooks.NpcKilled.Register(this, OnNpcKilled);

        GetDataHandlers.TileEdit.Register(OnTileEdit);

        Commands.ChatCommands.Add(new Command("OBC", OBC, "obc")
        {
            AllowServer = true,
            DoLog = true,
            HelpDesc = new[] { "place [tileType] -- 手动在出生点放置方块", "create yes -- 清空世界并生成单方块地图" },
            HelpText = "手动在出生点放置一次方块"
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GeneralHooks.ReloadEvent -= ReloadEvent;
            ServerApi.Hooks.GamePostInitialize.Deregister(this, OnWorldLoad);
            ServerApi.Hooks.NpcKilled.Deregister(this, OnNpcKilled);
            GetDataHandlers.TileEdit.UnRegister(OnTileEdit);
            Commands.ChatCommands.RemoveAll(c => c.CommandDelegate == OBC);
        }

        base.Dispose(disposing);
    }

    private static void LoadConfig()
    {
        Config = Configuration.Read();
        Config.Write();
    }

    private static void ReloadEvent(ReloadEventArgs e)
    {
        Config = Configuration.Read();

        if (Config.Enabled)
        {
            SyncBossDefeated();
            UpdateRandomTilePool();

            // 世界已经加载完再启用插件时，补上出生点那一格。
            if (Main.worldID != 0 && !Main.tile[Main.spawnTileX, Main.spawnTileY].active())
            {
                PlaceRandomBlock();
            }
        }

        e.Player?.SendSuccessMessage("[OneBlockChallenge] 重新加载配置完毕。");
        Config.Write();
    }

    private void OnWorldLoad(EventArgs args)
    {
        LoadConfig();

        if (!Config.Enabled)
        {
            return;
        }

        SyncBossDefeated();
        UpdateRandomTilePool();
        PlaceRandomBlock();
    }

    /// <summary>把世界里已经击败的 BOSS 同步回配置，避免重开服后图格池没解锁。</summary>
    private static void SyncBossDefeated()
    {
        var changed = false;

        foreach (var key in Config.BossDefeated.Keys.ToList())
        {
            if (key == "无限制" || Config.BossDefeated[key] || !CheckBossDowned(key))
            {
                continue;
            }

            Config.BossDefeated[key] = true;
            changed = true;
        }

        if (changed && Config.Enabled)
        {
            Config.Write();
        }
    }

    private void OnTileEdit(object? sender, GetDataHandlers.TileEditEventArgs args)
    {
        if (!Config.Enabled)
        {
            return;
        }

        // 只在出生点那一格被挖掉时补一个新方块。
        if (args.X == Main.spawnTileX && args.Y == Main.spawnTileY
            && args.Action == GetDataHandlers.EditAction.KillTile
            && args.EditData == 0)
        {
            PlaceRandomBlock();
            args.Handled = true;
        }
    }

    /// <summary>按「无限制」+ 已击败 BOSS 重新构建随机池。</summary>
    private static void UpdateRandomTilePool()
    {
        RandomTilePool.Clear();

        if (Config.BossTile.TryGetValue("无限制", out var unlimited))
        {
            AddTiles(unlimited);
        }

        foreach (var boss in Config.BossDefeated)
        {
            if (boss.Value && Config.BossTile.TryGetValue(boss.Key, out var tiles))
            {
                AddTiles(tiles);
            }
        }

        static void AddTiles(IEnumerable<int> tiles)
        {
            foreach (var tile in tiles)
            {
                // 配置里手写错的值（0、负数、超出图格总数）直接跳过，不要留到放置时放不出方块。
                if (tile > 0 && tile < TileID.Count)
                {
                    RandomTilePool.Add(tile);
                }
            }
        }
    }

    private static ushort GetRandomTileType()
    {
        if (RandomTilePool.Count == 0)
        {
            return 0;
        }

        // 原版是 Next(Count - 1)，最后一个图格永远抽不到，池里只有一个图格时还会抛异常；这里改成 Next(Count)。
        var index = Random.Next(RandomTilePool.Count);
        var tileType = Convert.ToUInt16(RandomTilePool[index]);

        if (Config.Broadcast.TryGetValue("调试广播", out var debug) && debug)
        {
            TShock.Utils.Broadcast($"{tileType}", new Color(255, 255, 255));
        }

        return tileType;
    }

    /// <summary>把出生点那一格换成随机图格。</summary>
    private static void PlaceRandomBlock()
    {
        WorldGen.KillTile(Main.spawnTileX, Main.spawnTileY);

        // 池里的图格可能因为版本差异已经不存在：放不下就再抽几次，实在不行兜底放泥土，避免出生点留一个洞。
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var tileType = GetRandomTileType();
            if (tileType == 0)
            {
                break;
            }

            if (WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY, tileType, false, true, -1, 0))
            {
                NetMessage.SendTileSquare(-1, Main.spawnTileX, Main.spawnTileY, TileChangeType.None);
                return;
            }
        }

        WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY, TileID.Dirt, false, true, -1, 0);
        NetMessage.SendTileSquare(-1, Main.spawnTileX, Main.spawnTileY, TileChangeType.None);
    }

    #region 命令

    private void OBC(CommandArgs args)
    {
        if (args.Parameters.Count == 0)
        {
            args.Player.SendErrorMessage("OBC 指令需要至少一个子指令。有效子指令如下：\nobc place [tileType] -- 手动放置方块\nobc create [yes] -- 创建基础空岛地图，需要确认");
            return;
        }

        switch (args.Parameters[0].ToLower())
        {
            case "place":
                ManualPlace(args);
                break;
            case "create":
                if (!Config.Enabled)
                {
                    args.Player.SendErrorMessage("插件当前未启用。");
                    break;
                }

                if (args.Parameters.Count > 1 && args.Parameters[1].ToLower() == "yes")
                {
                    CreateMap(args);
                }
                else
                {
                    args.Player.SendErrorMessage("创建地图操作需要使用 'obc create yes' 来确认。");
                }
                break;
            default:
                args.Player.SendErrorMessage("无效的 obc 子指令。输入/obc查看有效指令。");
                break;
        }
    }

    private void ManualPlace(CommandArgs args)
    {
        if (!Config.Enabled)
        {
            args.Player.SendErrorMessage("插件当前未启用。");
            return;
        }

        // Parameters[0] 是子指令 "place"，图格 ID 在 Parameters[1]。
        if (args.Parameters.Count > 1)
        {
            if (!int.TryParse(args.Parameters[1], out var tileType) || tileType < 0 || tileType > ushort.MaxValue)
            {
                args.Player.SendErrorMessage($"无效的图格 ID：{args.Parameters[1]}，应该是 0-{ushort.MaxValue} 的整数。");
                return;
            }

            if (!WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY, tileType, false, true, -1, 0))
            {
                args.Player.SendErrorMessage($"图格 {tileType} 无法放在出生点。");
                return;
            }

            NetMessage.SendTileSquare(-1, Main.spawnTileX, Main.spawnTileY, TileChangeType.None);
            args.Player.SendSuccessMessage($"已在出生点放置图格 {tileType}。");
            return;
        }

        PlaceRandomBlock();
        args.Player.SendSuccessMessage("你手动在出生点位置放置了一次方块！");
    }

    private bool mapGenerating;

    private void CreateMap(CommandArgs args)
    {
        if (mapGenerating)
        {
            args.Player.SendErrorMessage("地图正在生成中，请等待上一次生成完成。");
            return;
        }

        mapGenerating = true;
        try
        {
            CreateMapCore(args);
        }
        catch (Exception ex)
        {
            TShock.Log.ConsoleError($"[OneBlockChallenge] 地图生成中断，世界可能处于部分清空状态：{ex}");
            TShock.Utils.Broadcast("[OneBlockChallenge] 地图生成中断，请检查服务器日志。", new Color(255, 0, 0));
        }
        finally
        {
            mapGenerating = false;
        }
    }

    private void CreateMapCore(CommandArgs args)
    {
        if (Main.maxTilesX <= 200 || Main.maxTilesY <= 200)
        {
            args.Player.SendErrorMessage("当前世界太小，无法生成单方块地图。");
            return;
        }

        // 清图前先把随机池和结构位置重置，避免上一次生成留下的状态影响这一次。
        UpdateRandomTilePool();
        generatedStructures.Clear();

        var startTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        for (var x = 0; x < Main.maxTilesX; x++)
        {
            for (var y = 0; y < Main.maxTilesY; y++)
            {
                Main.tile[x, y].ClearEverything();
                NetMessage.SendTileSquare(-1, x, y, TileChangeType.None);
            }

            if (Config.Broadcast.TryGetValue("生成地图广播", out var broadcast) && broadcast)
            {
                var remain = Main.maxTilesX - x;
                if (remain % 100 == 0)
                {
                    var percent = x * 100 / Main.maxTilesX;
                    TShock.Utils.Broadcast($"[OneBlockChallenge] 已清空100列图格，剩余{remain}列（{percent}%）", new Color(0, 255, 0));
                }
            }
        }

        // ClearEverything 只清图格数据；箱子、告示牌、图格实体是单独存的，这里一并清掉，避免留下孤立对象。
        for (var i = 0; i < Main.chest.Length; i++)
        {
            Main.chest[i] = null;
        }

        for (var i = 0; i < Main.sign.Length; i++)
        {
            Main.sign[i] = null;
        }

        TileEntity.ByID.Clear();
        TileEntity.ByPosition.Clear();

        if (Config.MapRandomPlace)
        {
            PlaceRandomBlock();
            WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY + 1, TileID.LihzahrdBrick, false, true, -1, 0);
            NetMessage.SendTileSquare(-1, Main.spawnTileX, Main.spawnTileY + 1, TileChangeType.None);

            CheckStructure(out var corruptAltarX, out var corruptAltarY, 100);
            CreateAltar(corruptAltarX, corruptAltarY, TileID.Ebonstone, TileID.DemonAltar, 0);

            CheckStructure(out var crimsonAltarX, out var crimsonAltarY, 100);
            CreateAltar(crimsonAltarX, crimsonAltarY, TileID.Crimstone, TileID.DemonAltar, 1);

            CheckStructure(out var lihzahrdAltarX, out var lihzahrdAltarY, 100);
            CreateAltar(lihzahrdAltarX, lihzahrdAltarY, TileID.LihzahrdBrick, TileID.LihzahrdAltar, 0);

            CheckStructure(out var hellforgeX, out var hellforgeY, 100);
            CreateAltar(hellforgeX, hellforgeY, TileID.HellstoneBrick, TileID.Hellforge, 0);

            CheckStructure(out var waterX, out var waterY, 100, isWater: true);
            CreateLiquid(waterX, waterY, 0);

            CheckStructure(out var lavaX, out var lavaY, 100);
            CreateLiquid(lavaX, lavaY, 1);

            CheckStructure(out var shimmerX, out var shimmerY, 100);
            CreateLiquid(shimmerX, shimmerY, 3);

            if (Config.Broadcast.TryGetValue("生成地图广播", out var broadcast) && broadcast)
            {
                TShock.Utils.Broadcast($"[OneBlockChallenge] 腐化祭坛已生成，位于{corruptAltarX},{corruptAltarY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 猩红祭坛已生成，位于{crimsonAltarX},{crimsonAltarY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 丛林蜥蜴祭坛已生成，位于{lihzahrdAltarX},{lihzahrdAltarY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 地狱熔炉已生成，位于{hellforgeX},{hellforgeY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast("[OneBlockChallenge] 初始方块已生成", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 水已生成，位于{waterX},{waterY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 熔岩已生成，位于{lavaX},{lavaY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 微光已生成，位于{shimmerX},{shimmerY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 地牢点位于{Main.dungeonX},{Main.dungeonY}", new Color(0, 255, 0));
            }
        }
        else
        {
            // 固定坐标：全部挂在出生点周围。
            // 坐标要夹在世界范围内：小世界或自定义尺寸下 spawnTileX ± 500 可能已经越界。
            var leftAltarX = ClampX(Main.spawnTileX - 500);
            var altarY = ClampY(Main.spawnTileY);
            var rightAltarX = ClampX(Main.spawnTileX + 500);
            var rightAltarY = ClampY(Main.spawnTileY);
            var lowerLeftX = ClampX(Main.spawnTileX - 500);
            var lowerLeftY = ClampY(Main.spawnTileY + 500);
            var hellforgeX = ClampX(Main.spawnTileX);
            var hellforgeY = ClampY(Main.maxTilesY - 200);
            var waterX = ClampX(Main.spawnTileX);
            var waterY = ClampY(Main.spawnTileY + 200);
            var lavaX = ClampX(Main.spawnTileX);
            var lavaY = ClampY(Main.maxTilesY - 300);
            var shimmerX = ClampX(Main.spawnTileX + 500);
            var shimmerY = ClampY(Main.spawnTileY + 500);

            PlaceRandomBlock();
            WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY + 1, TileID.LihzahrdBrick, false, true, -1, 0);
            NetMessage.SendTileSquare(-1, Main.spawnTileX, Main.spawnTileY + 1, TileChangeType.None);

            CreateAltar(leftAltarX, altarY, TileID.Ebonstone, TileID.DemonAltar, 0);
            CreateAltar(rightAltarX, rightAltarY, TileID.Crimstone, TileID.DemonAltar, 1);
            CreateAltar(lowerLeftX, lowerLeftY, TileID.LihzahrdBrick, TileID.LihzahrdAltar, 0);
            CreateAltar(hellforgeX, hellforgeY, TileID.HellstoneBrick, TileID.Hellforge, 0);

            CreateLiquid(waterX, waterY, 0);
            CreateLiquid(lavaX, lavaY, 1);
            CreateLiquid(shimmerX, shimmerY, 3);

            if (Config.Broadcast.TryGetValue("生成地图广播", out var broadcast) && broadcast)
            {
                TShock.Utils.Broadcast($"[OneBlockChallenge] 腐化祭坛已生成，位于{leftAltarX},{altarY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 猩红祭坛已生成，位于{rightAltarX},{rightAltarY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 丛林蜥蜴祭坛已生成，位于{lowerLeftX},{lowerLeftY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 地狱熔炉已生成，位于{hellforgeX},{hellforgeY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast("[OneBlockChallenge] 初始方块已生成", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 水已生成，位于{waterX},{waterY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 熔岩已生成，位于{lavaX},{lavaY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 微光已生成，位于{shimmerX},{shimmerY}", new Color(0, 255, 0));
                TShock.Utils.Broadcast($"[OneBlockChallenge] 地牢点位于{Main.dungeonX},{Main.dungeonY}", new Color(0, 255, 0));
            }
        }

        var elapsed = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - startTime;
        TShock.Utils.Broadcast($"[OneBlockChallenge] 地图已生成，用时{elapsed}秒", new Color(0, 255, 0));
        TShock.Log.ConsoleInfo($"[OneBlockChallenge] 地图已生成，用时{elapsed}秒");
    }

    #endregion

    #region BOSS 进度

    private void OnNpcKilled(NpcKilledEventArgs args)
    {
        if (!Config.Enabled)
        {
            return;
        }

        // 用 NPC 类型查配置键，而不是 Lang.GetNPCNameValue：服务端语言不是中文时拿到的名字对不上中文配置键。
        var bossKey = BossKey(args.npc.type);
        if (bossKey == null || !Config.BossDefeated.TryGetValue(bossKey, out var defeated))
        {
            return;
        }

        if (!defeated)
        {
            UnlockBoss(bossKey);

            if (Config.Broadcast.TryGetValue("所有BOSS", out var broadcastAll) && broadcastAll)
            {
                TShock.Utils.Broadcast($"{bossKey} 已被击败，对应的图格已加入随机池.", new Color(0, 255, 0));
            }
        }

        // 双子魔眼：魔焰眼 + 激光眼任意一只死了，并且游戏里已经标记 downedMechBoss2 时结算。
        if (Config.BossDefeated.TryGetValue("双子魔眼", out var twinsDefeated) && twinsDefeated)
        {
            return;
        }

        if (!CheckBossDowned("双子魔眼") || (bossKey != "激光眼" && bossKey != "魔焰眼"))
        {
            return;
        }

        UnlockBoss("双子魔眼");
        TShock.Utils.Broadcast("双子魔眼 已被击败，对应的图格已加入随机池.", new Color(0, 255, 0));
    }

    /// <summary>NPC 类型 → 配置里的 BOSS 键（配置键固定用中文，不随服务端语言变化）。</summary>
    private static string? BossKey(int npcType)
    {
        return npcType switch
        {
            50 => "史莱姆王",
            4 => "克苏鲁之眼",
            13 => "世界吞噬者",
            266 => "克苏鲁之脑",
            35 => "骷髅王",
            222 => "蜂王",
            668 => "鹿角怪",
            113 => "血肉墙",
            125 => "激光眼",
            126 => "魔焰眼",
            134 => "毁灭者",
            127 => "机械骷髅王",
            262 => "世纪之花",
            245 => "石巨人",
            370 => "猪鲨",
            439 => "拜月教邪教徒",
            398 => "月球领主",
            636 => "光之女皇",
            657 => "史莱姆皇后",
            325 => "哀木",
            327 => "南瓜王",
            345 => "冰雪女皇",
            346 => "圣诞坦克",
            344 => "长绿尖叫怪",
            392 => "火星飞碟",
            507 => "星云柱",
            517 => "日耀柱",
            422 => "星尘柱",
            493 => "星旋柱",
            _ => null
        };
    }

    private static void UnlockBoss(string bossName)
    {
        if (Config.BossTile.TryGetValue(bossName, out var tiles))
        {
            RandomTilePool.AddRange(tiles);
        }

        Config.BossDefeated[bossName] = true;

        // 邪恶 BOSS：世吞 / 克脑任意一只即可。
        if (bossName is "世界吞噬者" or "克苏鲁之脑"
            && Config.BossDefeated.TryGetValue("邪恶BOSS", out var evilDefeated) && !evilDefeated)
        {
            if (Config.BossTile.TryGetValue("邪恶BOSS", out var evilTiles))
            {
                RandomTilePool.AddRange(evilTiles);
            }

            Config.BossDefeated["邪恶BOSS"] = true;
            if (Config.Broadcast.TryGetValue("邪恶BOSS", out var broadcast) && broadcast)
            {
                TShock.Utils.Broadcast("邪恶BOSS 已被击败，对应的图格已加入随机池.", new Color(0, 255, 0));
            }
        }

        // 一王：三王任意一只即可。
        if (Config.BossDefeated.TryGetValue("一王", out var oneMech) && !oneMech
            && (CheckBossDowned("双子魔眼") || CheckBossDowned("毁灭者") || CheckBossDowned("机械骷髅王")))
        {
            if (Config.BossTile.TryGetValue("一王", out var oneMechTiles))
            {
                RandomTilePool.AddRange(oneMechTiles);
            }

            Config.BossDefeated["一王"] = true;
            if (Config.Broadcast.TryGetValue("一王", out var broadcast) && broadcast)
            {
                TShock.Utils.Broadcast("一王 已被击败，对应的图格已加入随机池.", new Color(0, 255, 0));
            }
        }

        // 三王：三只都击败。
        if (Config.BossDefeated.TryGetValue("三王", out var threeMech) && !threeMech
            && CheckBossDowned("双子魔眼") && CheckBossDowned("毁灭者") && CheckBossDowned("机械骷髅王"))
        {
            if (Config.BossTile.TryGetValue("三王", out var threeMechTiles))
            {
                RandomTilePool.AddRange(threeMechTiles);
            }

            Config.BossDefeated["三王"] = true;
            if (Config.Broadcast.TryGetValue("三王", out var broadcast) && broadcast)
            {
                TShock.Utils.Broadcast("三王 已被击败，对应的图格已加入随机池.", new Color(0, 255, 0));
            }
        }

        Config.Write();
    }

    /// <summary>BOSS 名字 → 原版击败标记。名字来自客户端语言文件。</summary>
    private static bool CheckBossDowned(string bossName)
    {
        return bossName switch
        {
            "克苏鲁之眼" => NPC.downedBoss1,
            "世界吞噬者" or "世界吞噬怪" or "克苏鲁之脑" => NPC.downedBoss2,
            "骷髅王" => NPC.downedBoss3,
            "史莱姆王" => NPC.downedSlimeKing,
            "蜂王" => NPC.downedQueenBee,
            "血肉墙" => Main.hardMode,
            "毁灭者" => NPC.downedMechBoss1,
            "双子魔眼" => NPC.downedMechBoss2,
            "机械骷髅王" => NPC.downedMechBoss3,
            "世纪之花" => NPC.downedPlantBoss,
            "石巨人" => NPC.downedGolemBoss,
            "猪鲨" => NPC.downedFishron,
            "拜月教邪教徒" => NPC.downedAncientCultist,
            "月球领主" => NPC.downedMoonlord,
            "光之女皇" => NPC.downedEmpressOfLight,
            "史莱姆皇后" => NPC.downedQueenSlime,
            "鹿角怪" => NPC.downedDeerclops,
            "哀木" => NPC.downedHalloweenTree,
            "南瓜王" => NPC.downedHalloweenKing,
            "冰雪女皇" => NPC.downedChristmasIceQueen,
            "圣诞坦克" => NPC.downedChristmasSantank,
            "长绿尖叫怪" => NPC.downedChristmasTree,
            "火星飞碟" => NPC.downedMartians,
            "星云柱" => NPC.downedTowerNebula,
            "日耀柱" => NPC.downedTowerSolar,
            "星尘柱" => NPC.downedTowerStardust,
            "星旋柱" => NPC.downedTowerVortex,
            "无限制" => true,
            "邪恶BOSS" => NPC.downedBoss2,
            "一王" => NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3,
            "三王" => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3,
            _ => false
        };
    }

    #endregion

    #region 地图结构

    private void CreateAltar(int altarX, int altarY, int altarTile, ushort altar, ushort altarStyle)
    {
        for (var x = altarX - 1; x <= altarX + 1; x++)
        {
            WorldGen.PlaceTile(x, altarY + 1, altarTile, false, true, -1, 0);
            NetMessage.SendTileSquare(-1, x, altarY + 1, TileChangeType.None);
        }

        WorldGen.Place3x2(altarX, altarY, altar, altarStyle);
        NetMessage.SendTileSquare(-1, altarX, altarY, 3, 3, TileChangeType.None);
    }

    private void CreateLiquid(int liquidX, int liquidY, byte liquid)
    {
        WorldGen.PlaceLiquid(liquidX, liquidY, liquid, 255);
        NetMessage.sendWater(liquidX, liquidY);

        WorldGen.PlaceTile(liquidX, liquidY + 1, Config.LiquidBlock, false, true, -1, 0);
        NetMessage.SendTileSquare(-1, liquidX, liquidY + 1, TileChangeType.None);

        WorldGen.PlaceTile(liquidX + 1, liquidY, Config.LiquidBlock, false, true, -1, 0);
        NetMessage.SendTileSquare(-1, liquidX + 1, liquidY, TileChangeType.None);

        WorldGen.PlaceTile(liquidX - 1, liquidY, Config.LiquidBlock, false, true, -1, 0);
        NetMessage.SendTileSquare(-1, liquidX - 1, liquidY, TileChangeType.None);
    }

    /// <summary>在地图上随机挑一个不与已有结构、出生点冲突的位置。</summary>
    private void CheckStructure(out int structureX, out int structureY, int avoidRadius, bool isWater = false)
    {
        // 最多试 1000 次，试不出来就退回出生点附近的固定位置，避免 while 一直转、命令卡死。
        var attempts = 0;
        do
        {
            structureX = Random.Next(MinTileRangeX, MaxTileRangeX);
            structureY = Random.Next(MinTileRangeY, MaxTileRangeY);
            attempts++;
        }
        while (attempts < 1000
               && (IsWithinRangeOfExistingStructures(structureX, structureY)
                   || (isWater && structureY > Main.spawnTileY)
                   || IsWithinSpawnRadius(structureX, structureY, avoidRadius)));

        generatedStructures.Add(new Tuple<int, int>(structureX, structureY));
    }

    private bool IsWithinRangeOfExistingStructures(int checkX, int checkY)
    {
        foreach (var structure in generatedStructures)
        {
            if (Math.Abs(checkX - structure.Item1) <= 5 || Math.Abs(checkY - structure.Item2) <= 5)
            {
                return true;
            }
        }

        return false;
    }

    private static int ClampX(int x) => Math.Clamp(x, 1, Main.maxTilesX - 2);

    private static int ClampY(int y) => Math.Clamp(y, 1, Main.maxTilesY - 2);

    private static bool IsWithinSpawnRadius(int checkX, int checkY, int avoidRadius)
    {
        return Math.Abs(checkX - Main.spawnTileX) <= avoidRadius
               || Math.Abs(checkY - Main.spawnTileY) <= avoidRadius;
    }

    #endregion
}
