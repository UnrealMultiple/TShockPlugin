using Newtonsoft.Json;

namespace ShimmerItemReplace;

public class TransformInfo
{
	[JsonProperty("来源ID")]
	public short srcType = -1;

	[JsonProperty("目标ID")]
	public short destType = -1;

	[JsonProperty("进度值")]
	public byte progress;

	[JsonProperty("阻止转换")]
	public bool clear;

	[JsonProperty("自动备注")]
	public string Text = string.Empty;

	public TransformInfo()
	{
	}

	public TransformInfo(short stype, short dtype, byte prog = 0, bool c = false)
	{
		srcType = stype;
		destType = dtype;
		progress = prog;
		clear = c;
	}
}
