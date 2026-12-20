using UnityEngine;

public class Deploy : MonoBehaviour
{
	public enum Upkeep
	{
		none,
		normal,
		external
	}

	public enum Ground
	{
		norm,
		none,
		noAlign,
		heightAdjust
	}

	public enum Water
	{
		none,
		under,
		on,
		underOnly
	}

	public enum Place
	{
		norm,
		up,
		forward,
		down,
		downAlign,
		top,
		sign,
		none,
		backward,
		snap,
		snapMulti,
		snapReplace
	}

	public enum copyPaste
	{
		none,
		flip,
		up90,
		r90,
		origin
	}

	public Material mat;

	public Material selectMat;

	public VisualRange visRange;

	public igniteThis ignitable;

	public LockEntity lockEnt;

	public lightCtrl lc;

	public Upkeep upkeep;

	public Ground ground;

	public Water water;

	public Place place;

	public copyPaste copypaste;

	public bool construction;

	public bool frameWall;

	public bool frameFloor;

	public bool windowPart;

	public bool shelf;

	public bool mirrorFlip;

	public bool onWall;

	public bool vertical;

	public bool rotAngleSnap;

	public bool placedOnNoRot;

	public bool overOpening;

	public Transform offset;

	public Transform bottom;

	public Transform origin;

	public Transform[] snapPoints;

	public Transform socketCollider;

	public Transform getClosestSnap(Vector3 hitPos)
	{
		int num = 0;
		float num2 = 100f;
		for (int i = 0; i < snapPoints.Length; i++)
		{
			float magnitude = (snapPoints[i].position - hitPos).magnitude;
			if (magnitude < num2)
			{
				num2 = magnitude;
				num = i;
			}
		}
		return snapPoints[num];
	}

	public BuilderPart getParentBlock(BuilderPart bp)
	{
		if (frameFloor)
		{
			Collider[] array = Physics.OverlapSphere(bp._transform.GetChild(0).position, 0.01f, 512, QueryTriggerInteraction.Collide);
			for (int i = 0; i < array.Length; i++)
			{
				BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
				if ((bool)component && component != bp && (bool)component.block && component.block.frame)
				{
					return component;
				}
			}
			return null;
		}
		Vector3 position = bp._transform.position;
		bp.gameObject.layer = 2;
		Vector3 vector = Vector3.down;
		if ((bool)bp.door || frameWall)
		{
			vector = Vector3.up;
			position += new Vector3(0f, 0.7f, 0f);
		}
		else
		{
			position += new Vector3(0f, 0.2f, 0f);
			if (windowPart)
			{
				vector = -vector;
			}
		}
		if (Physics.Raycast(position, vector, out var hitInfo, 0.3f, 16384))
		{
			GameObject gameObject = hitInfo.collider.gameObject;
			if (gameObject.CompareTag("block"))
			{
				return gameObject.GetComponent<BuilderPart>();
			}
		}
		if (!bp.hidden)
		{
			bp.setLayer();
		}
		return null;
	}

	public bool PlaceOnSnapMulti(Transform t)
	{
		if (snapPoints.Length == 0 || snapPoints[0].name != BuilderSystem.inst.BPinfo.name + "_snap")
		{
			return false;
		}
		RaycastHit hitInfo;
		if (snapPoints.Length == 1)
		{
			t.SetPositionAndRotation(snapPoints[0].position, snapPoints[0].rotation);
			if (name == "vending_machine")
			{
				PlaceCheck.blocked = false;
			}
		}
		else if (Physics.Raycast(CameraCtrl.mouseRay, out hitInfo, 150f))
		{
			Transform closestSnap = getClosestSnap(hitInfo.point);
			t.SetPositionAndRotation(closestSnap.position, closestSnap.rotation);
		}
		return true;
	}

	public void visualRangeInteract(int state)
	{
		if (!visRange || visRange.type == VisualRange.Type.placement)
		{
			return;
		}
		if (!visRange.visable)
		{
			bool flag = false;
			if (state == 0)
			{
				flag = false;
			}
			if (state == 1)
			{
				flag = true;
			}
			visRange.rend.enabled = flag;
			if ((bool)visRange.rend2)
			{
				visRange.rend2.enabled = flag;
			}
		}
		if (state == 2)
		{
			visualRangeToggle(!visRange.visable);
		}
	}

	public void visualRangeToggle(bool state)
	{
		if ((bool)visRange && visRange.visable != state)
		{
			visRange.rend.enabled = state;
			if ((bool)visRange.rend2)
			{
				visRange.rend2.enabled = state;
			}
			visRange.visable = state;
		}
	}

	public void visualRangeHideFloor(bool state)
	{
		if ((bool)visRange && visRange.visable)
		{
			visRange.rend.enabled = state;
			if ((bool)visRange.rend2)
			{
				visRange.rend2.enabled = state;
			}
		}
	}

	[ContextMenu("assign mat")]
	private void assignMat()
	{
		mat = GetComponent<BuilderPart>().rend[0].sharedMaterial;
	}
}
