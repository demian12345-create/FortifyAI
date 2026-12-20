using UnityEngine;

public class SocketMod_TerrainCheck : SocketMod
{
	public bool wantsInTerrain = true;

	public override bool DoCheck()
	{
		if (!_transform)
		{
			_transform = transform;
			lastError = "not in terrain";
		}
		if (IsInTerrain(_transform.position) == wantsInTerrain)
		{
			return true;
		}
		return false;
	}

	public static bool IsInTerrain(Vector3 vPoint)
	{
		Terrain[] activeTerrains = Terrain.activeTerrains;
		foreach (Terrain terrain in activeTerrains)
		{
			if (terrain.SampleHeight(vPoint) + terrain.transform.position.y > vPoint.y)
			{
				return true;
			}
		}
		if (Physics.Raycast(new Ray(vPoint + Vector3.up * 1f, Vector3.down), 1f, 64))
		{
			return true;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = transform.localToWorldMatrix;
		Gizmos.DrawWireSphere(Vector3.zero, 0.1f);
	}
}
