using System.Collections;
using UnityEngine;

public class PlacePart : MonoBehaviour
{
	public static BuilderSystem cs;

	public static RaycastHit hit;

	private bool placed;

	private block pblock;

	private Collider col;

	private Transform t;

	public bool twoSided;

	public bool levelUpPart;

	public bool midWall;

	public bool frameDeploy;

	public bool conditionBlocked;

	public static bool rampHigh;

	public static bool walldir;

	public static bool contPlace;

	public static bool clickWait;

	private void OnMouseEnter()
	{
		if (pblock == null)
		{
			t = transform;
			pblock = t.parent.GetComponent<block>();
			col = t.GetComponent<Collider>();
		}
		if (contPlace || BuilderSystem.disableInput || cupboardRange.inst.enabled || BuilderSystem.editMode || BuilderUI.inst.mouseOverUI)
		{
			return;
		}
		if (pblock.found && cs.BPinfo.found)
		{
			if (!RayPlaceGround.heightAdjust)
			{
				extendArrow.inst.alignWith(t.position, -t.right);
				PlaceOn();
			}
			return;
		}
		if ((bool)cs.BPinfo.block)
		{
			if (cs.BPinfo.block.wall && cs.BPinfo.block.edgeCols.Length != 0)
			{
				if (extendArrow.inst.tog.isOn)
				{
					extendArrow.inst.arrow.SetPositionAndRotation(t.position, t.rotation * Quaternion.Euler(0f, 0f, 90f));
				}
			}
			else if (cs.BPinfo.floor && !pblock.found)
			{
				extendArrow.inst.alignWith(t.position, -t.right);
			}
		}
		if (Input.GetMouseButton(0) && placeOptions.continuous && !clickWait)
		{
			if (!placeOptions.allowOverlap && (bool)cs.BPinfo.block && cs.BPinfo.block.continuous && !RayPlaceGround.heightAdjust && (!pblock.wall || cs.BPinfo.floor))
			{
				PlaceOn();
				if (!PlaceCheck.blocked)
				{
					StartCoroutine(placeObjWait(cs.BPinfo.gameObject));
				}
			}
		}
		else
		{
			PlaceOn();
		}
	}

	private void OnMouseOver()
	{
		if (cs.swapCheck)
		{
			contPlace = false;
			PlaceOn();
		}
		if (Input.anyKey && (Inputs.map.PartRotateLeft.WasPressedThisFrame() || Inputs.map.PartRotateRight.WasPressedThisFrame()) && (bool)cs.BPinfo.block && cs.BPinfo.block.wall)
		{
			walldir = !walldir;
			cs.BPinfo._transform.Rotate(0f, 180f, 0f);
		}
		if (twoSided && cs.BPinfo.floor && !contPlace && col.Raycast(CameraCtrl.mouseRay, out hit, 150f))
		{
			PlaceCheck.blocked = false;
			Transform transform = cs.BPinfo._transform;
			_ = transform.rotation;
			if (Vector3.Dot(hit.point - t.position, t.right) > 0f)
			{
				transform.rotation = t.rotation * Quaternion.AngleAxis(180f, Vector3.up);
			}
			else
			{
				transform.rotation = t.rotation;
			}
			extendArrow.inst.alignWith(t.position, -transform.right);
			cs.BPinfo.placeCheck.blockPartCheck();
		}
	}

	private void OnMouseExit()
	{
		if (!contPlace)
		{
			BuilderSystem.inst.hidePlacePart();
		}
		else
		{
			extendArrow.inst.hideArrow();
		}
		if (BuilderSystem.multiplayer && (bool)cs.BPinfo.block)
		{
			Sender.sendObj = null;
			Sender.send(12);
		}
		enabled = false;
	}

	private void OnMouseDown()
	{
		if (!clickWait && placed && !BuilderUI.inst.mouseOverUI && !BuilderSystem.disableInput)
		{
			StartCoroutine(placeObjWait(cs.BPinfo.gameObject));
		}
	}

	private bool compatibleCheck()
	{
		if ((bool)cs.BPinfo.block)
		{
			block block2 = cs.BPinfo.block;
			if (placeOptions.ignoreRules && !frameDeploy && !block2.pillar)
			{
				return true;
			}
			if (frameDeploy)
			{
				return false;
			}
			if (conditionBlocked && block2.roof)
			{
				return false;
			}
			if (block2.found && !pblock.found)
			{
				return false;
			}
			if (block2.floor && pblock.found)
			{
				return false;
			}
			if (midWall && !block2.floor)
			{
				return false;
			}
			if (block2.stairs)
			{
				if (block2.steps || block2.ramp)
				{
					if (pblock.floor && pblock.tri)
					{
						return false;
					}
				}
				else if (block2.tri != pblock.tri)
				{
					return false;
				}
				if (pblock.wall || pblock.frame || pblock.roof)
				{
					return false;
				}
			}
			if (pblock.wall && block2.roof)
			{
				return true;
			}
			if (pblock.ramp && !block2.ramp)
			{
				return false;
			}
			if (cs.BPinfo.block.pillar)
			{
				return false;
			}
			return true;
		}
		if (cs.BPinfo.deploy.frameWall && frameDeploy && pblock.wall)
		{
			return true;
		}
		if (cs.BPinfo.deploy.frameFloor && frameDeploy && pblock.floor && pblock.tri == cs.BPinfo.tri)
		{
			return true;
		}
		return false;
	}

