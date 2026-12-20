using System;
using System.Collections.Generic;
using UnityEngine;

public class DeployVolumeSphere : DeployVolume
{
	public Vector3 center = Vector3.zero;

	public float radius = 0.5f;

	private Transform t;

	private void Awake()
	{
		t = transform;
	}

	protected override bool Check(int mask = -1)
	{
		return DeployVolume.CheckSphere(t.position + center, radius, (int)layers & mask, this);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1)
	{
		return Check(mask);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		position = t.position + center;
		if (((int)layers & mask) != 0)
		{
			return Vector3.Distance(position, obb.ClosestPoint(position)) <= radius;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(transform.position + center, radius);
	}
}
