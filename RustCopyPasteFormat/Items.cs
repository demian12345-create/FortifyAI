using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class Items
{
	public int amount = 1;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int blueprintTarget;

	public string condition = "1000";

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int dataInt;

	public int id;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public int position;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public long skinid;
}
