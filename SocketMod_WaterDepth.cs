using UnityEngine;

public class SocketMod_WaterDepth : SocketMod
{
	private float MinimumWaterDepth = 0.1666f;

	private float MaximumWaterDepth = 0.7666f;

	public bool BlockArtificialWaterVolumes;

	public override bool DoCheck()
	{
		if (sceneSettings.inst.scene == sceneSettings.eScene.flat)
		{
			return true;
		}
		if (!_transform)
		{
			_transform = transform;
		}
		Vector3 position = _transform.position;
		float num = 0f;
		if (Physics.Raycast(new Ray(position + Vector3.up * 1f, Vector3.down), out var hitInfo, 256f))
		{
			num = hitInfo.distance - 1f;
		}
		if (num > MinimumWaterDepth && num < MaximumWaterDepth)
		{
			return true;
		}
		lastError = ((num <= MinimumWaterDepth) ? "too shallow" : "too deep");
		return false;
	}
}
