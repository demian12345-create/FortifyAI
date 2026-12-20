using System;
using System.Collections.Generic;
using UnityEngine;

public class DeployVolumeCapsule : DeployVolume
{
	public Vector3 center = Vector3.zero;

	public float radius = 0.5f;

	public float height = 1f;

	private Transform t;

	private void Awake()
	{
		t = transform;
	}

	protected override bool Check(int mask = -1)
	{
		Vector3 vector = t.rotation * center + t.position;
		if (DeployVolume.CheckCapsule(vector + t.rotation * Vector3.up * height * 0.5f, vector + t.rotation * Vector3.down * height * 0.5f, radius, (int)layers & mask, this))
		{
			return true;
		}
		return false;
	}

	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1)
	{
		position = t.rotation * center + t.position;
		return DeployVolume.CheckCapsule(position + t.rotation * Vector3.up * height * 0.5f, position + t.rotation * Vector3.down * height * 0.5f, radius, (int)layers & mask, this, types, filterMode, ignoredEntity);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(transform.rotation * center + transform.position, radius);
		Bounds bounds = new Bounds(center, new Vector3(radius * 2f, height, radius * 2f));
		Gizmos.DrawWireCube(transform.position + center, bounds.size);
	}

	[ContextMenu("show volume")]
	private void showVolume()
	{
		CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
		capsuleCollider.radius = radius;
		capsuleCollider.height = height;
		capsuleCollider.center = center;
	}
}
