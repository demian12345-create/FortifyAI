using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeployVolume : MonoBehaviour
{
	public enum EntityMode
	{
		ExcludeList,
		IncludeList
	}

	public enum TypeFilterMode
	{
		Include,
		Ignore
	}

	public LayerMask layers = 537001984;

	public ColliderInfo.Flags ignore;

	public EntityMode entityMode;

	public BuilderPart[] entityList;

	[SerializeField]
	public EntityListScriptableObject[] entityGroups;

	public bool IsBuildingBlock;

	public static Collider lastHit;

	public static bool blockOverlapOnly;

	public static bool Check(DeployVolume[] volumes)
	{
		for (int i = 0; i < volumes.Length; i++)
		{
			if (volumes[i].Check())
			{
				return true;
			}
		}
		return false;
	}

	public static bool blockOverlapCheck(DeployVolume[] volumes)
	{
		blockOverlapOnly = true;
		foreach (DeployVolume deployVolume in volumes)
		{
			if (deployVolume.layers.value == 16384 && deployVolume.Check())
			{
				blockOverlapOnly = false;
				return true;
			}
		}
		blockOverlapOnly = false;
		return false;
	}

	protected abstract bool Check(int mask = -1);

	protected abstract bool Check(Vector3 position, Quaternion rotation, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null, int mask = -1);

	protected abstract bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1);

	public static bool Check(Vector3 position, Quaternion rotation, DeployVolume[] volumes, OBB test, int mask = -1)
	{
		for (int i = 0; i < volumes.Length; i++)
		{
			if (volumes[i].Check(position, rotation, test, mask))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckSphere(Vector3 pos, float radius, int layerMask, DeployVolume volume)
	{
		return CheckFlags(Physics.OverlapSphere(pos, radius, layerMask, QueryTriggerInteraction.Collide), volume);
	}

	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, DeployVolume volume)
	{
		return CheckCapsule(start, end, radius, layerMask, volume, null, TypeFilterMode.Include);
	}

	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, DeployVolume volume, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null)
	{
		return CheckFlags(Physics.OverlapCapsule(start, end, radius, layerMask, QueryTriggerInteraction.Collide), volume, types, filterMode, ignoredEntity);
	}

	public static bool CheckOBB(OBB obb, int layerMask, DeployVolume volume)
	{
		return CheckOBB(obb, layerMask, volume, null, TypeFilterMode.Include);
	}

	public static bool CheckOBB(OBB obb, int layerMask, DeployVolume volume, List<Type> types, TypeFilterMode filterMode, BuilderPart ignoredEntity = null)
	{
		return CheckFlags(Physics.OverlapBox(obb.position, obb.extents, obb.rotation, layerMask, QueryTriggerInteraction.Collide), volume, types, filterMode, ignoredEntity);
	}

	public static bool CheckBounds(Bounds bounds, int layerMask, DeployVolume volume)
	{
		return CheckFlags(Physics.OverlapBox(bounds.center, bounds.extents, Quaternion.identity, layerMask, QueryTriggerInteraction.Collide), volume);
	}

	private static bool CheckFlags(Collider[] list, DeployVolume volume, List<Type> types = null, TypeFilterMode filterMode = TypeFilterMode.Include, BuilderPart ignoredEntity = null)
	{
		if (!volume)
		{
			return true;
		}
		lastHit = null;
		for (int i = 0; i < list.Length; i++)
		{
			lastHit = list[i];
			BuilderPart colliderBp = GetColliderBp(lastHit);
			if (!colliderBp)
			{
				return true;
			}
			if (colliderBp == PlaceCheck.placeBp || (blockOverlapOnly && (bool)colliderBp.deploy) || (ignoredEntity != null && colliderBp != null && colliderBp == ignoredEntity))
			{
				continue;
			}
			if ((bool)colliderBp && types != null)
			{
				Type type = colliderBp.GetType();
				bool flag = types.Contains(type);
				if ((filterMode == TypeFilterMode.Include && !flag) || ((filterMode == TypeFilterMode.Ignore) & flag))
				{
					continue;
				}
			}
			ColliderInfo component = list[i].gameObject.GetComponent<ColliderInfo>();
			if (((bool)component && component.HasFlag(ColliderInfo.Flags.OnlyBlockBuildingBlock) && !volume.IsBuildingBlock) || ((bool)component && volume.ignore != 0 && component.HasFlag(volume.ignore)))
			{
				continue;
			}
			if (volume.entityGroups.Length == 0 && volume.entityList.Length == 0)
			{
				return true;
			}
			if (volume.entityGroups.Length != 0)
			{
				EntityListScriptableObject[] array = volume.entityGroups;
				foreach (EntityListScriptableObject entityListScriptableObject in array)
				{
					if ((bool)entityListScriptableObject && CheckEntityList(colliderBp, entityListScriptableObject.entities, trueIfAnyFound: true))
					{
						return true;
					}
				}
			}
			if (volume.entityList.Length != 0 && CheckEntityList(colliderBp, volume.entityList, volume.entityMode == EntityMode.IncludeList))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckEntityList(BuilderPart entity, BuilderPart[] entities, bool trueIfAnyFound)
	{
		if (entities == null || entities.Length == 0)
		{
			return true;
		}
		bool flag = false;
		foreach (BuilderPart builderPart in entities)
		{
			if ((bool)builderPart && entity.id == builderPart.id)
			{
				flag = true;
				break;
			}
		}
		if (!trueIfAnyFound)
		{
			return !flag;
		}
		return flag;
	}

	public static BuilderPart GetColliderBp(Collider col)
	{
		if (!col)
		{
			return null;
		}
		BuilderPart component = col.transform.root.GetComponent<BuilderPart>();
		if ((bool)component)
		{
			return component;
		}
		return null;
	}

	public static bool ShouldApplyVolumeForEntity(DeployVolume volume, BuilderPart entity)
	{
		if (volume.entityList == null || volume.entityGroups == null || (volume.entityList.Length == 0 && volume.entityGroups.Length == 0))
		{
			return true;
		}
		if (volume.entityGroups.Length != 0)
		{
			EntityListScriptableObject[] array = volume.entityGroups;
			foreach (EntityListScriptableObject entityListScriptableObject in array)
			{
				if (CheckEntityList(entity, entityListScriptableObject.entities, trueIfAnyFound: true))
				{
					return true;
				}
			}
		}
		if (volume.entityList.Length != 0)
		{
			return CheckEntityList(entity, volume.entityList, volume.entityMode == EntityMode.IncludeList);
		}
		return false;
	}
}
