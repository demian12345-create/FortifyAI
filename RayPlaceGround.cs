using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayPlaceGround : MonoBehaviour
{
	private Collider col;

	private BuilderSystem sys;

	public static bool heightAdjust = false;

	public static bool blocked = false;

	public bool cave;

	public bool caveblock;

	private float foundMax = 0.5f;

	private float foundMin = -0.49f;

	private float groundOffset;

	public static RayPlaceGround overThis;

	public static List<RayPlaceGround> terrains = new List<RayPlaceGround>();

	private RaycastHit hit;

	private void Awake()
	{
		blocked = false;
		heightAdjust = false;
		sys = BuilderSystem.inst;
		col = GetComponent<Collider>();
		enabled = false;
		terrains.Add(this);
		overThis = null;
	}

	private void OnMouseEnter()
	{
		enterCheck();
	}

	public void enterCheck()
	{
		if (!RayPlace.noPlace)
		{
			overThis = this;
			enabled = true;
			BuilderPart bPinfo = sys.BPinfo;
			if ((bool)bPinfo.deploy && (bPinfo.deploy.ground == Deploy.Ground.noAlign || bPinfo.deploy.ground == Deploy.Ground.heightAdjust))
			{
				bPinfo._transform.rotation = Quaternion.Euler(0f, bPinfo._transform.eulerAngles.y, 0f);
			}
			if (!placeOptions.ignoreRules)
			{
				foundMax = 0.5f;
			}
			else
			{
				foundMax = 1000f;
			}
		}
	}

	private void OnMouseExit()
	{
		if (enabled)
		{
			if (!heightAdjust)
			{
				sys.hidePlacePart();
			}
			else
			{
				extendArrow.inst.hideArrow();
			}
			enabled = false;
		}
		overThis = null;
	}

	private void Update()
	{
		if (RayPlace.noPlace)
		{
			return;
		}
		BuilderPart bPinfo = BuilderSystem.inst.BPinfo;
		Transform transform = sys.BPinfo._transform;
		if (BuilderUI.inst.mouseOverUI)
		{
			if (!sys.inProgress)
			{
				sys.hidePlacePart();
			}
			heightAdjust = false;
		}
		else if (BuilderSystem.placeMode)
		{
			if (!placeOptions.allowOverlap && caveblock)
			{
				PlaceCheck.blocked = true;
			}
			if (!col.Raycast(CameraCtrl.mouseRay, out hit, 150f))
			{
				return;
			}
			Vector3 point = hit.point;
			if (!heightAdjust)
			{
				transform.position = point;
			}
			if (bPinfo.deploy.water == Deploy.Water.on && (double)point.y < -0.1)
			{
				if ((bool)bPinfo.deploy.offset)
				{
					transform.position = new Vector3(point.x, -0.2f, point.z);
				}
				else
				{
					transform.position = new Vector3(point.x, -0.1f, point.z);
				}
				transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
				if (Input.GetMouseButtonDown(0) && !PlaceCheck.blocked)
				{
					sys.placeObj(0, 1f);
				}
				return;
			}
			if (bPinfo.deploy.ground == Deploy.Ground.norm || blocked)
			{
				if ((bool)bPinfo.deploy.offset)
				{
					transform.Translate(transform.position - bPinfo.deploy.offset.position, Space.World);
					transform.rotation = Quaternion.FromToRotation(bPinfo.deploy.offset.up, hit.normal) * transform.rotation;
				}
				else
				{
					Vector3 fromDirection = transform.up;
					if (bPinfo.deploy.place == Deploy.Place.forward)
					{
						fromDirection = transform.forward;
					}
					else if (bPinfo.deploy.place == Deploy.Place.backward)
					{
						fromDirection = -transform.forward;
					}
					transform.rotation = Quaternion.FromToRotation(fromDirection, hit.normal) * transform.rotation;
				}
			}
			else if (bPinfo.deploy.ground != Deploy.Ground.noAlign && bPinfo.deploy.ground == Deploy.Ground.heightAdjust)
			{
				if (!heightAdjust)
				{
					_ = transform.position + new Vector3(0f, groundOffset, 0f);
					if (Input.GetMouseButtonDown(0) && !PlaceCheck.blocked)
					{
						StartCoroutine(heightAdjustDeploy(bPinfo));
					}
				}
				return;
			}
			if (blocked)
			{
				PlaceCheck.incompatible = true;
			}
			if (bPinfo.info.angleLimit > 0f && bPinfo.info.angleLimit < Vector3.Angle(hit.normal, Vector3.up))
			{
				PlaceCheck.anglePass = false;
			}
			PlaceCheck.UpdateBlockedState();
			if (Input.GetMouseButtonDown(0))
			{
				if (PlaceCheck.blocked)
				{
					PlaceCheck.sendLastPlacementError();
				}
				else
				{
					sys.placeObj(0, 1f);
				}
			}
		}
		else
		{
			if (!bPinfo.found || PlacePart.contPlace || heightAdjust)
			{
				return;
			}
			if (col.Raycast(CameraCtrl.mouseRay, out hit, 150f))
			{
				transform.position = hit.point;
				float num = 0.5f;
				if (bPinfo.tri)
				{
					num = 0.288f;
				}
				Vector3 vector = transform.TransformPoint(Vector3.right * num);
				transform.position = vector + new Vector3(0f, groundOffset, 0f);
				extendArrow.inst.alignOnGround(transform.position, -transform.right);
				bPinfo.placeCheck.blockPartCheck();
				if (Input.GetMouseButtonDown(0))
				{
					StartCoroutine(heightAdjustBlock(vector));
				}
			}
			else if (sys.BPinfo != null)
			{
				sys.hidePlacePart();
			}
		}
	}

	public static void ChangedPart()
	{
		BuilderPart bPinfo = BuilderSystem.inst.BPinfo;
		heightAdjust = false;
		extendArrow.inst.hideArrow();
		blocked = (bool)bPinfo.deploy && bPinfo.deploy.ground == Deploy.Ground.none;
		if (!bPinfo.block)
		{
			caveCheckAll();
		}
	}

	private IEnumerator heightAdjustBlock(Vector3 pos)
	{
		BuilderPart bp = sys.BPinfo;
		heightAdjust = true;
		bool place = false;
		while (!Input.GetMouseButtonUp(0) && heightAdjust && (bool)bp)
		{
			groundOffset += Input.GetAxis("Mouse Y") * 0.5f;
			groundOffset = Mathf.Clamp(groundOffset, foundMin, foundMax);
			bp._transform.position = new Vector3(pos.x, pos.y + groundOffset, pos.z);
			bp.placeCheck.blockPartCheck();
			place = !PlaceCheck.blocked;
			yield return null;
		}
		if (heightAdjust & place)
		{
			sys.placeObj(0, 1f);
		}
		else
		{
			PlaceCheck.sendLastPlacementError();
			sys.hidePlacePart();
		}
		heightAdjust = false;
	}

	private IEnumerator heightAdjustDeploy(BuilderPart bp)
	{
		heightAdjust = true;
		bool place = false;
		float groundOffsetY = 0f;
		Vector3 pos = bp._transform.position;
		float max = 0f - bp.deploy.bottom.localPosition.y;
		while (!Input.GetMouseButtonUp(0) && heightAdjust && (bool)bp)
		{
			groundOffsetY += Input.GetAxis("Mouse Y") * 0.5f;
			groundOffsetY = Mathf.Clamp(groundOffsetY, 0f, max);
			bp._transform.position = new Vector3(pos.x, pos.y + groundOffsetY, pos.z);
			place = !PlaceCheck.blocked;
			yield return null;
		}
		if (heightAdjust & place)
		{
			sys.placeObj(0, 1f);
		}
		else
		{
			sys.hidePlacePart();
		}
		heightAdjust = false;
		PlaceCheck.blocked = false;
	}

	public static void setLayer(int layer)
	{
		for (int num = terrains.Count - 1; num >= 0; num--)
		{
			if (terrains[num] == null)
			{
				terrains.Remove(terrains[num]);
			}
			else
			{
				terrains[num].gameObject.layer = layer;
			}
		}
	}

	public static void caveCheckAll()
	{
		for (int num = terrains.Count - 1; num >= 0; num--)
		{
			if (terrains[num] == null)
			{
				terrains.Remove(terrains[num]);
			}
			else
			{
				terrains[num].caveCheck();
			}
		}
	}

	public void caveCheck()
	{
		if (cave)
		{
			if (sys.BPinfo.name == "furnace_large")
			{
				caveblock = true;
			}
			else if (sys.BPinfo.name == "water_catcher")
			{
				caveblock = true;
			}
			else if (sys.BPinfo.name == "water_catcher_large")
			{
				caveblock = true;
			}
			else
			{
				caveblock = false;
			}
		}
	}

	private void OnDestory()
	{
		terrains.Remove(this);
	}
}
