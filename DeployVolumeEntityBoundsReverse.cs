using System;
using System.Collections.Generic;
using UnityEngine;

public class DeployVolumeEntityBoundsReverse : DeployVolume
{
	public Bounds bounds = new Bounds(Vector3.zero, Vector3.one);

	private Transform t;

	private void Awake()
	{
		t = transform;
	}

	protected override bool Check(int mask = -1)
	{
		Vector3 position = t.rotation * bounds.center + t.position;
		OBB test = new OBB(position, bounds.size, t.rotation);
		List<BuilderPart> list = new List<BuilderPart>();
		Collider[] array = Physics.OverlapSphere(position, test.extents.magnitude, 0x4000 & mask);
		for (int i = 0; i < array.Length; i++)
		{
			BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
			if ((bool)component && (!DeployVolume.blockOverlapOnly || !component.deploy) && !list.Contains(component))
			{
				list.Add(component);
			}
		}
		foreach (BuilderPart item in list)
		{
			List<DeployVolume> list2 = new List<DeployVolume>();
			DeployVolume[] deployVolumes = item.placeCheck.deployVolumes;
			foreach (DeployVolume deployVolume in deployVolumes)
			{
				if (DeployVolume.ShouldApplyVolumeForEntity(deployVolume, item))
				{
					list2.Add(deployVolume);
				}
			}
			if (DeployVolume.Check(item._transform.position, item._transform.transform.rotation, list2.ToArray(), test, 16384))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1)
	{
		return Check(mask);
	}

	protected override bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1)
	{
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(bounds.center), transform.rotation, transform.lossyScale);
		Gizmos.color = Color.white;
		Gizmos.DrawWireCube(Vector3.zero, bounds.extents * 2f);
	}
}
