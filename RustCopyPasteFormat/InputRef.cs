using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class InputRef
{
	[JsonProperty(PropertyName = "connectedID", DefaultValueHandling = DefaultValueHandling.Include)]
	public int id;

	[JsonProperty(PropertyName = "connectedToSlot", DefaultValueHandling = DefaultValueHandling.Include)]
	public int slot;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public string niceName = "";

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int type;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int wireColour;
}
