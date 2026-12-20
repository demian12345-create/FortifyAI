using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Stability : MonoBehaviour
{
	public static Stability inst;

	public bool raidMode;

	[HideInInspector]
	public bool colorView;

	[HideInInspector]
	public bool fullColorView = true;

	public GameObject colorGreyout;

	private bool fireWait;

	private List<BuilderPart> hidden = new List<BuilderPart>();

	public LayerMask deploysMask;

	public LayerMask rocketMask;

	private BuilderSystem sys;

	private AudioSource AS;

	public Toggle stabViewToggle;

	public Toggle hideToggle;

	public GameObject textOver;

	public GameObject raidPanel;

	public GameObject crosshair;

	public GameObject colors;

	public Toggle[] weaponTogs;

	public GameObject MLRSrocket;

	public Transform MLRStarget;

	public InputField MLRSinput;

	public GameObject shell_stblt;

	public GameObject sedan;

	public GameObject lastCar;

	public int mode = -2;

	public GameObject[] weaponPrefabs;

	public Text[] weaponTexts;

	public int usedCount;

	private void Awake()
	{
		inst = this;
		sys = BuilderSystem.inst;
		AS = sys.GetComponent<AudioSource>();
		colorView = false;
	}

	private void Update()
	{
		if (!raidMode)
		{
			return;
		}
		if (Input.anyKey)
		{
			if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
			{
				weaponTogs[0].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
			{
				weaponTogs[1].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
			{
				weaponTogs[2].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
			{
				weaponTogs[3].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5))
			{
				weaponTogs[4].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
			{
				weaponTogs[5].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7))
			{
				weaponTogs[6].isOn = true;
			}
			if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8))
			{
				weaponTogs[7].isOn = true;
			}
		}
		if (mode == -3)
		{
			if (fireWait)
			{
				return;
			}
			if (Physics.Raycast(CameraCtrl.inst.fireFrom.position, CameraCtrl.inst.fireFrom.forward, out var hitInfo, 250f, 256))
			{
				MLRStarget.position = Vector3.Lerp(MLRStarget.position, hitInfo.point, 0.5f);
				if (Inputs.map.Fire.WasPressedThisFrame())
				{
					MLRStarget.position = new Vector3(0f, -1000f, 0f);
					StartCoroutine(MLRS(hitInfo.point));
				}
			}
			else
			{
				MLRStarget.position = new Vector3(0f, -1000f, 0f);
			}
		}
		else
		{
			if (Inputs.map.Fire.WasPressedThisFrame() && !fireWait)
			{
				StartCoroutine(fire());
			}
			if (Input.GetKeyDown(KeyCode.B) && lastCar != null)
			{
				lastCar.GetComponent<Car>().rocket();
			}
		}
	}

	public void RaidMode()
	{
		if (!raidMode)
		{
			raidMode = true;
			Symmetry.inst.symTog.isOn = false;
			sys.hidePlacePart();
			if (sys.showRanges)
			{
				sys.showRangesTog.isOn = false;
			}
			crosshair.SetActive(value: true);
			raidPanel.SetActive(value: true);
			resetCounts();
			enabled = true;
			if (wiring.inst.on)
			{
				wiring.inst.wireTog.isOn = false;
			}
			if (hideToggle.isOn)
			{
				hideToggle.isOn = false;
			}
			RayPlace.noPlace = true;
			Device.disabled = true;
			if (BuilderSystem.editMode)
			{
				BuilderUI.inst.editToggle.isOn = false;
			}
			if (CameraCtrl.inst.mode == CameraCtrl.Mode.third)
			{
				CameraCtrl.avatar.swapPlayerItems(fireMode: true);
			}
			if (cupboardRange.inst.tog.isOn)
			{
				cupboardRange.inst.tog.isOn = false;
			}
			infoSpotPanel.inst.toggleSpots(hide: true);
			foreach (wire wire in BuilderSystem.wireList)
			{
				if ((bool)wire)
				{
					wire.showWire(state: false);
				}
			}
			sys.objList.Clear();
			MGMT.inst.undoList.Clear();
			PrepParts(reset: false);
			ShowStability();
			return;
		}
		raidMode = false;
		crosshair.SetActive(value: false);
		raidPanel.SetActive(value: false);
		RayPlace.noPlace = false;
		sys.rpOverCheck();
		Device.disabled = false;
		enabled = false;
		if (CameraCtrl.inst.mode == CameraCtrl.Mode.third)
		{
			CameraCtrl.avatar.swapPlayerItems(fireMode: false);
		}
		foreach (wire wire2 in BuilderSystem.wireList)
		{
			if ((bool)wire2)
			{
				wire2.showWire(state: true);
			}
		}
		MLRStarget.gameObject.SetActive(value: false);
		MGMT.inst.getDestroyObjs(clearScene: false);
		StartCoroutine(MGMT.inst.destroySlowly());
		if (hideToggle.isOn)
		{
			hideToggle.isOn = false;
		}
		foreach (BuilderPart bp in hidden)
		{
			if ((bool)bp)
			{
				bp.SetMaterial();
				bp.gameObject.SetActive(value: true);
				int num = sys.bpList.FindIndex((BuilderPart x) => x.id >= bp.id);
				if (num > -1)
				{
					sys.bpList.Insert(num, bp);
				}
				else
				{
					sys.bpList.Add(bp);
				}
				if (bp.deviceIs(typeof(autoTurret)))
				{
					(bp.device as autoTurret).stabilityExitCheck();
				}
			}
		}
		hidden.Clear();
		sys.SetPlaceColMode(off: false);
	}

	public void resetStabilityMode()
	{
		MGMT.inst.getDestroyObjs(clearScene: false);
		StartCoroutine(MGMT.inst.destroySlowly());
		resetCounts();
		StartCoroutine(waitToDestruct());
		sys.bpList = new List<BuilderPart>(hidden);
		PrepParts(reset: true);
	}

	private void PrepParts(bool reset)
	{
		for (int num = sys.bpList.Count - 1; num >= 0; num--)
		{
			if (!(sys.bpList[num] == null))
			{
				BuilderPart builderPart = sys.bpList[num];
				GameObject gameObject = builderPart.gameObject;
				if (!reset)
				{
					hidden.Add(builderPart);
					gameObject.SetActive(value: false);
				}
				if (builderPart.stability == -1f)
				{
					sys.bpList.RemoveAt(num);
				}
				else
				{
					builderPart = cloneObj(gameObject);
					sys.bpList[num] = builderPart;
					builderPart.gameObject.SetActive(value: true);
					block block2 = builderPart.block;
					if ((bool)block2)
					{
						builderPart.health = sys.tierHealth[builderPart.tier];
						Transform[] edgeCols = block2.edgeCols;
						for (int i = 0; i < edgeCols.Length; i++)
						{
							edgeCols[i].gameObject.SetActive(value: false);
						}
						GameObject[] baseCols = block2.baseCols;
						for (int i = 0; i < baseCols.Length; i++)
						{
							baseCols[i].SetActive(value: false);
						}
						if ((bool)block2.frameCol)
						{
							block2.frameCol.gameObject.SetActive(value: false);
						}
						if (block2.wall)
						{
							if ((bool)block2.frameCol)
							{
								block2.frameCol.gameObject.SetActive(value: false);
							}
							if (builderPart.col is MeshCollider)
							{
								(builderPart.col as MeshCollider).convex = false;
							}
						}
						else if (block2.ramp)
						{
							(builderPart.col as MeshCollider).convex = true;
						}
					}
					else
					{
						builderPart.health = builderPart.info.HP;
						if ((bool)builderPart.door && builderPart.door.open)
						{
							StartCoroutine(builderPart.door.changeDoorMeshState(state: false, audio: false, send: false));
						}
						if (!builderPart.deploy.shelf && builderPart.col is MeshCollider)
						{
							(builderPart.col as MeshCollider).convex = true;
						}
						LODGroup component = builderPart.gameObject.GetComponent<LODGroup>();
						if (component != null)
						{
							component.ForceLOD(0);
						}
					}
				}
			}
		}
		for (int num2 = sys.bpList.Count - 1; num2 >= 0; num2--)
		{
			if ((bool)sys.bpList[num2].deploy)
			{
				supportCheck(sys.bpList[num2]);
			}
		}
		BuilderSystem.inst.checkAllConditionals(clearNeighbors: true);
	}

	private void supportCheck(BuilderPart bp)
	{
		if ((bp.deploy.ground == Deploy.Ground.noAlign || bp.deploy.ground == Deploy.Ground.heightAdjust) && !bp.device)
		{
			bp.stability = 100f;
			return;
		}
		bp.stability = 0f;
		if (bp.deploy.windowPart || bp.deploy.frameFloor || bp.deploy.frameWall || (bool)bp.door)
		{
			BuilderPart parentFromSocket = bp.placeCheck.getParentFromSocket();
			if (parentFromSocket != null)
			{
				bp.stability = 100f;
				if (parentFromSocket.sList == null)
				{
					parentFromSocket.sList = parentFromSocket.gameObject.AddComponent<SupportList>();
				}
				parentFromSocket.sList.sParts.Add(bp);
			}
			else
			{
				bp.raidDestroy(Vector3.zero);
			}
			return;
		}
		bool flag = true;
		SocketMod[] socketMods = bp.placeCheck.socketMods;
		foreach (SocketMod socketMod in socketMods)
		{
			if (socketMod is SocketMod_AreaCheck)
			{
				SocketMod_AreaCheck socketMod_AreaCheck = socketMod as SocketMod_AreaCheck;
				if (socketMod_AreaCheck.wantsInside && !socketMod_AreaCheck.SupportCheck())
				{
					flag = false;
				}
			}
			else if (socketMod is SocketMod_SphereCheck)
			{
				SocketMod_SphereCheck socketMod_SphereCheck = socketMod as SocketMod_SphereCheck;
				if (socketMod_SphereCheck.wantsCollide && !socketMod_SphereCheck.SupportCheck())
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			bp.raidDestroy(Vector3.zero);
		}
		else
		{
			bp.stability = 100f;
		}
	}

	private IEnumerator waitToDestruct()
	{
		yield return new WaitForSeconds(0.5f);
	}

	private IEnumerator waitShowStability()
	{
		PrepParts(reset: false);
		yield return new WaitForSeconds(0.5f);
		ShowStability();
	}

	public void setColorView()
	{
		colorView = !colorView;
		colors.SetActive(colorView);
		if (colorView && Staging.inst.stageMode)
		{
			Staging.inst.stageMode = false;
			Staging.inst.stageTog.SetIsOnWithoutNotify(value: false);
			Staging.inst.stageTog.GetComponent<toggleColor>().OnToggleValueChanged(isOn: false);
		}
		for (int i = 0; i < sys.bpList.Count; i++)
		{
			BuilderPart builderPart = sys.bpList[i];
			if ((bool)builderPart)
			{
				builderPart.SetMaterial();
			}
		}
	}

	public void setFullColorView()
	{
		fullColorView = !fullColorView;
		colorGreyout.SetActive(!fullColorView);
		for (int i = 0; i < sys.bpList.Count; i++)
		{
			BuilderPart builderPart = sys.bpList[i];
			if ((bool)builderPart)
			{
				builderPart.SetMaterial();
			}
		}
	}

	private void ShowStability()
	{
		for (int i = 0; i < sys.bpList.Count; i++)
		{
			BuilderPart builderPart = sys.bpList[i];
			if (!(builderPart == null) && (bool)builderPart.block && builderPart.stability < 0.05f)
			{
				builderPart.raidDestroy(Vector3.zero);
			}
		}
	}

	public bool SetMaterialCheck(BuilderPart bp)
	{
		if (colorView)
		{
			bp.SetStabilityMat();
		}
		if (!raidMode)
		{
			return false;
		}
		if ((double)bp.stability < 0.05)
		{
			return true;
		}
		return false;
	}

	public void ChangeWeaponType(int type)
	{
		if (mode != type)
		{
			fireWait = false;
			mode = type;
			MLRStarget.gameObject.SetActive(mode == -3);
		}
	}

	private IEnumerator fire()
	{
		if (CameraCtrl.inst.mode == CameraCtrl.Mode.third)
		{
			CameraCtrl.avatar.cannonSmoke.Play();
		}
		fireWait = true;
		if (mode == -2)
		{
			AS.Play();
			Object.Instantiate(shell_stblt, CameraCtrl.inst.fireFrom.position, CameraCtrl.inst.fireFrom.rotation);
		}
		else if (mode == -1)
		{
			AS.Play();
			lastCar = Object.Instantiate(sedan, CameraCtrl.inst.fireFrom.position, CameraCtrl.inst.fireFrom.rotation);
		}
		else
		{
			AS.Play();
			Object.Instantiate(weaponPrefabs[mode], CameraCtrl.inst.fireFrom.position, CameraCtrl.inst.fireFrom.rotation);
			weaponTexts[mode].text = (1 + int.Parse(weaponTexts[mode].text)).ToString();
		}
		yield return new WaitForSeconds(0.5f);
		fireWait = false;
	}

	private IEnumerator MLRS(Vector3 targetPos)
	{
		float targetAreaRadius = 10f;
		float RocketDamageRadius = 5f;
		int radiusModIndex = 0;
		float[] radiusMods = new float[4]
		{
			0.1f,
			0.2f,
			1f / 3f,
			2f / 3f
		};
		int count = int.Parse(MLRSinput.text);
		count = Mathf.Clamp(count, 1, 12);
		fireWait = true;
		for (int i = 0; i < count; i++)
		{
			yield return new WaitForSeconds(0.5f);
			float num = 1f;
			if (radiusModIndex < radiusMods.Length)
			{
				num = radiusMods[radiusModIndex];
			}
			radiusModIndex++;
			Vector2 vector = Random.insideUnitCircle * (targetAreaRadius - RocketDamageRadius) * num;
			Vector3 position = targetPos + new Vector3(vector.x, 50f, vector.y);
			Object.Instantiate(MLRSrocket, position, Quaternion.Euler(90f, 0f, 0f));
		}
		yield return new WaitForSeconds(5f);
		fireWait = false;
	}

	public void resetCounts()
	{
		Text[] array = weaponTexts;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = "0";
		}
	}

	private BuilderPart cloneObj(GameObject obj)
	{
		BuilderPart component = Object.Instantiate(obj).GetComponent<BuilderPart>();
		component.sObj = null;
		component.setLayer();
		return component;
	}
}
