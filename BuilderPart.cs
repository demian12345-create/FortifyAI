using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class BuilderPart : MonoBehaviour
{
	public static BuilderSystem cs;

	private static Material matref;

	public partInfo info;

	[HideInInspector]
	public Transform _transform;

	public int id;

	[HideInInspector]
	public int instId;

	public float level = 1f;

	public Renderer[] rend;

	public Collider col;

	public Transform center;

	[HideInInspector]
	public bool mouseEnter;

	[HideInInspector]
	public static bool placedOn;

	[HideInInspector]
	public bool selected;

	[HideInInspector]
	public bool hidden;

	public float stability;

	[HideInInspector]
	public float health;

	[HideInInspector]
	public int edgeDist = 1;

	[HideInInspector]
	public int stage = 1;

	public int strucId;

	[HideInInspector]
	public bool check;

	public bool tri;

	public bool found;

	public bool floor;

	public int placedRotate;

	public GameObject sObj;

	public SupportList sList;

	public block block;

	public Device device;

	public door door;

	public Deploy deploy;

	public symmetryGroup sg;

	public Transform origin;

	public PlaceCheck placeCheck;

	public BuilderPartChild bpChild;

	private Coroutine doubleClickWait;

	public int tier
	{
		get
		{
			if ((bool)block)
			{
				return block.tier;
			}
			return 5;
		}
		set
		{
			if ((bool)block)
			{
				block.tier = value;
			}
		}
	}

	private void OnMouseEnter()
	{
		MouseEnter();
	}

	public void MouseEnter()
	{
		if (!BuilderUI.inst.mouseOverUI && !RayPlaceGround.heightAdjust)
		{
			enterCheck();
		}
	}

	public void enterCheck()
	{
		if ((wiring.inst.on && !device) || cupboardRange.inst.enabled || cs.inProgress)
		{
			return;
		}
		mouseEnter = true;
		if (!BuilderSystem.disableInput)
		{
			if (BuilderSystem.editMode)
			{
				wallpaperPanel.inst.placeGuideEnter(this);
			}
			if ((bool)deploy && !BuilderSystem.editMode && !wiring.inst.on)
			{
				deploy.visualRangeInteract(1);
			}
			selectPart();
			UpdateInfo();
		}
	}

	private void OnMouseOver()
	{
		MouseOver();
	}

	public void MouseOver()
	{
		if (BuilderSystem.disableInput || RayPlaceGround.heightAdjust)
		{
			return;
		}
		if (BuilderUI.inst.mouseOverUI)
		{
			if (mouseEnter)
			{
				MouseExit();
			}
		}
		else if (!mouseEnter)
		{
			enterCheck();
		}
		else if (Inputs.map.Remove.WasPressedThisFrame())
		{
			if (!wiring.inst.isWirePlacing())
			{
				cursorOver.inst.allOff();
				deletePart();
			}
		}
		else
		{
			if (Stability.inst.raidMode)
			{
				return;
			}
			if (cs.swapCheck)
			{
				cursorOver.inst.setActive(1, on: false);
				placeOnCheck();
			}
			bool flag = false;
			if ((bool)block)
			{
				if (BuilderSystem.editMode)
				{
					if (block.wall)
					{
						if (!selected || !BuilderSystem.placeMode)
						{
							flag = true;
						}
					}
					else if (placedRotate > 0 && !block.roof)
					{
						flag = true;
					}
				}
			}
			else
			{
				if (placedRotate > 0)
				{
					flag = true;
				}
				if (RayPlace.placing)
				{
					flag = false;
				}
				if (!BuilderSystem.editMode && !wiring.inst.on && (bool)cs.BPinfo.deploy && cs.BPinfo.deploy.place == Deploy.Place.snapMulti)
				{
					placedOn = deploy.PlaceOnSnapMulti(cs.BPinfo._transform);
				}
			}
			if (!flag || (placedOn && !cs.BPinfo.block))
			{
				return;
			}
			float rotationInput = getRotationInput(placedRotate);
			if (rotationInput != 0f && !BuilderUI.inst.mouseOverUI)
			{
				if ((bool)sg && Symmetry.inst.isOn)
				{
					sg.groupRotate(rotationInput);
				}
				rotatePart(rotationInput);
			}
		}
	}

	private void OnMouseDown()
	{
		MouseDown();
	}

	public void MouseDown()
	{
		if (!mouseEnter || BuilderUI.inst.mouseOverUI)
		{
			return;
		}
		if (doubleClickWait == null)
		{
			doubleClickWait = StartCoroutine(DoubleClickWait());
			if (placePanelSwap.inst.pickTog.isOn)
			{
				placePanelSwap.inst.partPicker(this);
				return;
			}
			if (RustCopyPaste.getCenter)
			{
				RustCopyPaste.inst.SetCenter(_transform.position);
				return;
			}
			dragSelection();
			if (BuilderSystem.editMode)
			{
				return;
			}
			if (placedOn)
			{
				float num = level;
				int mode = 1;
				if ((bool)cs.BPinfo.block)
				{
					if (block.wall)
					{
						if (block.halfHeight)
						{
							if (!cs.BPinfo.block.halfHeight)
							{
								num += 0.5f;
							}
						}
						else if (cs.BPinfo.block.halfHeight)
						{
							num -= 0.5f;
						}
					}
					else if (cs.BPinfo.block.halfHeight)
					{
						if (block.found)
						{
							num = 0.5f;
						}
						else
						{
							num = ((!floor) ? (num + 0.5f) : (num - 0.5f));
						}
					}
					if (PlaceCheck.socketOccupied)
					{
						cs.BPinfo.placeCheck.DestroyPlacedOn(this);
						PlaceCheck.blocked = false;
					}
				}
				else
				{
					if (cs.BPinfo.name == "elevator")
					{
						if (PlaceCheck.blocked)
						{
							return;
						}
						if ((bool)deploy)
						{
							num++;
						}
					}
					else if (name.StartsWith("barricade_sandbags"))
					{
						string text = "";
						if (name.EndsWith("1"))
						{
							text = "barricade_sandbags_2";
						}
						else if (name.EndsWith("2"))
						{
							text = "barricade_sandbags";
						}
						else if (name == "barricade_sandbags")
						{
							text = "barricade_sandbags_4";
						}
						else if (name.EndsWith("4"))
						{
							text = "barricade_sandbags_1";
						}
						UnityEngine.Object.Destroy(cs.BPinfo.gameObject);
						GameObject gameObject = MGMT.inst.prefabList[BuilderSystem.inst.findPrefabIndex(text)];
						cs.BPinfo = UnityEngine.Object.Instantiate(gameObject, _transform.position, _transform.rotation).GetComponent<BuilderPart>();
						cs.BPinfo.name = gameObject.name;
						PlaceCheck.blocked = false;
						MGMT.inst.undoListInsert();
						MGMT.inst.addDeletedPart(this, undo: true);
						BuilderSystem.inst.destroyPart(this, audio: false, receive: false);
					}
					else if (cs.BPinfo.deploy.place == Deploy.Place.snapMulti)
					{
						mode = ((name == "vending_machine") ? 2 : 0);
					}
					if (PlaceCheck.socketOccupied)
					{
						cs.BPinfo.placeCheck.DestroySocketOccupier();
						PlaceCheck.blocked = false;
					}
				}
				if (PlaceCheck.blocked)
				{
					PlaceCheck.sendLastPlacementError();
					return;
				}
				placedOn = false;
				cs.placeObj(mode, num);
				cursorOver.inst.setActive(1, on: false);
			}
			if ((bool)deploy)
			{
				if ((bool)door && (wiring.inst.on || !BuilderSystem.inst.BPinfo.deviceIs(typeof(doorController))))
				{
					StartCoroutine(door.changeDoorMeshState(!door.open, audio: true, send: true));
				}
				if ((bool)deploy.ignitable && (bool)deploy.ignitable)
				{
					deploy.ignitable.ignite();
				}
			}
		}
		else
		{
			if ((bool)deploy)
			{
				deploy.visualRangeInteract(2);
			}
			doubleClickWait = null;
		}
	}

	private void OnMouseExit()
	{
		MouseExit();
	}

	public void MouseExit()
	{
		if (RayPlaceGround.heightAdjust || !mouseEnter)
		{
			return;
		}
		mouseEnter = false;
		if ((bool)deploy)
		{
			deploy.visualRangeInteract(0);
			if ((bool)deploy.lockEnt)
			{
				locks.inst.codePanelInput.text = "";
			}
			if (!selected)
			{
				selectMaterial(select: false);
			}
		}
		else
		{
			if (!selected)
			{
				selectMaterial(select: false);
			}
			if (BuilderSystem.editMode)
			{
				wallpaperPanel.inst.placeGuideExit();
			}
		}
		if (placedOn)
		{
			cs.BPinfo._transform.position = new Vector3(0f, -1000f, 0f);
			cs.BPinfo.placeCheck.enabled = true;
		}
		placedOn = false;
		PlaceCheck.socketOccupied = false;
		cursorOver.inst.allOff();
	}

	private void placeOnCheck()
	{
		Transform transform = cs.BPinfo._transform;
		BuilderPart bPinfo = cs.BPinfo;
		if ((bool)bPinfo.deploy)
		{
			if (bPinfo.deploy.place == Deploy.Place.snap || bPinfo.deploy.place == Deploy.Place.snapReplace)
			{
				if (bPinfo.deploy.place == Deploy.Place.snapReplace)
				{
					Transform transform2 = _transform.Find("barricade_sandbags_snap");
					if ((bool)transform2)
					{
						bPinfo.placeCheck.enabled = false;
						PlaceCheck.blocked = false;
						bPinfo.placeCheck.setPlaceMaterial();
						PlaceOnSnap(transform2);
					}
				}
				else
				{
					Transform transform3 = _transform.Find(bPinfo.name + "_snap");
					if ((bool)transform3)
					{
						PlaceOnSnap(transform3);
						bPinfo.placeCheck.placeOnSocketCheck();
					}
				}
			}
			else
			{
				if (((bool)bPinfo.deploy && bPinfo.deploy.place == Deploy.Place.snapMulti) || !block)
				{
					return;
				}
				if (block.found || block.floor)
				{
					float num = Mathf.Round(Vector3.SignedAngle(_transform.forward, transform.forward, Vector3.up)) % 2.5f;
					if (!Mathf.Approximately(num, 0f))
					{
						transform.Rotate(Vector3.up, 0f - num);
					}
				}
				if (block.wall)
				{
					if (block.frame && bPinfo.deploy.frameWall)
					{
						PlaceOn(replace: true);
					}
					else if (bPinfo.deploy.windowPart && block.wallType == block.WallType.window)
					{
						PlaceOn(replace: false);
					}
					else if (name == "wall" && bPinfo.name == "fireplace")
					{
						PlaceOn(replace: false);
					}
					else if (block.wallType == block.WallType.doorway && (bPinfo.name == "vending_machine" || ((bool)bPinfo.door && bPinfo.door.type == door.Type.door && !bPinfo.deploy.frameWall)))
					{
						PlaceOn(replace: false);
					}
				}
				if (bPinfo.deploy.frameFloor && block.frame && block.floor && tri == bPinfo.tri)
				{
					PlaceOn(replace: true);
				}
			}
		}
		else
		{
			if ((bool)deploy)
			{
				return;
			}
			if (block.wall)
			{
				if (bPinfo.block.wall)
				{
					PlaceOn(replace: true);
					return;
				}
				if (bPinfo.block.found && block.GetSocketNamed("wall male").connections.Count == 0)
				{
					PlaceOn(replace: false);
					return;
				}
			}
			else if (bPinfo.block.frame && bPinfo.floor)
			{
				if (floor && tri == bPinfo.tri)
				{
					PlaceOn(replace: true);
					return;
				}
			}
			else if (block.spiral)
			{
				if (bPinfo.block.spiral && tri == bPinfo.tri)
				{
					PlaceOn(replace: false);
					return;
				}
			}
			else if (block.frame)
			{
				if (block.wall && bPinfo.block.wall)
				{
					PlaceOn(replace: true);
					return;
				}
				if (bPinfo.floor && bPinfo.tri == tri)
				{
					PlaceOn(replace: true);
					return;
				}
			}
			else
			{
				if (bPinfo.block.spiral && block.spiral)
				{
					PlaceOn(replace: false);
					return;
				}
				if (bPinfo.block.stairs && (block.floor || block.found) && tri == bPinfo.tri)
				{
					PlaceOn(replace: false);
					return;
				}
			}
			if (placeOptions.ignoreRules && block.found && bPinfo.found && tri == bPinfo.tri)
			{
				transform.rotation = _transform.rotation;
				transform.position = _transform.position + new Vector3(0f, 1f, 0f);
				placedOn = true;
			}
		}
	}

	private void PlaceOn(bool replace)
	{
		if (BuilderSystem.editMode)
		{
			return;
		}
		Transform transform = cs.BPinfo._transform;
		if ((bool)cs.BPinfo.deploy)
		{
			transform.SetPositionAndRotation(_transform.position, _transform.rotation);
			if (cs.BPinfo.name == "vending_machine")
			{
				transform.RotateAround(_transform.position, Vector3.up, -90f);
			}
			else if (cs.BPinfo.name == "fireplace")
			{
				Vector3 to = BuilderSystem.inst._transform.position - transform.position;
				if (Vector3.Angle(transform.right, to) <= 89f)
				{
					transform.Rotate(0f, 90f, 0f);
				}
				else
				{
					transform.Rotate(0f, -90f, 0f);
				}
				transform.Translate(Vector3.forward * 0.325f);
			}
			else
			{
				if (cs.BPinfo.deploy.windowPart)
				{
					transform.Translate(Vector3.up * 0.333f);
				}
				replace = cs.BPinfo.placeCheck.placeOnSocketCheck();
			}
		}
		else
		{
			block block2 = cs.BPinfo.block;
			if (block2.stairs)
			{
				if (block2.spiral && block.spiral)
				{
					Transform transform2 = _transform.Find("snapPoint");
					transform.SetPositionAndRotation(transform2.position, transform2.rotation);
					extendArrow.inst.alignWith(block2.owner.origin.position, Vector3.up);
				}
				else
				{
					if (col.Raycast(CameraCtrl.mouseRay, out var hitInfo, 150f))
					{
						Transform closestEdgeCol = block.getClosestEdgeCol(hitInfo.point);
						transform.SetPositionAndRotation(closestEdgeCol.position, closestEdgeCol.rotation);
						if (block2.spiral)
						{
							extendArrow.inst.alignWith(block2.owner.origin.position, Vector3.up);
						}
					}
					if (block2.steps)
					{
						PlaceCheck.skipSockets = true;
						transform.Translate(Vector3.right * 1f, Space.Self);
					}
					if (block2.ramp)
					{
						PlaceCheck.skipSockets = true;
						transform.position += new Vector3(0f, 0.25f, 0f);
						transform.Translate(Vector3.right * 1f, Space.Self);
					}
				}
			}
			else if (block2.found)
			{
				transform.position = _transform.position - new Vector3(0f, 0.5f, 0f);
				transform.rotation = _transform.rotation;
				Vector3 to2 = BuilderSystem.inst._transform.position - transform.position;
				if (Vector3.Angle(transform.right, to2) <= 89f)
				{
					transform.Rotate(0f, 180f, 0f);
				}
				cs.BPinfo.placeCheck.blockPartCheck();
			}
			else
			{
				transform.SetPositionAndRotation(_transform.position, _transform.rotation);
				cs.BPinfo.placeCheck.blockPartCheck();
			}
		}
		if (replace)
		{
			ReplaceIconCheck();
		}
		placedOn = true;
	}

	private void PlaceOnSnap(Transform snapT)
	{
		cs.BPinfo._transform.SetPositionAndRotation(snapT.position, snapT.rotation);
		PlaceCheck.blocked = !placeOptions.ignoreRules && deviceIs(typeof(elevator)) && !(device as elevator).stackLimitCheck();
		placedOn = true;
	}

	public void UpdateInfo()
	{
		TextMeshProUGUI text = cursorOver.inst.text;
		if (stability == -2f)
		{
			text.text = "";
		}
		else if (Stability.inst.raidMode)
		{
			string text2 = Mathf.Round(health).ToString();
			if ((bool)block)
			{
				string text3 = Mathf.Round(stability * 100f).ToString();
				text.text = text2 + "/" + cs.tierHealth[block.tier] + " HP\n" + text3;
			}
			else
			{
				text.text = text2 + "/" + info.HP + " HP\n";
			}
			cursorOver.inst.setActive(0, on: true);
		}
		else if ((bool)block)
		{
			if (!BuilderSystem.placeMode && stability < 1f)
			{
				text.text = Mathf.Round(stability * 100f).ToString();
				cursorOver.inst.setActive(0, on: true);
			}
		}
		else if ((bool)deploy.lockEnt && deploy.lockEnt.code.Length > 1)
		{
			locks.inst.codePanelInput.text = deploy.lockEnt.code;
		}
	}

	public void dragSelection()
	{
		if (BuilderSystem.editMode && !Stability.inst.raidMode && !RectSelection.mouse3rectSelect)
		{
			if (!selected)
			{
				cs.objList.Add(gameObject);
				selected = true;
				selectMaterial(select: true);
			}
			else
			{
				cs.objList.Remove(gameObject);
				selected = false;
				selectMaterial(select: false);
			}
		}
	}

	public void selectPart()
	{
		if (!BuilderSystem.editMode)
		{
			selectMaterial(select: true);
			if (!Stability.inst.raidMode && !wiring.inst.on)
			{
				placeOnCheck();
			}
		}
		else
		{
			if (RectSelection.mouse3rectSelect || cs.inProgress || AlignStructure.inst.on || RayPlaceGround.heightAdjust)
			{
				return;
			}
			selectMaterial(select: true);
			if (Input.GetMouseButton(0) && !BuilderUI.inst.mouseOverUI)
			{
				if (selected)
				{
					selected = false;
					cs.objList.Remove(gameObject);
				}
				else
				{
					selected = true;
					cs.objList.Add(gameObject);
				}
			}
		}
	}

	public void deletePart()
	{
		if (Stability.inst.raidMode)
		{
			if (!hidden && stability != -2f)
			{
				AudioPlayer.inst.playAtPoint(_transform.position, 1);
				cursorOver.inst.setActive(0, on: false);
				if ((bool)block)
				{
					block.destroyed = true;
					block.UpdateNeighborLinks(removed: true);
				}
				raidDestroy(Vector3.zero);
			}
		}
		else if (BuilderSystem.editMode)
		{
			if (!selected)
			{
				selected = true;
				cs.objList.Add(gameObject);
			}
		}
		else
		{
			if (placedOn && (bool)cs.BPinfo)
			{
				cs.BPinfo.placeCheck.enabled = true;
			}
			placedOn = false;
			cs.BPinfo._transform.position = new Vector3(0f, -1000f, 0f);
			MGMT.inst.undoListInsert();
			MGMT.inst.addDeletedPart(this, undo: true);
			cs.destroyPart(this, audio: true, receive: false);
		}
	}

	public void SetMaterial()
	{
		if (selected)
		{
			return;
		}
		Renderer[] array;
		if ((bool)deploy)
		{
			if (Staging.inst.stageMode && (!device || !(device is electricLight)))
			{
				matref = Staging.inst.stageMats[stage];
			}
			else
			{
				matref = deploy.mat;
			}
			array = rend;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].sharedMaterial = matref;
			}
			return;
		}
		if (Staging.inst.stageMode)
		{
			matref = Staging.inst.stageMats[stage];
			if ((bool)block.wallpaper)
			{
				block.wallpaper.setMaterialOther(matref);
			}
		}
		else
		{
			if (Stability.inst.colorView)
			{
				SetStabilityMat();
				return;
			}
			matref = BuilderSystem.inst.tierMats[block.tier];
			if ((bool)block.wallpaper)
			{
				block.wallpaper.setMaterial();
			}
		}
		array = rend;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sharedMaterial = matref;
		}
	}

	public void SetStabilityMat()
	{
		if (selected)
		{
			return;
		}
		int num = 0;
		if (!((double)stability < 0.05))
		{
			num = (((double)stability < 0.1) ? 1 : (((double)stability < 0.2) ? 2 : (((double)stability < 0.4) ? 3 : (((double)stability < 0.6) ? 4 : ((!((double)stability < 0.8)) ? 6 : 5)))));
		}
		if (num > 1 && !Stability.inst.fullColorView)
		{
			matref = BuilderSystem.inst.tierMats[block.tier];
			if ((bool)block.wallpaper)
			{
				block.wallpaper.setMaterial();
			}
		}
		else
		{
			matref = BuilderSystem.inst.stabMats[num];
			if ((bool)block.wallpaper)
			{
				block.wallpaper.setMaterialOther(matref);
			}
		}
		for (int i = 0; i < rend.Length; i++)
		{
			if (rend[i].sharedMaterial != matref)
			{
				rend[i].sharedMaterial = matref;
			}
		}
	}

	public void selectMaterial(bool select)
	{
		if (select)
		{
			if ((bool)deploy)
			{
				if ((bool)deploy.selectMat)
				{
					Renderer[] array = rend;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].sharedMaterial = deploy.selectMat;
					}
				}
				else
				{
					Renderer[] array = rend;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].sharedMaterial = cs.highLight;
					}
				}
			}
			else
			{
				Renderer[] array = rend;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].sharedMaterial = cs.highLight;
				}
				if ((bool)block.wallpaper)
				{
					block.wallpaper.setMaterialOther(cs.highLightWallpaper);
				}
			}
		}
		else
		{
			SetMaterial();
		}
	}

	public bool deviceIs(Type type)
	{
		if (!device || device.GetType() != type)
		{
			return false;
		}
		return true;
	}

	public string GetCodeString()
	{
		if (!deploy || !deploy.lockEnt)
		{
			return "";
		}
		return deploy.lockEnt.code;
	}

	public bool GetDoorState()
	{
		if (!door)
		{
			return false;
		}
		return door.open;
	}

	public void setLayer()
	{
		if ((bool)block)
		{
			gameObject.layer = 14;
			return;
		}
		if (deploy.construction)
		{
			gameObject.layer = 14;
			return;
		}
		if ((bool)device && device is doorController)
		{
			gameObject.layer = 24;
			return;
		}
		gameObject.layer = 13;
		if ((bool)bpChild)
		{
			bpChild.gameObject.layer = 13;
		}
	}

	private IEnumerator DoubleClickWait()
	{
		yield return new WaitForSeconds(0.6f);
		doubleClickWait = null;
	}

	private void ReplaceIconCheck()
	{
		if ((PlaceCheck.volumesCheck && !placeOptions.allowOverlap) || PlaceCheck.socketOccupied)
		{
			cursorOver.inst.setActive(1, on: true);
		}
	}

	public void applyDamage(Damage.DamageTypeList damageList, Vector3 hitPos)
	{
		if (!Stability.inst.raidMode || stability == -2f)
		{
			return;
		}
		if ((bool)deploy)
		{
			float num = 1f;
			for (int i = 0; i < info.protection.Length; i++)
			{
				damageList.Scale((Damage.DamageType)i, 1f - Mathf.Clamp(info.protection[i] * num, -1f, 1f));
			}
		}
		else
		{
			for (int j = 0; j < Damage.damageTypeCount; j++)
			{
				damageList.Scale((Damage.DamageType)j, 1f - Mathf.Clamp(Damage.tierProtection[block.tier, j] * 1f, -1f, 1f));
			}
		}
		health -= damageList.Total();
		if (health <= 0f)
		{
			health = 0f;
			raidDestroy(hitPos);
		}
		if (mouseEnter)
		{
			UpdateInfo();
		}
	}

	public void rotatePart(float rot)
	{
		if (center == null)
		{
			_transform.Rotate(Vector3.up, rot);
		}
		else
		{
			_transform.RotateAround(center.position, Vector3.up, rot);
		}
		if ((bool)block)
		{
			block.UpdateNeighborLinks(removed: false);
		}
		if (BuilderSystem.multiplayer)
		{
			Sender.sendObj = this;
			Sender.sendFloat = rot;
			Sender.send(7);
		}
	}

	public void raidDestroy(Vector3 expPos)
	{
		if (stability == -2f)
		{
			return;
		}
		stability = -2f;
		if ((bool)block && Stability.inst.colorView)
		{
			rend[0].sharedMaterial = cs.stabMats[0];
		}
		GameObject gameObject = base.gameObject;
		if (gameObject.layer == 15 || !gameObject.activeSelf)
		{
			return;
		}
		gameObject.layer = 15;
		gameObject.tag = "destroy";
		if (col is MeshCollider)
		{
			(col as MeshCollider).convex = true;
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		if (rigidbody != null)
		{
			rigidbody.useGravity = true;
			if ((bool)block)
			{
				block.destroyed = true;
				block.UpdateNeighborLinks(removed: true);
				if (col is BoxCollider)
				{
					col.enabled = true;
				}
				StartCoroutine(raidDestroyWait(quick: false));
				rigidbody.mass = 15f;
			}
			else
			{
				StartCoroutine(raidDestroyWait(quick: true));
				if (deploy.ground == Deploy.Ground.noAlign || deploy.ground == Deploy.Ground.heightAdjust)
				{
					rigidbody.mass = 30f;
				}
				else
				{
					rigidbody.mass = 10f;
				}
			}
			if (expPos != Vector3.zero)
			{
				rigidbody.AddExplosionForce(50f, expPos, 3.5f, 0.5f, ForceMode.Impulse);
			}
			else
			{
				rigidbody.AddExplosionForce(50f, _transform.position, 1f, 0.5f, ForceMode.Impulse);
			}
		}
		if (CrashSound.count < 40)
		{
			gameObject.AddComponent<CrashSound>();
		}
		if (!(sList != null))
		{
			return;
		}
		for (int i = 0; i < sList.sParts.Count; i++)
		{
			BuilderPart builderPart = sList.sParts[i];
			if (builderPart != null && builderPart.gameObject.tag != "destroy" && builderPart.gameObject.activeSelf)
			{
				builderPart.raidDestroy(expPos);
			}
		}
	}

	private IEnumerator raidDestroyWait(bool quick)
	{
		if (quick)
		{
			yield return new WaitForSeconds(2f);
		}
		else
		{
			yield return new WaitForSeconds(UnityEngine.Random.Range(3f, 4f));
		}
		if (Stability.inst.raidMode)
		{
			cs.bpList.Remove(this);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	public void removeSymmetry()
	{
		if ((bool)sg)
		{
			UnityEngine.Object.Destroy(sg);
			sg = null;
		}
	}

	public void moved()
	{
		if (BuilderSystem.multiplayer)
		{
			Sender.sendObj = this;
			Sender.send(10);
		}
		if (isDevice(typeof(autoTurret)))
		{
			(device as autoTurret).UpdateInterferenceOnOthers(remove: true);
		}
		if (found && (bool)sObj)
		{
			sObj.GetComponent<rangeCircle>().movedPos(origin.position);
		}
	}

	public bool compareDirection(Transform otherTransform)
	{
		float num = Vector3.Angle(_transform.forward, otherTransform.forward);
		MonoBehaviour.print(num);
		return Mathf.Abs(num) < 0.02f;
	}

	public void wallConvexSwap(bool state)
	{
		if (!Stability.inst.raidMode && (bool)block && block.wall && (block.wallType == block.WallType.doorway || block.wallType == block.WallType.window))
		{
			(col as MeshCollider).convex = state;
		}
	}

	public bool isDevice(Type type)
	{
		if ((bool)device)
		{
			return device.GetType() == type;
		}
		return false;
	}

	private float getRotationInput(float amount)
	{
		bool flag = Inputs.map.PartRotateLeft.WasPressedThisFrame();
		bool flag2 = Inputs.map.PartRotateRight.WasPressedThisFrame();
		float num = Inputs.map.Scroll.ReadValue<float>();
		if ((flag | flag2) || num != 0f)
		{
			if (flag || num > 0f)
			{
				amount = 0f - amount;
			}
		}
		else
		{
			amount = 0f;
		}
		return amount;
	}

	public bool overlapCheck()
	{
		Vector3 vector = _transform.position;
		if ((bool)block)
		{
			vector = block.getBoundsCenter();
		}
		LayerMask layerMask = 16384;
		if ((bool)deploy && !deploy.construction)
		{
			layerMask = 8192;
		}
		Collider[] array = Physics.OverlapSphere(vector, 0.5f, layerMask, QueryTriggerInteraction.Collide);
		if (array.Length == 0)
		{
			return false;
		}
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			BuilderPart component = array2[i].transform.root.GetComponent<BuilderPart>();
			if ((bool)component && !(component == this) && component.id == id)
			{
				Vector3 a;
				if ((bool)component.block)
				{
					a = ((!component.block.roof) ? component.block.getBoundsCenter() : component._transform.position);
				}
				else
				{
					a = component.rend[0].bounds.center;
				}
				if (Vector3.Distance(a, vector) <= 0.05f)
				{
					return true;
				}
			}
		}
		return false;
	}
}
