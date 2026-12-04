using TShockAPI;
using Terraria;

namespace GlyphForge.DB;

public static class GlyphItemSearch
{
    private static bool NameMatches(Item item, string baseName)
    {
        return item == null || item.IsAir
            ? false
            : string.Equals(Lang.GetItemNameValue(item.type), baseName, StringComparison.OrdinalIgnoreCase);
    }

    public static int CountItemsByName(TSPlayer player, string baseName)
    {
        if (player?.TPlayer?.inventory == null || string.IsNullOrWhiteSpace(baseName))
        {
            return 0;
        }

        var total = 0;
        var inv = player.TPlayer.inventory;
        for (var i = 0; i < inv.Length; i++)
        {
            if (NameMatches(inv[i], baseName))
            {
                total += inv[i].stack;
            }
        }
        return total;
    }

    public static bool HasEnough(TSPlayer player, string baseName, int required)
    {
        return required <= 0 || CountItemsByName(player, baseName) >= required;
    }

    public static bool ConsumeItems(TSPlayer player, string baseName, int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (!HasEnough(player, baseName, amount))
        {
            return false;
        }

        var inv = player.TPlayer.inventory;
        var remaining = amount;

        for (var i = 0; i < inv.Length && remaining > 0; i++)
        {
            var item = inv[i];
            if (!NameMatches(item, baseName))
            {
                continue;
            }

            var take = Math.Min(item.stack, remaining);
            item.stack -= take;
            remaining -= take;

            if (item.stack <= 0)
            {
                item.TurnToAir();
            }

            player.SendData(PacketTypes.PlayerSlot, "", player.Index, i, item.prefix);
        }

        return remaining == 0;
    }
}