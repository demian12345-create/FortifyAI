using UnityEngine;

public class RayPlace : MonoBehaviour
{
	public static bool placing;

	public static bool noPlace;

	public static BuilderSystem sys;

	private Transform placeTF;

	private BuilderPart bp;

	private Deploy deploy;

	private bool snap;

	public static RaycastHit hit;

	private void OnMouseEnter()
	{
		enterCheck();
	}

	public void enterCheck()
	{
		if (bp == null)
		{
			bp = transform.root.GetComponent<BuilderPart>();
		}
		if (noPlace || (bool)sys.BPinfo.block)
		{
			return;
		}
		deploy = sys.BPinfo.deploy;
		if (deploy.place == Deploy.Place.snap || deploy.place == Deploy.Place.snapMulti || (deploy.place == Deploy.Place.none && !placeOptions.ignoreRules))
		{
			return;
		}
		bool flag = true;
		placeTF = sys.BPinfo._transform;
		if (deploy.ground == Deploy.Ground.noAlign || deploy.ground == Deploy.Ground.heightAdjust)
		{
			placeTF.rotation = Quaternion.Euler(0f, placeTF.eulerAngles.y, 0f);
		}
		if ((bool)bp.block)
		{
			snap = bp.block.rayPlaceSnapCheck(sys.BPinfo.name);
			if (bp.block.wall)
			{
				if (deploy.overOpening)
				{
					bp.wallConvexSwap(state: true);
				}
				if (bp.block.wallType == block.WallType.doorway && sys.BPinfo.name == "vending_machine")
				{
					flag = false;
				}
				if (sys.BPinfo.name == "fireplace")
				{
					flag = false;
				}
			}
		}
		enabled = flag || placeOptions.ignoreRules;
	}

	private void OnMouseExit()
	{
		snap = false;
		if (!noPlace)
		{
			enabled = false;
			sys.hidePlacePart();
			bp.wallConvexSwap(state: false);
		}
	}

	private void Update()
	{
		if (noPlace || !placeTF || !deploy)
		{
			enabled = false;
		}
		else
		{
			if (!BuilderSystem.placeMode || BuilderSystem.editMode || Stability.inst.raidMode || BuilderUI.inst.mouseOverUI)
			{
				return;
			}
			if (!Physics.Raycast(CameraCtrl.mouseRay, out hit, 150f))
			{
				sys.hidePlacePart();
				return;
			}
			placeTF.position = hit.point;
			if ((bool)bp.block && snap)
			{
				Transform snapPoint = bp.block.snapPoint;
				if (Vector3.Distance(hit.point, snapPoint.position) < 0.05f)
				{
					sys.BPinfo._transform.SetPositionAndRotation(snapPoint.position, snapPoint.rotation);
				}
			}
			if (deploy.water == Deploy.Water.on && hit.point.y < -0.1f)
			{
				if ((bool)deploy.offset)
				{
					placeTF.Translate(placeTF.position - deploy.offset.position, Space.World);
				}
				else
				{
					placeTF.position = new Vector3(hit.point.x, -0.1f, hit.point.z);
				}
				placeTF.rotation = Quaternion.Euler(0f, placeTF.eulerAngles.y, 0f);
			}
			else if (deploy.place == Deploy.Place.down)
			{
				Quaternion quaternion = Quaternion.Euler(0f, placeTF.eulerAngles.y, 0f);
				PlaceCheck.anglePass = angleCheck(quaternion);
				placeTF.rotation = quaternion;
			}
			else
			{
				Vector3 placeDirection = getPlaceDirection(deploy, placeTF);
				Quaternion identity = Quaternion.identity;
				if (deploy.vertical)
				{
					if (deploy.place == Deploy.Place.up && !deploy.offset)
					{
						identity = ((!verticalSurfaceCheck(hit.normal)) ? (Quaternion.FromToRotation(placeDirection, hit.normal) * placeTF.rotation) : Quaternion.LookRotation(Vector3.down, hit.normal));
					}
					else
					{
						identity = Quaternion.FromToRotation(placeDirection, hit.normal) * placeTF.rotation;
						if (verticalSurfaceCheck(hit.normal))
						{
							identity = Quaternion.Euler(identity.eulerAngles.x, identity.eulerAngles.y, 0f);
						}
					}
				}
				else
				{
					identity = Quaternion.FromToRotation(placeDirection, hit.normal) * placeTF.rotation;
				}
				placeTF.rotation = identity;
				if (deploy.rotAngleSnap && verticalSurfaceCheck(hit.normal))
				{
					if ((bool)deploy.offset || deploy.place == Deploy.Place.norm || deploy.place == Deploy.Place.backward)
					{
						placeTF.RotateAround(placeTF.position, placeTF.forward, 0f - sys.rotAngleSnapAmount);
					}
					else if (deploy.place == Deploy.Place.up)
					{
						placeTF.RotateAround(placeTF.position, placeTF.up, sys.rotAngleSnapAmount);
					}
					else
					{
						placeTF.RotateAround(placeTF.position, placeTF.forward, sys.rotAngleSnapAmount);
					}
				}
				if ((bool)deploy.offset)
				{
					placeTF.Translate(placeTF.position - deploy.offset.position, Space.World);
				}
				PlaceCheck.anglePass = angleCheck(identity);
			}
			PlaceCheck.deployPartCheck();
			if (Input.GetMouseButtonDown(0))
			{
				if (PlaceCheck.blocked)
				{
					PlaceCheck.sendLastPlacementError();
					return;
				}
				sys.placeObj(0, bp.level);
				placeTF = sys.BPinfo._transform;
			}
		}
	}

	public static Vector3 getPlaceDirection(Deploy deploy, Transform t)
	{
		Vector3 result = t.up;
		if ((deploy.vertical && deploy.place != Deploy.Place.up) || deploy.place == Deploy.Place.backward)
		{
			result = -t.forward;
		}
		if (deploy.place == Deploy.Place.forward)
		{
			result = t.forward;
		}
		if ((bool)deploy.offset && deploy.place == Deploy.Place.up)
		{
			result = deploy.offset.up;
		}
		if (deploy.place == Deploy.Place.downAlign)
		{
			result = -t.up;
		}
		return result;
	}

	private bool flatSurfaceCheck(Vector3 dir)
	{
		float num = Vector3.Dot(Vector3.up, dir);
		if (!(num > 0.95f))
		{
			return num < -0.95f;
		}
		return true;
	}

	private bool verticalSurfaceCheck(Vector3 dir)
	{
		return Mathf.Abs(Vector3.Dot(Vector3.up, dir)) <= 0.06f;
	}

	private bool angleCheck(Quaternion rot)
	{
		if (placeOptions.ignoreRules)
		{
			return true;
		}
		if (sys.BPinfo.info.angleLimit > 0f && Mathf.Acos(Mathf.Clamp(Vector3.Dot(Vector3.up, (rot * Vector3.up).normalized), -1f, 1f)) * 57.29578f >= sys.BPinfo.info.angleLimit)
		{
			return false;
		}
		return true;
	}

	private void OnEnable()
	{
		placing = true;
	}

	private void OnDisable()
	{
		placing = false;
	}
}
