public class SocketMod_InWater : SocketMod
{
	public bool wantsInWater = true;

	public override bool DoCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		bool flag = _transform.position.y <= -0.1f == wantsInWater;
		if (!flag)
		{
			lastError = (wantsInWater ? "must be placed in water" : "can't be placed in water");
		}
		return flag;
	}
}
