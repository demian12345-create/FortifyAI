using UnityEngine;

public class SocketMod_AreaCheck : SocketMod
{
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 0.01f);

	public LayerMask layerMask;

	public bool wantsInside = true;

	public override bool DoCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		bool flag = CheckOBBAndEntity(new OBB(_transform.position, _transform.rotation, bounds)) == wantsInside;
		if (!flag)
		{
			lastError = "not stable enough";
			if ((int)layerMask == 13 || (int)layerMask == 14)
			{
				lastError = (wantsInside ? "must be placed on construction" : "can't be placed on construction");
			}
		}
		return flag;
	}

	public bool CheckOBBAndEntity(OBB obb)
	{
		Collider[] array = Physics.OverlapBox(obb.position, obb.extents, obb.rotation, layerMask, QueryTriggerInteraction.Collide);
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			BuilderPart colliderBp = SocketMod.GetColliderBp(array[i]);
			if (!colliderBp || !(colliderBp == owner))
			{
				return true;
			}
		}
		return false;
	}

	public bool SupportCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		OBB oBB = new OBB(_transform.position, _transform.rotation, bounds);
		Collider[] array = Physics.OverlapBox(oBB.position, oBB.extents, oBB.rotation, layerMask, QueryTriggerInteraction.Collide);
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			int layer = array[i].gameObject.layer;
			if (layer == 8 || layer == 6)
			{
				return true;
			}
			BuilderPart colliderBp = SocketMod.GetColliderBp(array[i]);
			if (!colliderBp || !(colliderBp == owner))
			{
				if (colliderBp.sList == null)
				{
					colliderBp.sList = colliderBp.gameObject.AddComponent<SupportList>();
				}
				colliderBp.sList.sParts.Add(owner);
				return true;
			}
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = transform.localToWorldMatrix;
		Gizmos.color = (wantsInside ? Color.green : Color.red);
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}
}