	private void PlaceOn()
	{
		placed = false;
		enabled = true;
		if (BuilderSystem.editMode || BuilderSystem.placeMode || !compatibleCheck())
		{
			return;
		}
		Transform transform = cs.BPinfo._transform;
		placed = true;
		transform.SetPositionAndRotation(t.position, t.rotation);
		BuilderPart bPinfo = cs.BPinfo;
		if ((bool)bPinfo.deploy)
		{
			bPinfo.placeCheck.placeOnSocketCheck();
		}
		else
		{
			block block2 = bPinfo.block;
			if (!block2)
			{
				return;
			}
			if (bPinfo.found)
			{
				transform.Translate(Vector3.down * 0.5f);
			}
			else if (block2.wall)
			{
				Vector3 to = CameraCtrl.inst.cam.transform.position - transform.position;
				float num = Vector3.Angle(transform.right, to);
				if (walldir)
				{
					if (num <= 89f)
					{
						transform.Rotate(0f, 180f, 0f);
					}
				}
				else if (num >= 90f)
				{
					transform.Rotate(0f, 180f, 0f);
				}
			}
			else if (block2.roof)
			{
				if (!pblock.roof && !pblock.wall)
				{
					transform.Rotate(0f, 180f, 0f);
				}
			}
			else if (cs.BPinfo.block.stairs)
			{
				if (cs.BPinfo.block.spiral)
				{
					extendArrow.inst.alignWith(cs.BPinfo.origin.position, Vector3.up);
				}
				else if (block2.steps || block2.ramp)
				{
					if (pblock.ramp)
					{
						PlaceCheck.skipSockets = false;
					}
					else
					{
						PlaceCheck.skipSockets = true;
						if (block2.ramp)
						{
							if (pblock.tri)
							{
								transform.Translate(Vector3.down * 0.25f);
							}
							else
							{
								transform.Translate(Vector3.right * 1f);
								if (rampHigh)
								{
									transform.Translate(Vector3.up * 0.25f);
								}
							}
						}
						else if (!pblock.tri || pblock.floor)
						{
							transform.Translate(Vector3.right * 1f);
						}
						else
						{
							transform.Translate(Vector3.down * 0.5f);
						}
					}
				}
			}
			bPinfo.placeCheck.blockPartCheck();
		}
		if (BuilderSystem.multiplayer)
		{
			Sender.sendObj = bPinfo;
			Sender.send(12);
		}
	}

	private IEnumerator placeObjWait(GameObject obj)
	{
		if (pblock.wall || pblock.floor)
		{
			StartCoroutine(ClickWait());
		}
		cs.StartCoroutine(cs.continuousWait());
		yield return new WaitForFixedUpdate();
		if (!obj)
		{
			yield break;
		}
		if (PlaceCheck.blocked)
		{
			PlaceCheck.sendLastPlacementError();
			yield break;
		}
		float num = pblock.owner.level;
		if (pblock.halfHeight)
		{
			if (pblock.found)
			{
				num = 0.5f;
			}
			if (levelUpPart)
			{
				num += 0.5f;
			}
			if (pblock.floor)
			{
				num -= 0.5f;
			}
		}
		else if (levelUpPart)
		{
			num = ((!midWall) ? (num + 1f) : (num + 0.5f));
		}
		cs.placeObj(0, num);
	}

	private IEnumerator ClickWait()
	{
		clickWait = true;
		yield return new WaitForSeconds(0.1f);
		clickWait = false;
	}

	public bool FullOverlapCheck(BuilderPart bp)
	{
		if ((bool)bp.deploy)
		{
			return true;
		}
		Vector3 vector = (bp.origin ? bp.origin.position : bp._transform.position);
		Collider[] array = Physics.OverlapSphere(vector, 0.25f, 14, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
			if (!(component == bp))
			{
				Vector3 vector2 = (component.origin ? component.origin.position : component._transform.position);
				MonoBehaviour.print((vector - vector2).sqrMagnitude);
				if ((vector - vector2).sqrMagnitude < 0.01f)
				{
					return false;
				}
			}
		}
		return true;
	}
}
