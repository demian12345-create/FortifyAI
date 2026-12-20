using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class Default
{
	public sVector3 position;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public float rotationdiff;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public float rotationy;
}
