using System.Collections.Generic;

public class SocketMod_Grouping : SocketMod
{
	public List<SocketMod> SocketMods;

	public override bool DoCheck()
	{
		if (SocketMods == null || SocketMods.Count == 0)
		{
			return true;
		}
		foreach (SocketMod socketMod in SocketMods)
		{
			if (socketMod.DoCheck())
			{
				return true;
			}
		}
		return false;
	}
}
