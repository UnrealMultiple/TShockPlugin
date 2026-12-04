using System.Globalization;
using System.Text;
using LazyAPI.Database;
using LinqToDB;
using LinqToDB.Mapping;
using Newtonsoft.Json;

namespace GlyphForge.DB;

[Table("PlayerGlyph")]
public class PlayerGlyph : RecordBase<PlayerGlyph>
{
    [PrimaryKey]
    [NotNull]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Data")]
    public string Data { get; set; } = "{}";

    public static Context Instance => field ??= Db.Context<PlayerGlyph>();

    private static readonly Lock _lock = new();

    private static readonly JsonSerializerSettings WriteSettings = new()
    {
        Formatting = Formatting.None,
        NullValueHandling = NullValueHandling.Ignore
    };

    private static readonly JsonSerializerSettings ReadSettings = new()
    {
        ObjectCreationHandling = ObjectCreationHandling.Replace
    };

    private static Dictionary<string, int> Parse(string data)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }

        try
        {
            var d = JsonConvert.DeserializeObject<Dictionary<string, int>>(data, ReadSettings);
            return d == null
                ? new Dictionary<string, int>(StringComparer.Ordinal)
                : new Dictionary<string, int>(d, StringComparer.Ordinal);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.Ordinal);
        }
    }

    private static string Serialize(Dictionary<string, int> dict)
    {
        return JsonConvert.SerializeObject(dict, WriteSettings);
    }

    public static string? NormalizeGlyph(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var s = raw.Normalize(NormalizationForm.FormC);
        var parts = SplitToGlyphs(s);
        if (parts.Count != 1)
        {
            return null;
        }

        var g = parts[0];
        return string.IsNullOrWhiteSpace(g) ?  null : g;
    }

    public static List<string> SplitToGlyphs(string text)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            return result;
        }

        var e = StringInfo.GetTextElementEnumerator(text);
        while (e.MoveNext())
        {
            var s = e.GetTextElement();
            if (string.IsNullOrWhiteSpace(s))
            {
                continue;
            }

            result.Add(s);
        }
        return result;
    }

    public static Dictionary<string, int> GetGlyphs(string name)
    {
        var record = Instance.Records.FirstOrDefault(x => x.Name == name);
        return record == null
            ? new Dictionary<string, int>(StringComparer.Ordinal)
            : Parse(record.Data);
    }

    public static int GetTotalCount(string name)
    {
        var record = Instance.Records.FirstOrDefault(x => x.Name == name);
        return record == null ? 0 : Parse(record.Data).Values.Sum();
    }

    public static int GetCount(string name, string glyph)
    {
        var g = NormalizeGlyph(glyph);
        if (g == null)
        {
            return 0;
        }

        var record = Instance.Records.FirstOrDefault(x => x.Name == name);
        if (record == null)
        {
            return 0;
        }

        var dict = Parse(record.Data);
        return dict.TryGetValue(g, out var n) ? n : 0;
    }


    public static void AddMany(string name, IEnumerable<string> glyphs, int amountPer = 1)
    {
        if (amountPer <= 0)
        {
            return;
        }

        var list = glyphs
            .Select(NormalizeGlyph)
            .Where(g => g != null)
            .Cast<string>()
            .ToList();

        if (list.Count == 0)
        {
            return;
        }

        lock (_lock)
        {
            var record = Instance.Records.FirstOrDefault(x => x.Name == name);
            var dict = record == null
                ? new Dictionary<string, int>(StringComparer.Ordinal)
                : Parse(record.Data);

            foreach (var g in list)
            {
                dict[g] = dict.TryGetValue(g, out var c) ? c + amountPer : amountPer;
            }

            var json = Serialize(dict);

            if (record == null)
            {
                Instance.Insert(new PlayerGlyph
                {
                    Name = name,
                    Data = json
                });
            }
            else
            {
                record.Data = json;
                Instance.Update(record);
            }
        }
    }

    public static void Add(string name, string glyph, int amount = 1)
    {
        AddMany(name, [glyph], amount);
    }


    public static bool HasEnough(string name, IReadOnlyDictionary<string, int> need)
    {
        var record = Instance.Records.FirstOrDefault(x => x.Name == name);
        var dict = record == null
            ? new Dictionary<string, int>(StringComparer.Ordinal)
            : Parse(record.Data);

        foreach (var kv in need)
        {
            var g = NormalizeGlyph(kv.Key);
            if (g == null)
            {
                return false;
            }

            if (kv.Value <= 0)
            {
                continue;
            }

            if (!dict.TryGetValue(g, out var have) || have < kv.Value)
            {
                return false;
            }
        }
        return true;
    }

    public static bool RemoveMany(string name, IReadOnlyDictionary<string, int> need)
    {
        var needNorm = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var kv in need)
        {
            var g = NormalizeGlyph(kv.Key);
            if (g == null)
            {
                return false;
            }
            if (kv.Value <= 0)
            {
                continue;
            }
            needNorm[g] = needNorm.TryGetValue(g, out var c) ? c + kv.Value : kv.Value;
        }

        if (needNorm.Count == 0)
        {
            return true;
        }

        lock (_lock)
        {
            var record = Instance.Records.FirstOrDefault(x => x.Name == name);
            if (record == null)
            {
                return false;
            }

            var dict = Parse(record.Data);

            foreach (var kv in needNorm)
            {
                if (!dict.TryGetValue(kv.Key, out var have) || have < kv.Value)
                {
                    return false;
                }
            }

            foreach (var kv in needNorm)
            {
                dict[kv.Key] -= kv.Value;
                if (dict[kv.Key] <= 0)
                {
                    dict.Remove(kv.Key);
                }
            }

            record.Data = Serialize(dict);
            Instance.Update(record);
            return true;
        }
    }

    public static bool Remove(string name, string glyph, int amount = 1)
    {
        return RemoveMany(name, new Dictionary<string, int> { [glyph] = amount });
    }

    public static List<(string Name, int Total)> GetRank(int top = 10)
    {
        return [.. Instance.Records
            .AsEnumerable()
            .Select(r => (r.Name, Total: Parse(r.Data).Values.Sum()))
            .OrderByDescending(x => x.Total)
            .Take(top)];
    }

    public static int ClearAll()
    {
        lock (_lock)
        {
            return Instance.Records.Delete();
        }
    }

    public static Dictionary<string, int> GetGlobalGlyphStats()
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var record in Instance.Records)
        {
            foreach (var kv in Parse(record.Data))
            {
                result[kv.Key] = result.TryGetValue(kv.Key, out var c) ? c + kv.Value : kv.Value;
            }
        }
        return result;
    }

    public static void Clear(string name)
    {
        lock (_lock)
        {
            var record = Instance.Records.FirstOrDefault(x => x.Name == name);
            if (record != null)
            {
                Instance.Delete(record);
            }
        }
    }
}