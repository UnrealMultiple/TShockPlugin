using System.Text;
using LazyAPI.Extensions;
using LazyAPI.Attributes;
using GlyphForge.DB;
using Terraria;
using TShockAPI;
using Terraria.ID;

namespace GlyphForge;

[Command("gf", "字铸")]
[Permissions("glyph.forge.use")]
public static class GFCommand
{
    [Alias("split", "拆")]
    [RealPlayer]
    [Flexible]
    public static void Split(CommandArgs args, string itemName)
    {
        var player = args.Player;
        var amount = args.Parameters.Count > 1 && int.TryParse(args.Parameters[1], out var n) ? n : 1;

        if (string.IsNullOrWhiteSpace(itemName))
        {
            player.SendErrorMessage(GetString("请输入要拆解的物品名称，例如：/gf split 铜短剑 1"));
            return;
        }

        if (!GlyphItemSearch.HasEnough(player, itemName, amount))
        {
            var have = GlyphItemSearch.CountItemsByName(player, itemName);
            player.SendErrorMessage(GetString($"背包中「{itemName}」数量不足（拥有 {have}，需要 {amount}）"));
            return;
        }

        var glyphs = SplitByRune(itemName);
        if (glyphs.Count == 0)
        {
            player.SendErrorMessage(GetString("该物品名无法拆分"));
            return;
        }

        if (!GlyphItemSearch.ConsumeItems(player, itemName, amount))
        {
            player.SendErrorMessage(GetString("扣除物品失败"));
            return;
        }

        PlayerGlyph.AddMany(player.Name, glyphs, amount);

        player.SendSuccessMessage(GetString(
            $"拆解「{itemName}」×{amount} 成功，获得：{string.Join(" ", glyphs)} ×{amount}"));
    }

    [Alias("forge", "合", "铸")]
    [RealPlayer]
    [Flexible]
    public static void Forge(CommandArgs args, string resultName)
    {
        var player = args.Player;

        if (string.IsNullOrWhiteSpace(resultName))
        {
            player.SendErrorMessage(GetString("请输入要合成的武器名，例如：/gf forge 铜短剑"));
            return;
        }

        var itemId = FindItemId(resultName);
        if (itemId <= 0)
        {
            player.SendErrorMessage(GetString($"「{resultName}」不是游戏内存在的武器"));
            return;
        }

        var limit = Config.Instance.GlyphLimits.FirstOrDefault(x => x.Glyph.Contains(resultName));
        if (limit != null && limit.ProgressLimit.Count > 0 && !player.ProgressComplete(limit.ProgressLimit))
        {
            player.SendErrorMessage(GetString(
                $"世界进度不足，无法合成「{resultName}」。需要：{string.Join("、", limit.ProgressLimit)}"));
            return;
        }

        var need = BuildGlyphCost(resultName);
        if (need.Count == 0)
        {
            player.SendErrorMessage(GetString("该武器名无法拆解出字灵"));
            return;
        }

        if (!PlayerGlyph.HasEnough(player.Name, need))
        {
            var owned = PlayerGlyph.GetGlyphs(player.Name);
            var missing = need
                .Where(kv => { owned.TryGetValue(kv.Key, out var h); return h < kv.Value; })
                .Select(kv => { owned.TryGetValue(kv.Key, out var h); return $"{kv.Key}({h}/{kv.Value})"; });
            player.SendErrorMessage(GetString($"字灵不足：{string.Join(" ", missing)}"));
            return;
        }

        if (!PlayerGlyph.RemoveMany(player.Name, need))
        {
            player.SendErrorMessage(GetString("扣除字灵失败"));
            return;
        }

        player.GiveItem(itemId, 1);
        player.SendSuccessMessage(GetString(
            $"铸造成功：{resultName}（消耗 {string.Join(" ", need.Select(kv => $"{kv.Key}×{kv.Value}"))}）"));
    }

    private static Dictionary<string, int> BuildGlyphCost(string name)
    {
        var need = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var g in SplitByRune(name))
        {
            need[g] = need.TryGetValue(g, out var c) ? c + 1 : 1;
        }

        return need;
    }

    [Alias("query", "查", "字库")]
    [RealPlayer]
    public static void Query(CommandArgs args)
    {
        var player = args.Player;
        var glyphs = PlayerGlyph.GetGlyphs(player.Name);
        if (glyphs.Count == 0)
        {
            player.SendInfoMessage(GetString("字库为空，使用 /gf split 拆解物品获取字灵"));
            return;
        }

        var sb = new StringBuilder();
        sb.Append(GetString($"字库共 {glyphs.Values.Sum()} 字："));
        foreach (var kv in glyphs.OrderByDescending(x => x.Value))
        {
            sb.Append($" [{kv.Key}×{kv.Value}]");
        }

        player.SendInfoMessage(sb.ToString());
    }

    [Alias("reset")]
    [Permissions("glyph.forge.reset")]
    public static void Reset(CommandArgs args)
    {
        var count = PlayerGlyph.ClearAll();
        args.Player.SendSuccessMessage(GetString($"已清空所有玩家的字库，共清除 {count} 条记录"));
    }

    [Alias("help")]
    public static void Help(CommandArgs args)
    {
        var player = args.Player;
        player.SendInfoMessage(GetString("/gf split [物品名] [数量] 拆解物品为字灵"));
        player.SendInfoMessage(GetString("/gf forge [武器名] 合成武器"));
        player.SendInfoMessage(GetString("/gf query 查询字库"));
        player.SendInfoMessage(GetString("/gf help 查看帮助"));
        player.SendInfoMessage(GetString("/gf reset 清空所有玩家的字库（管理员权限）"));
    }


    private static List<string> SplitByRune(string text)
    {
        var chars = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            return chars;
        }

        foreach (var rune in text.EnumerateRunes())
        {
            chars.Add(rune.ToString());
        }

        return chars;
    }

    private static int FindItemId(string name)
    {
        foreach (var kv in ContentSamples.ItemsByType)
        {
            if (Lang.GetItemNameValue(kv.Key) == name)
            {
                return kv.Key;
            }
        }
        return 0;
    }
}