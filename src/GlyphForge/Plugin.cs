using LazyAPI;
using Terraria;
using TerrariaApi.Server;

namespace GlyphForge;

[ApiVersion(2, 1)]
public class Plugin(Main game) : LazyPlugin(game)
{
    public override string Author => "少司命";
    public override string Name => "GlyphForge";
    public override string Description => GetString("玩家可以把物品名称拆解为单个字符，再自由组合成新的武器名称，符合条件的组合会在工坊中铸造成对应武器。");
    public override Version Version => new(1, 0, 0, 0);

    public override void Initialize()
    {
        
    }
}
