using LazyAPI.Attributes;
using LazyAPI.ConfigFiles;
using System.Collections.Generic;

namespace GlyphForge;

public class Config : JsonConfigBase<Config>
{
    protected override string Filename => "GlyphForge";

    [LocalizedPropertyName(CultureType.Chinese, "合成进度限制")]
    [LocalizedPropertyName(CultureType.English, "GlyphLimits")]
    public List<GlyphLimit> GlyphLimits { get; set; } = [];

    protected override void SetDefault()
    {
        this.GlyphLimits =
        [
            new GlyphLimit
            {
                Glyph = ["真铜短剑"],
                ProgressLimit = ["肉山"]
            }
        ];
    }

    public class GlyphLimit
    {
        [LocalizedPropertyName(CultureType.Chinese, "合成产物名")]
        [LocalizedPropertyName(CultureType.English, "Glyph")]
        public HashSet<string> Glyph { get; set; } = [];

        [LocalizedPropertyName(CultureType.Chinese, "进度限制")]
        [LocalizedPropertyName(CultureType.English, "ProgressLimit")]
        public HashSet<string> ProgressLimit { get; set; } = [];
    }
}