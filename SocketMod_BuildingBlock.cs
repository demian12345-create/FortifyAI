using UnityEngine;

public class SocketMod_BuildingBlock : SocketMod
{
	public float sphereRadius = 1f;

	public LayerMask layerMask;

	public QueryTriggerInteraction queryTriggers;

	public bool wantsCollide;

	private void Awake()
	{
		lastError = "must place on construction";
	}

	public override bool DoCheck()
	{
		if (!_transform)
		{
			_transform = transform;
		}
		int value = layerMask.value;
		int queryTriggerInteraction = (int)queryTriggers;
		bool flag = Physics.OverlapSphere(_transform.position, sphereRadius, value, (QueryTriggerInteraction)queryTriggerInteraction).Length != 0;
		if (flag && wantsCollide)
		{
			return true;
		}
		if (flag && !wantsCollide)
		{
			return false;
		}
		return !wantsCollide;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = transform.localToWorldMatrix;
		Gizmos.color = (wantsCollide ? new Color(0f, 1f, 0f, 0.7f) : new Color(1f, 0f, 0f, 0.7f));
		Gizmos.DrawSphere(Vector3.zero, sphereRadius);
	}
}
