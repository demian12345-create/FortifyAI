using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BuilderUI : MonoBehaviour
{
	public static BuilderUI inst;

	private BuilderSystem sys;

	public int scene;

	public Canvas mainCanvas;

	public Button saveButton;

	public Toggle menuToggle;

	public GameObject menuPanel;

	public GameObject cameraControls;

	public GameObject buildPanel;

	public Transform toolbarBg;

	public RectTransform symmetryBarRect;

	public Toggle editToggle;

	public Toggle saveSelectionTog;

	public modeToggle[] modeToggles;

	public Image modeColor;

	public Toggle screenshotToggle;

	public Toggle hideToggle;

	public Toggle mergeToggle;

	public InputField inputField;

	public GameObject quickMenu;

	public Toggle addCeilingTog;

	public Dropdown partFillOptions;

	public GameObject exitCanvas;

	public Toggle[] tierToggles;

	public GameObject guidePopUp;

	public Toggle snapTog;

	public Toggle[] includeToggles;

	public GameObject blockPanel;

	public Options options;

	public string[] lastUsed;

	private bool allowQuit;

	public bool mouseOverUI;

	private toggleParts[] buildPartToggles;

	private void Awake()
	{
		inst = this;
		sys = BuilderSystem.inst;
		saveSelectionTog.SetIsOnWithoutNotify(BuilderSystem.saveSelection);
		options.GetPrefs();
		menuPanel.SetActive(value: false);
		buildPartToggles = buildPanel.GetComponentsInChildren<toggleParts>();
	}

	private void Update()
	{
		mouseOverUI = EventSystem.current.IsPointerOverGameObject();
		if (!Input.anyKey)
		{
			return;
		}
		if (!BuilderSystem.disableInput || CameraCtrl.inst.screenshotMode)
		{
			if (Inputs.map.HideFloors.WasPressedThisFrame())
			{
				hideToggle.isOn = !hideToggle.isOn;
			}
			if (sys.hideMode)
			{
				if (Inputs.map.HideFloorsUp.WasPressedThisFrame())
				{
					BuilderHideFloors.inst.HideFloors(1, send: true);
					return;
				}
				if (Inputs.map.HideFloorDown.WasPressedThisFrame())
				{
					BuilderHideFloors.inst.HideFloors(-1, send: true);
					return;
				}
			}
		}
		if (Stability.inst.raidMode)
		{
			return;
		}
		if (Inputs.map.Menu.WasPressedThisFrame() && CameraCtrl.inst.mode != CameraCtrl.Mode.mount)
		{
			menuToggle.isOn = !menuToggle.isOn;
			return;
		}
		if (BuilderSystem.disableInput)
		{
			if (Inputs.map.Symmetry.WasPressedThisFrame() && Symmetry.inst.setCenterTog.isOn)
			{
				Symmetry.inst.hotkeyPressed();
			}
			return;
		}
		if (!wiring.inst.on)
		{
			if (!BuilderSystem.editMode && Inputs.map.SwapGroupPart.WasPressedThisFrame())
			{
				SwapSimilar(toggleParts.togGroupId);
			}
			if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
			{
				SwapSimilar(1);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
			{
				SwapSimilar(2);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
			{
				SwapSimilar(3);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
			{
				SwapSimilar(4);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5))
			{
				SwapSimilar(5);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
			{
				SwapSimilar(6);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7))
			{
				SwapSimilar(7);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8))
			{
				SwapSimilar(8);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9))
			{
				SwapSimilar(9);
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
			{
				SwapSimilar(0);
				return;
			}
		}
		if (!BuilderSystem.editMode && Inputs.map.HalfHeightMode.WasPressedThisFrame())
		{
			snapTog.isOn = !snapTog.isOn;
		}
		if (Inputs.map.ResourceCount.WasPressedThisFrame())
		{
			ResourceCount.inst.hotkeyPressed();
		}
		if (Inputs.map.Symmetry.WasPressedThisFrame())
		{
			Symmetry.inst.hotkeyPressed();
		}
		if (Inputs.map.EditMode.WasPressedThisFrame())
		{
			editToggle.isOn = !editToggle.isOn;
			return;
		}
		if (Inputs.map.BuildPlaceModes.WasPressedThisFrame())
		{
			if (BuilderSystem.placeMode)
			{
				modeToggles[0].toggle.isOn = true;
			}
			else
			{
				modeToggles[1].toggle.isOn = true;
			}
			return;
		}
		if (Inputs.map.WiringMode.WasPressedThisFrame() && DLC.DLC_owned)
		{
			wiring.inst.wireTog.isOn = !wiring.inst.wireTog.isOn;
			return;
		}
		if (Inputs.map.ExtendMode.WasPressedThisFrame())
		{
			extendArrow.inst.tog.isOn = !extendArrow.inst.tog.isOn;
			return;
		}
		if (Inputs.map.QuickMenu.WasPressedThisFrame() && !mouseOverUI)
		{
			quickMenu.SetActive(value: true);
			quickMenu.transform.position = Input.mousePosition;
		}
		if (Inputs.map.PartPicker.WasPressedThisFrame() && !wiring.inst.on)
		{
			if (!placePanelSwap.inst.pickTog.isOn)
			{
				placePanelSwap.inst.pickTog.isOn = true;
			}
			else
			{
				placePanelSwap.inst.pickTog.isOn = false;
			}
		}
	}

	public void setModeToggles(int index)
	{
		for (int i = 0; i < modeToggles.Length; i++)
		{
			if (i != index && modeToggles[i].On)
			{
				modeToggles[i].toggle.isOn = false;
				modeToggles[i].OffState();
			}
		}
	}

	public void raidToggleUI()
	{
		if (Stability.inst.raidMode)
		{
			if (ResourceCount.inst.resourcCountTog.isOn)
			{
				ResourceCount.inst.resourcCountTog.isOn = false;
			}
			int siblingIndex = toolbarBg.parent.childCount - 3;
			toolbarBg.SetSiblingIndex(siblingIndex);
		}
		else
		{
			toolbarBg.SetAsFirstSibling();
		}
		if (menuToggle.isOn)
		{
			menuToggle.isOn = false;
		}
		menuToggle.gameObject.SetActive(!menuToggle.gameObject.activeSelf);
	}

	public void inputOver(bool enter)
	{
		if (enter)
		{
			inputField.ActivateInputField();
			inputField.MoveTextEnd(shift: false);
		}
		else
		{
			inputField.DeactivateInputField();
		}
		BuilderSystem.disableInput = enter;
		CameraCtrl.inst.enabled = !enter;
	}

	public void disableInput(bool state)
	{
		BuilderSystem.disableInput = state;
		CameraCtrl.inst.enabled = !state;
	}

	public void ReloadScene()
	{
		MGMT.inst.clearLists();
		if (BuilderSystem.multiplayer)
		{
			fileList.inst.changeSaveInfo("");
			sys.ClearScene();
			sys.SceneLoader(sys.sceneDropDn.value + 1, null);
			Multiplayer.sendResetCmd(sys.currentScene.buildIndex, 0uL);
			Multiplayer.syncObjList.Clear();
			CameraCtrl.resetTransform();
		}
		else
		{
			MGMT.inst.getDestroyObjs(clearScene: true);
			cupboardRange.inst.rangeList.Clear();
			PlayerPrefs.SetInt("Scene", sys.sceneDropDn.value);
			SceneManager.LoadScene(0);
		}
	}

	public void screenshotModeState()
	{
		if (!CameraCtrl.inst.screenshotMode)
		{
			CameraCtrl.inst.screenshotMode = true;
			mainCanvas.enabled = false;
			BuilderSystem.disableInput = true;
			RayPlace.noPlace = true;
			return;
		}
		CameraCtrl.inst.screenshotMode = false;
		mainCanvas.enabled = true;
		BuilderSystem.disableInput = false;
		if (!BuilderSystem.editMode && !wiring.inst.on && !Stability.inst.raidMode)
		{
			RayPlace.noPlace = false;
		}
	}

	public void setTier(int tier)
	{
		tierToggles[tier].isOn = true;
	}

	public void setHalfSnap()
	{
		PlacePartFoundation.snapMode = !PlacePartFoundation.snapMode;
		sys.StartCoroutine(sys.swapCheckState());
	}

	public void Undo()
	{
		MGMT.inst.Undo();
	}

	public void Redo()
	{
		MGMT.inst.Redo();
	}

	private IEnumerator delayedHidePanel(GameObject panel)
	{
		yield return new WaitForSeconds(1f);
		panel.transform.GetChild(0).gameObject.SetActive(value: false);
	}

	public void pickScene()
	{
		PlayerPrefs.SetInt("Scene", sys.sceneDropDn.value);
	}

	public void saveSelection()
	{
		BuilderSystem.saveSelection = saveSelectionTog.isOn;
	}

	public void menu()
	{
		if (menuToggle.isOn)
		{
			menuPanel.SetActive(value: true);
			fileList.inst.loadList();
		}
		else
		{
			menuPanel.SetActive(value: false);
			inputOver(enter: false);
		}
	}

	public void swapActiveSelf(GameObject obj)
	{
		obj.SetActive(!obj.activeSelf);
	}

	public void rectSelectModeState()
	{
		sys.rectSelectMode = !sys.rectSelectMode;
		RectSelection.mouse3rectSelect = sys.rectSelectMode;
	}

	public void AlignEnabled()
	{
		GetComponent<AlignStructure>().enabled = true;
	}

	public void openLink(string URL)
	{
		Application.OpenURL(URL);
	}

	public void Exit(bool yes)
	{
		if (yes)
		{
			allowQuit = true;
			Application.Quit();
		}
		else
		{
			exitCanvas.SetActive(value: false);
		}
	}

	private void OnApplicationQuit()
	{
		if (SteamManager.Initialized && !allowQuit)
		{
			Application.CancelQuit();
			exitCanvas.SetActive(value: true);
		}
	}

	public void swapToggle(string partName)
	{
		if (BuilderSystem.editMode)
		{
			editToggle.isOn = false;
		}
		if (BuilderSystem.placeMode)
		{
			modeToggles[0].toggle.isOn = true;
		}
		toggleParts[] array = buildPartToggles;
		foreach (toggleParts toggleParts2 in array)
		{
			if (toggleParts2.name == partName)
			{
				toggleParts2.toggle.isOn = true;
				break;
			}
		}
	}

	private void SwapSimilar(int key)
	{
		string text = sys.BPinfo.name;
		if (text != lastUsed[key])
		{
			swapToggle(lastUsed[key]);
			return;
		}
		switch (key)
		{
		case 0:
			if (text == "floor_frame_tri")
			{
				swapToggle(IncludePartWith.inst.floorFrameTriPart);
			}
			else
			{
				swapToggle("floor_frame_tri");
			}
			break;
		case 1:
			if (text == "foundation")
			{
				swapToggle("foundation_tri");
			}
			else if (text == "foundation_tri")
			{
				swapToggle("foundation");
			}
			break;
		case 2:
			if (text == "floor")
			{
				swapToggle("floor_tri");
			}
			else if (text == "floor_tri")
			{
				swapToggle("floor");
			}
			break;
		case 3:
			switch (text)
			{
			case "wall":
				swapToggle("wall_half");
				break;
			case "wall_half":
				swapToggle("wall_low");
				break;
			case "wall_low":
				swapToggle("wall");
				break;
			}
			break;
		case 4:
			if (text == "wall_window")
			{
				swapToggle(IncludePartWith.inst.windowPart);
			}
			else
			{
				swapToggle("wall_window");
			}
			break;
		case 5:
			if (text == "wall_doorway")
			{
				swapToggle(IncludePartWith.inst.doorPart);
			}
			else
			{
				swapToggle("wall_doorway");
			}
			break;
		case 6:
			switch (text)
			{
			case "stairs_U":
				swapToggle("stairs_L");
				break;
			case "stairs_L":
				swapToggle("stairs_spiral");
				break;
			case "stairs_spiral":
				swapToggle("stairs_spiral_tri");
				break;
			case "stairs_spiral_tri":
				swapToggle("foundation_steps");
				break;
			case "foundation_steps":
				swapToggle("ramp");
				break;
			case "ramp":
				swapToggle("stairs_U");
				break;
			}
			break;
		case 7:
			if (text == "roof")
			{
				swapToggle("roof_tri");
			}
			else if (text == "roof_tri")
			{
				swapToggle("roof");
			}
			break;
		case 8:
			if (text == "wall_frame")
			{
				swapToggle(IncludePartWith.inst.wallFramePart);
			}
			else
			{
				swapToggle("wall_frame");
			}
			break;
		case 9:
			if (text == "floor_frame")
			{
				swapToggle(IncludePartWith.inst.floorFramePart);
			}
			else
			{
				swapToggle("floor_frame");
			}
			break;
		}
	}
}
