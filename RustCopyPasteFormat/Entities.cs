using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace RustCopyPasteFormat;

public class Entities
{
	[DefaultValue(null)]
	public List<Entities> children;

	[DefaultValue(null)]
	public List<Items> items;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public int customColour;

	[DefaultValue(5)]
	public int grade = 5;

	[JsonProperty(PropertyName = "lock")]
	[DefaultValue(null)]
	public CodeLock codeLock;

	[DefaultValue(null)]
	public Flags flags;

	[DefaultValue(-1)]
	public long Floor = -1L;

	[JsonProperty(PropertyName = "IOEntity")]
	[DefaultValue(null)]
	public IOEntity ioEntity;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
	public string parentbone;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public sVector3 pos;

	public string prefabname;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public sVector3 rot;

	[JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
	public long skinid;

	[DefaultValue(-1)]
	public long wallpaperID = -1L;

	[DefaultValue(-1)]
	public long wallpaperID2 = -1L;
}
