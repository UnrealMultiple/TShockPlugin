using Newtonsoft.Json;

namespace ShimmerItemReplace;

public class ItemInfo
{
	[JsonProperty("物品ID")]
	public int type;

	[JsonProperty("物品数量")]
	public int stack = 1;
}
