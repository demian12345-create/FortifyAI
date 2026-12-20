public class frameFloor : ConditionalCheck
{
	public PlacePart[] placePartArr;

	public override void RunCheck()
	{
		int num = 0;
		for (int i = 0; i < block.sockets.Length; i++)
		{
			socket socket2 = block.sockets[i];
			if (socket2.male)
			{
				placePartArr[num].conditionBlocked = floorMidCheck(socket2);
				num++;
			}
		}
	}

	private bool floorMidCheck(socket sock)
	{
		if (sock.CheckSocketOccupied())
		{
			foreach (socket connection in sock.connections)
			{
				if ((bool)connection && connection.owner.wall && connection.name == "floor mid")
				{
					return true;
				}
			}
		}
		return false;
	}
}
