using UnityEngine;

public class SocketMod_SphereCheck : SocketMod
{
	public float sphereRadius = 1f;

	public LayerMask layerMask;

	public bool wantsCollide;

	public BuilderPart[] entityWhitelist;

	public string[] entityListCopy;

	public override bool DoCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		Collider[] array = Physics.OverlapSphere(_transform.position, sphereRadius, layerMask, QueryTriggerInteraction.Collide);
		int num = 0;
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			BuilderPart colliderBp = SocketMod.GetColliderBp(array2[i]);
			if (!colliderBp || (!(colliderBp == owner) && (entityWhitelist.Length == 0 || !DeployVolume.CheckEntityList(colliderBp, entityWhitelist, trueIfAnyFound: true))))
			{
				num++;
			}
		}
		bool flag = wantsCollide == num > 0;
		if (!flag)
		{
			lastError = "Not stable enough";
			if ((int)layerMask == 13 || (int)layerMask == 14)
			{
				lastError = (wantsCollide ? "must be placed on construction" : "can't be placed on construction");
			}
			else if (!wantsCollide && array.Length != 0)
			{
				array2 = array;
				int i = 0;
				if (i < array2.Length)
				{
					Collider collider = array2[i];
					lastError = "blocked by " + collider.transform.root.name;
				}
			}
		}
		return flag;
	}

	public bool SupportCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		Collider[] array = Physics.OverlapSphere(_transform.position, sphereRadius, layerMask, QueryTriggerInteraction.Collide);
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
		Gizmos.color = (wantsCollide ? new Color(0f, 1f, 0f, 0.7f) : new Color(1f, 0f, 0f, 0.7f));
		Gizmos.DrawWireSphere(Vector3.zero, sphereRadius);
	}
}
