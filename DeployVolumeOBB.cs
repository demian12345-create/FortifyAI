using System;
using System.Collections.Generic;
using UnityEngine;

public class DeployVolumeOBB : DeployVolume
{
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);

	private Transform t;

	public bool rampLow;

	private void Awake()
	{
		t = transform;
	}

	protected override bool Check(int mask = -1)
	{
		if (rampLow && PlaceCheck.skipSockets)
		{
			return false;
		}
		return DeployVolume.CheckOBB(new OBB(t.rotation * bounds.center + t.position, bounds.size, t.rotation), (int)layers & mask, this);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1)
	{
		position = t.rotation * bounds.center + t.position;
		return DeployVolume.CheckOBB(new OBB(bounds.center + t.position, bounds.size, t.rotation), (int)layers & mask, this, types, filterMode, ignoredEntity);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1)
	{
		position = t.rotation * bounds.center + t.position;
		OBB oBB = new OBB(position, bounds.size, t.rotation);
		if (((int)layers & mask) != 0)
		{
			return oBB.Intersects(test);
		}
		return false;
	}

	[ContextMenu("show volume")]
	private void showVolume()
	{
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		boxCollider.size = bounds.size;
		boxCollider.center = bounds.center;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(bounds.center), transform.rotation, transform.lossyScale);
		Gizmos.color = Color.white;
		Gizmos.DrawWireCube(Vector3.zero, bounds.extents * 2f);
	}
}
