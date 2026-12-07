using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using TShockAPI;

namespace OneBlockChallenge;

public class Configuration
{
    public static readonly string FilePath = Path.Combine(TShock.SavePath, "单方块挑战.json");

    [JsonProperty("启用插件", Order = -10)]
    public bool Enabled { get; set; } = true;

    [JsonProperty("生成地图时随机位置", Order = -9)]
    public bool MapRandomPlace { get; set; }

    [JsonProperty("围液体的方块", Order = -9)]
    public int LiquidBlock { get; set; }

    [JsonProperty("BOSS对应图格", Order = 0)]
    public Dictionary<string, List<int>> BossTile { get; set; } = new();

    [JsonProperty("BOSS击败检测", Order = 0)]
    public Dictionary<string, bool> BossDefeated { get; set; } = new();

    [JsonProperty("广播设置", Order = 5)]
    public Dictionary<string, bool> Broadcast { get; set; } = new();

    /// <summary>先写临时文件再原子替换，避免写到一半被打断把原配置截断成坏 JSON。</summary>
    public void Write()
    {
        var json = JsonConvert.SerializeObject(this, Formatting.Indented);
        var tempPath = FilePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, FilePath, overwrite: true);
    }

    public static Configuration Read()
    {
        if (!File.Exists(FilePath))
        {
            return CreateDefault("未找配置文件，已新建预设");
        }

        try
        {
            var json = File.ReadAllText(FilePath);
            var loaded = JsonConvert.DeserializeObject<Configuration>(json);
            if (loaded == null)
            {
                TShock.Log.ConsoleError("[OneBlockChallenge] 配置文件内容为空，已重建默认配置");
                return CreateDefault(null);
            }

            loaded.EnsureDefaults();
            return loaded;
        }
        catch (Exception ex)
        {
            // 配置文件被写坏时不要让插件启动失败：备份坏文件，然后用默认配置继续。
            var backupPath = $"{FilePath}.bad-{DateTime.Now:yyyyMMddHHmmss}";
            try
            {
                File.Move(FilePath, backupPath, overwrite: true);
            }
            catch (Exception moveEx)
            {
                TShock.Log.ConsoleError($"[OneBlockChallenge] 损坏的配置文件备份失败：{moveEx.Message}");
            }

            TShock.Log.ConsoleError($"[OneBlockChallenge] 配置文件读取失败，已备份到 {backupPath} 并重建默认配置：{ex.Message}");
            return CreateDefault(null);
        }
    }

    private static Configuration CreateDefault(string? message)
    {
        var configuration = new Configuration();
        configuration.InitializeBossPresets();
        try
        {
            configuration.Write();
        }
        catch (Exception ex)
        {
            TShock.Log.ConsoleError($"[OneBlockChallenge] 默认配置写入失败：{ex.Message}");
        }

        if (message != null)
        {
            TShock.Log.ConsoleInfo("[OneBlockChallenge] " + message);
        }

        return configuration;
    }

    /// <summary>补齐旧配置、手改配置里缺的键，不覆盖已有值。</summary>
    private void EnsureDefaults()
    {
        BossTile ??= new();
        BossDefeated ??= new();
        Broadcast ??= new();

        var defaults = new Configuration();
        defaults.InitializeBossPresets();

        foreach (var (key, tiles) in defaults.BossTile)
        {
            BossTile.TryAdd(key, tiles);
        }

        foreach (var (key, defeated) in defaults.BossDefeated)
        {
            BossDefeated.TryAdd(key, defeated);
        }

        foreach (var (key, enabled) in defaults.Broadcast)
        {
            Broadcast.TryAdd(key, enabled);
        }
    }

    /// <summary>首次生成的预设：按 BOSS 进度分组的图格，以及默认广播开关。</summary>
    private void InitializeBossPresets()
    {
        BossTile = new Dictionary<string, List<int>>
        {
            ["无限制"] = new()
            {
                1, 6, 7, 9, 30, 39, 40, 46, 47, 51, 53, 54, 57, 59, 63, 64, 65, 66, 67, 112, 123,
                145, 146, 147, 148, 151, 161, 166, 167, 168, 175, 176, 188, 189, 190, 191, 196, 202,
                206, 224, 229, 251, 252, 273, 274, 396, 397, 404, 407, 472, 473
            },
            ["史莱姆王"] = new() { 8, 45, 169, 177, 193, 197, 198, 68 },
            ["克苏鲁之眼"] = new() { 22, 140 },
            ["世界吞噬者"] = new(),
            ["克苏鲁之脑"] = new(),
            ["邪恶BOSS"] = new()
            {
                25, 37, 56, 58, 75, 76, 152, 157, 163, 195, 200, 203, 204, 234, 370, 398, 399, 400, 401
            },
            ["骷髅王"] = new() { 41, 43, 44, 48, 194 },
            ["蜂王"] = new() { 158, 230 },
            ["鹿角怪"] = new(),
            ["血肉墙"] = new()
            {
                107, 108, 111, 116, 117, 118, 121, 122, 119, 120, 150, 159, 160, 164, 221, 222, 223, 402, 403
            },
            ["一王"] = new(),
            ["魔焰眼"] = new(),
            ["激光眼"] = new(),
            ["双子魔眼"] = new(),
            ["毁灭者"] = new(),
            ["机械骷髅王"] = new(),
            ["三王"] = new() { 211, 346 },
            ["世纪之花"] = new() { 253 },
            ["石巨人"] = new() { 226, 232 },
            ["猪鲨"] = new(),
            ["拜月教邪教徒"] = new(),
            ["月球领主"] = new(),
            ["光之女皇"] = new(),
            ["史莱姆皇后"] = new()
        };

        BossDefeated = new Dictionary<string, bool>
        {
            ["无限制"] = true,
            ["史莱姆王"] = false,
            ["克苏鲁之眼"] = false,
            ["世界吞噬者"] = false,
            ["克苏鲁之脑"] = false,
            ["邪恶BOSS"] = false,
            ["骷髅王"] = false,
            ["蜂王"] = false,
            ["鹿角怪"] = false,
            ["血肉墙"] = false,
            ["一王"] = false,
            ["魔焰眼"] = false,
            ["激光眼"] = false,
            ["双子魔眼"] = false,
            ["毁灭者"] = false,
            ["机械骷髅王"] = false,
            ["三王"] = false,
            ["世纪之花"] = false,
            ["石巨人"] = false,
            ["猪鲨"] = false,
            ["拜月教邪教徒"] = false,
            ["月球领主"] = false,
            ["光之女皇"] = false,
            ["史莱姆皇后"] = false
        };

        Broadcast = new Dictionary<string, bool>
        {
            ["所有BOSS"] = true,
            ["邪恶BOSS"] = true,
            ["一王"] = true,
            ["三王"] = true,
            ["调试广播"] = false,
            ["生成地图广播"] = true
        };

        MapRandomPlace = false;
        LiquidBlock = 0;
    }
}
