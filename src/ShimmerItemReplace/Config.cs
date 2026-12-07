using System;
using System.IO;
using Newtonsoft.Json;
using TShockAPI;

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
			// 用同一个实例写完再返回，保证写进文件的就是内存里正在用的这份配置
			Config config = new Config();
			config.SetDefault();
			config.Write();
			return config;
		}
		return JsonConvert.DeserializeObject<Config>(File.ReadAllText(path));
	}
}
