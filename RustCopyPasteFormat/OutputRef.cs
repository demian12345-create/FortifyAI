using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class OutputRef
{
	[JsonProperty(PropertyName = "connectedID", DefaultValueHandling = DefaultValueHandling.Include)]
	public int id;

	[JsonProperty(PropertyName = "connectedToSlot", DefaultValueHandling = DefaultValueHandling.Include)]
	public int slot;

	[JsonProperty(PropertyName = "linePoints")]
	[DefaultValue(null)]
	public List<fVector3> linePoints = new List<fVector3>();

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public string niceName = "";

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int type;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int wireColour;
}
