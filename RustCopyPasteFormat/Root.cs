using System.Collections.Generic;
using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class Root
{
	[JsonProperty(PropertyName = "default")]
	public Default Default;

	public List<Entities> entities = new List<Entities>();
}
