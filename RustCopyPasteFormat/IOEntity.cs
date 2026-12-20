using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class IOEntity
{
	[DefaultValue(-2)]
	public int branchAmount = -2;

	[DefaultValue(-2f)]
	public float timerLength = -2f;

	[DefaultValue(-2)]
	public int targetNumber = -2;

	[DefaultValue(-2)]
	public int frequency = -2;

	[DefaultValue(-2)]
	public int range = -2;

	[JsonProperty(PropertyName = "inputs")]
	[DefaultValue(null)]
	public List<InputRef> inputs = new List<InputRef>();

	[JsonProperty(PropertyName = "oldID")]
	public int oldId;

	[JsonProperty(PropertyName = "outputs")]
	public List<OutputRef> outputs = new List<OutputRef>();
}
