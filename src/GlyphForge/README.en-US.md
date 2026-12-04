# GlyphForge

> **Split names into glyphs. Forge glyphs into blades.**

GlyphForge is a TShock plugin that turns item names into building blocks. Players split items into individual characters, collect those characters, and recombine them to forge new weapons.

**This plugin's core fun is built around Chinese characters.** The section below explains why, honestly — please read it before installing on an English server.

## Why this gameplay is fun in Chinese but not in English

Chinese item names are made of Hanzi, and Hanzi are meaning-bearing units. Splitting `铜短剑` into `铜` / `短` / `剑` gives you three characters, each of which means something on its own. Recombining them — swapping `铜` for `铁`, or building `短剑` into `长剑` — feels like alchemy: you are rearranging meaning, not letters. The pool of Hanzi is large enough that collecting, trading and combining characters is a real game.

English item names are made of letters, and letters carry no meaning by themselves. Splitting `Copper Shortsword` gives you `C o p p e r S h o r t s w o r d` — sixteen tiles, most of them duplicates, and none of them interesting. With only 26 letters in the alphabet, everyone's pool looks the same after a few splits, and "combining" letters into a weapon name is just spelling. There is no recombination puzzle, no rare glyph, no sense of assembling meaning out of parts.

So this plugin is **not designed for English servers**. It works technically — splitting, forging and querying all run — but the loop is flat: you salvage items, you get generic letters, you spell a name, you stop caring. We are stating this plainly instead of pretending the plugin is language-neutral, because English server owners deserve to know before they install it.

If you still want to run GlyphForge on an English server, the honest options are:

- Run it on a server whose players mostly use Chinese item names (for example, a Chinese-language community).
- Fork the splitter to break names into **words** rather than letters (`Copper` / `Short` / `sword`), and rebuild the cost system around words. That is a different plugin, not a configuration change.
- Treat it as a novelty and set expectations with your players.

## Gameplay

1. `/gf split <item name> [amount]` — split the named item from your inventory. The item's base name is broken into individual characters, which are added to your personal glyph pool. Duplicate characters stack.
2. `/gf query` — view the glyphs you own and their counts.
3. `/gf forge <weapon name>` — spell out any weapon name that exists in the game. The plugin breaks that name into a glyph cost and spends the glyphs if you have enough.

**There are no fixed recipes.** Whatever weapon name the player types is the recipe: `/gf forge Copper Shortsword` needs `C o p p e r S h o r t s w o r d` — one of each letter. More complex names cost more glyphs.

Splitting pulls items from the inventory, not the held item.  
**Forging consumes only glyphs, never items.**

## Commands

| Command | Alias | Permission | Description |
| :-----| :----: | ----: | :----: |
| `/gf split <item name> [amount]` | `/gf 拆` | `glyph.forge.use` | Split the named item from the inventory into glyphs |
| `/gf forge <weapon name>` | `/gf 合` `/gf 铸` | `glyph.forge.use` | Forge a weapon using the glyph cost derived from its name |
| `/gf query` | `/gf 查` `/gf 字库` | `glyph.forge.use` | View your glyph pool and per-glyph counts |
| `/gf reset` | | `glyph.forge.admin` | Reset all players' glyph pools; |

Examples:

```
/gf split 铜短剑 3
/gf forge 铜短剑
/gf query
```

## Configuration

> The configuration file lives at `tshock/GlyphForge.json`

```json
{
  "GlyphLimits": [
    {
      "Glyph": [ "真铜短剑" ],
      "ProgressLimit": [ "WallOfFlesh" ]
    }
  ]
}
```

### Field reference

| Field | Description |
| :-----| :---- |
| GlyphLimits / Glyph | Forge results that require a progression gate. Results not listed here can be forged freely as long as you have the glyphs |
| GlyphLimits / ProgressLimit | Progression required to forge the listed result. Empty means no restriction |

### About ProgressLimit

- **GlyphLimits is a restriction list, not a whitelist.** Only results that need a progression gate belong here; anything not listed can be forged freely.
- Progression names are resolved by LazyAPI's progression helpers. English names such as `WallOfFlesh`, `EyeOfCthulhu`, `MoonLord` work, and Chinese equivalents such as `肉山`, `克苏鲁之眼`, `月亮领主` are also accepted.
- Splitting is never subject to progression limits.

## Notes

- Both splitting and forging match items by their **base name**, so prefixes and modifiers (e.g. `Legendary`) will not break matching.
- The forge target name must be a real in-game item name; otherwise the plugin reports that the weapon does not exist.
- Glyph pools are stored in the `GlyphForge` database table, one row per player, with the pool serialized as JSON in a single column.
- Splitting and forging run synchronously on the server thread with locking. Do not move this logic onto async threads.
- Make sure your LazyAPI build supports `ProgressComplete` and `JsonConfigBase`.


## Feedback

- Preferred: open an issue → shared plugin repo: https://github.com/UnrealMultiple/TShockPlugin
- Secondary: TShock official group: 816771079
- You can also find us on trhub.cn, bbstr.net, tr.monika.love