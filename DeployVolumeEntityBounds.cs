using System;
using System.Collections.Generic;
using UnityEngine;

public class DeployVolumeEntityBounds : DeployVolume
{
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);

	private Transform t;

	private void Awake()
	{
		t = transform;
	}

	protected override bool Check(int mask = -1)
	{
		return DeployVolume.CheckOBB(new OBB(t.rotation * bounds.center + t.position, bounds.size, t.rotation), (int)layers & mask, this);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1)
	{
		return Check(mask);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(bounds.center), transform.rotation, transform.lossyScale);
		Gizmos.DrawWireCube(Vector3.zero, bounds.extents * 2f);
	}
}
