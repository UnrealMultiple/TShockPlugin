using System;
using Terraria;

namespace ShimmerItemReplace;

internal static class Progress
{
	public static readonly Func<bool>[] DownedFuncs = new Func<bool>[33]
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
