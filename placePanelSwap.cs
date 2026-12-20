using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class placePanelSwap : MonoBehaviour
{
	public static placePanelSwap inst;

	public Toggle pickTog;

	public int mode;

	public Canvas buildCanvas;

	public Canvas placeCanvas;

	public GridLayoutGroup placeGrid;

	private static int placeGridRows = 3;

	public Transform placeList;

	public RectTransform placeGridRowButton;

	public GameObject[] panels;

	public GameObject goBack;

	public Texture2D pickCursor;

	public Scrollbar placeScroll;

	private void Awake()
	{
		inst = this;
		if (placeGridRows != placeGrid.constraintCount)
		{
			setPlaceGridRows(placeGridRows - placeGrid.constraintCount);
		}
	}

	public void BuildPlaceEnabed(bool state)
	{
		buildCanvas.enabled = state;
		placeCanvas.enabled = state;
	}

	public void modeSwap()
	{
		if (BuilderSystem.placeMode)
		{
			placeMenuFilter.inst.lastTogglePart.changePart();
			return;
		}
		placeMenuFilter.inst.label.SetActive(value: false);
		Toggle toggle = buildCanvas.GetComponent<ToggleGroup>().ActiveToggles().FirstOrDefault();
		BuilderSystem.inst.ChangePart(toggle.name);
	}

	public void partPickerToggle()
	{
		if (pickTog.isOn)
		{
			RayPlace.noPlace = true;
			BuilderSystem.inst.hidePlacePart();
			if (wiring.inst.on)
			{
				wiring.inst.wireTog.isOn = false;
			}
			Cursor.SetCursor(pickCursor, new Vector2(0f, 64f), CursorMode.Auto);
		}
		else
		{
			RayPlace.noPlace = false;
			BuilderSystem.inst.ChangePart(BuilderSystem.inst.BPinfo.name);
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
	}

	public void partPicker(BuilderPart bp)
	{
		pickTog.isOn = false;
		int num = ((!bp.deploy) ? 2 : ((bp.deploy.frameFloor || bp.deploy.frameWall || ((bool)bp.door && bp.door.type != door.Type.gate) || bp.deploy.windowPart) ? 2 : 0));
		if (num == 2)
		{
			BuilderUI.inst.swapToggle(bp.name);
			return;
		}
		if (!BuilderSystem.placeMode)
		{
			BuilderUI.inst.modeToggles[1].toggle.isOn = true;
		}
		if (num != mode)
		{
			GameObject[] array = panels;
			foreach (GameObject obj in array)
			{
				BuilderUI.inst.swapActiveSelf(obj);
			}
			if (mode == 0)
			{
				goBack.SetActive(value: false);
			}
			else
			{
				goBack.SetActive(value: true);
			}
		}
		mode = num;
		if (mode != 0)
		{
			return;
		}
		int num2 = bp.id;
		if (bp.name.StartsWith("barricade_sandbags"))
		{
			num2 = 321;
		}
		for (int j = 0; j < placeMenuFilter.inst.partList.Length; j++)
		{
			if (placeMenuFilter.inst.partList[j].info.id == num2)
			{
				placeMenuFilter.inst.partList[j].toggle.isOn = true;
				break;
			}
		}
	}

	public void setPlaceGridRows(int offset)
	{
		RectTransform obj = placeList.parent as RectTransform;
		float y = obj.sizeDelta.y + (float)offset * 47f;
		obj.sizeDelta = new Vector2(obj.sizeDelta.x, y);
		placeGrid.constraintCount = placeGridRows;
		modeToggle[] modeToggles = BuilderUI.inst.modeToggles;
		foreach (modeToggle modeToggle2 in modeToggles)
		{
			if (modeToggle2.On)
			{
				modeToggle2.positionUnderPanel();
			}
		}
		RectTransform obj2 = placeGridRowButton.parent as RectTransform;
		obj2.sizeDelta = new Vector2(obj2.sizeDelta.x, y);
	}

	public void changePlaceGridRows(bool larger)
	{
		RectTransform rectTransform = placeList.parent as RectTransform;
		float y = rectTransform.sizeDelta.y;
		if (larger)
		{
			if (placeGrid.constraintCount == 6)
			{
				return;
			}
			y += 47f;
			placeGrid.constraintCount++;
		}
		else
		{
			if (placeGrid.constraintCount == 2)
			{
				return;
			}
			y -= 47f;
			placeGrid.constraintCount--;
		}
		placeGridRows = placeGrid.constraintCount;
		rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, y);
		modeToggle[] modeToggles = BuilderUI.inst.modeToggles;
		foreach (modeToggle modeToggle2 in modeToggles)
		{
			if (modeToggle2.On)
			{
				modeToggle2.positionUnderPanel();
			}
		}
		rectTransform = placeGridRowButton.parent as RectTransform;
		rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, y);
	}

	public void goToPanelPlace(bool end)
	{
		if (end)
		{
			placeScroll.value = 1f;
		}
		else
		{
			placeScroll.value = 0f;
		}
	}
}
