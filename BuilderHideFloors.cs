using UnityEngine;
using UnityEngine.UI;

public class BuilderHideFloors : MonoBehaviour
{
	private BuilderSystem sys;

	public static BuilderHideFloors inst;

	public GameObject panel;

	public Toggle options;

	public Text floorLvl;

	public Toggle halfLevel;

	public Toggle roofPlus;

	private bool stageMode;

	private float floorNum = 1f;

	private float stageNum = 9f;

	public Text textFloors;

	public Text textStages;

	public Image image1;

	public Image image2;

	public Toggle useHeightTog;

	public Toggle hideBlocksOnly;

	private bool hideDeploys;

	public bool HideDeploys
	{
		get
		{
			return hideDeploys;
		}
		set
		{
			hideDeploys = !hideDeploys;
			if (hideDeploys)
			{
				foreach (BuilderPart bp in sys.bpList)
				{
					if ((bool)bp.deploy && !bp.hidden)
					{
						HidePart(bp);
					}
				}
				return;
			}
			if (sys.hideMode)
			{
				HideFloors(0, send: false);
				return;
			}
			foreach (BuilderPart bp2 in sys.bpList)
			{
				if ((bool)bp2.deploy && bp2.hidden)
				{
					ShowPart(bp2);
				}
			}
		}
	}

	private void Awake()
	{
		sys = BuilderSystem.inst;
		inst = this;
	}

	public void stageModeToggle()
	{
		stageMode = !stageMode;
		Sprite sprite = image1.sprite;
		image1.sprite = image2.sprite;
		image2.sprite = sprite;
		textFloors.gameObject.SetActive(!stageMode);
		textStages.gameObject.SetActive(stageMode);
		if (sys.hideMode)
		{
			HideFloors(0, send: true);
		}
	}

	public void HideFloorsState()
	{
		sys.hideMode = !sys.hideMode;
		if (!sys.hideMode)
		{
			foreach (BuilderPart bp in sys.bpList)
			{
				if ((!bp.deploy || !hideDeploys) && bp.hidden)
				{
					ShowPart(bp);
				}
			}
			if (!Stability.inst.raidMode)
			{
				foreach (wire wire in BuilderSystem.wireList)
				{
					if ((bool)wire && !wire.lr.enabled)
					{
						wire.showWire(state: true);
					}
				}
			}
			if (options.isOn)
			{
				options.isOn = false;
			}
		}
		else
		{
			HideFloors(0, send: false);
		}
	}

	public void quickMenuToggle()
	{
		BuilderUI.inst.hideToggle.isOn = !BuilderUI.inst.hideToggle.isOn;
	}

	public void HideFloors(int change, bool send)
	{
		if (!sys.hideMode)
		{
			return;
		}
		ioTrigger.inst.ioTriggerCol.position = Vector3.zero;
		bool flag = !stageMode && roofPlus.isOn;
		bool isOn = halfLevel.isOn;
		bool isOn2 = hideBlocksOnly.isOn;
		bool isOn3 = useHeightTog.isOn;
		float num;
		switch (change)
		{
		case -2:
			num = 1f;
			break;
		case -3:
		{
			if (stageMode)
			{
				num = 9f;
				break;
			}
			float num2 = 1f;
			for (int i = 0; i < sys.bpList.Count; i++)
			{
				if (sys.bpList[i].level > num2)
				{
					num2 = sys.bpList[i].level;
				}
			}
			num = ((!isOn) ? ((float)Mathf.CeilToInt(num2)) : num2);
			break;
		}
		default:
			if (!stageMode)
			{
				num = floorNum;
				if (isOn)
				{
					switch (change)
					{
					case -1:
						num -= 0.5f;
						break;
					case 1:
						num += 0.5f;
						break;
					}
				}
				else
				{
					num += (float)change;
				}
				if (num < 0f)
				{
					return;
				}
			}
			else
			{
				num = stageNum + (float)change;
				if (num < 1f || num > 9f)
				{
					return;
				}
			}
			break;
		}
		if (stageMode)
		{
			stageNum = num;
		}
		else
		{
			floorNum = num;
		}
		floorLvl.text = ">" + num;
		foreach (BuilderPart bp in sys.bpList)
		{
			if ((bool)bp.deploy && hideDeploys)
			{
				continue;
			}
			if (floorNum < 1f)
			{
				if (!bp.found)
				{
					if (!((bool)bp.deploy & isOn2) && !bp.hidden)
					{
						HidePart(bp);
					}
				}
				else if (bp.hidden && (float)bp.stage < stageNum)
				{
					ShowPart(bp);
				}
				continue;
			}
			float num3 = ((!isOn3) ? bp.level : (bp._transform.position.y + 0.25f));
			if (flag && (bool)bp.block && bp.block.roof)
			{
				num3++;
			}
			if (num3 > floorNum || (float)bp.stage > stageNum)
			{
				if (!((bool)bp.deploy & isOn2) && !bp.hidden)
				{
					HidePart(bp);
				}
			}
			else if (bp.hidden)
			{
				ShowPart(bp);
			}
		}
		if (Stability.inst.raidMode || isOn2)
		{
			return;
		}
		foreach (wire wire in BuilderSystem.wireList)
		{
			if ((bool)wire)
			{
				if (wire.output.dev.owner.hidden && wire.input.dev.owner.hidden)
				{
					wire.showWire(state: false);
				}
				else
				{
					wire.showWire(state: true);
				}
			}
		}
	}

	private void HidePart(BuilderPart bp)
	{
		if (bp == null)
		{
			return;
		}
		if ((bool)bp.block)
		{
			bp.block.setColliderLayer(2, 2, 2);
			if ((bool)bp.block.wallpaper)
			{
				bp.block.wallpaper.hide(state: true);
			}
			if ((bool)bp.block.conditional && bp.block.conditional is ramp)
			{
				(bp.block.conditional as ramp).centerCollider.layer = 2;
			}
			Collider[] components = bp.GetComponents<Collider>();
			foreach (Collider collider in components)
			{
				if (collider is MeshCollider && !bp.block.convexCol)
				{
					(collider as MeshCollider).convex = true;
				}
				collider.isTrigger = true;
			}
		}
		else
		{
			bp.gameObject.layer = 2;
			if ((bool)bp.bpChild)
			{
				bp.bpChild.gameObject.layer = 2;
			}
			if ((bool)bp.device)
			{
				bp.device.deviceHideState(hide: false);
			}
			bp.deploy.visualRangeHideFloor(state: false);
		}
		for (int j = 0; j < bp.rend.Length; j++)
		{
			bp.rend[j].enabled = false;
		}
		bp.hidden = true;
	}

	private void ShowPart(BuilderPart bp)
	{
		if (bp == null)
		{
			return;
		}
		if ((bool)bp.device)
		{
			bp.device.deviceHideState(hide: true);
		}
		for (int i = 0; i < bp.rend.Length; i++)
		{
			bp.rend[i].enabled = true;
		}
		if ((bool)bp.block)
		{
			if ((bool)bp.block.wallpaper)
			{
				bp.block.wallpaper.hide(state: false);
			}
			if ((bool)bp.block.conditional && bp.block.conditional is ramp)
			{
				(bp.block.conditional as ramp).centerCollider.layer = 24;
			}
			if (!wiring.inst.on && !BuilderSystem.editMode && !BuilderSystem.placeMode)
			{
				bp.block.getColliderLayer((int)sys.placeColMode);
			}
			Collider[] components = bp.GetComponents<Collider>();
			foreach (Collider collider in components)
			{
				collider.isTrigger = false;
				if (collider is MeshCollider && !bp.block.convexCol)
				{
					(collider as MeshCollider).convex = false;
				}
			}
			bp.setLayer();
		}
		else
		{
			bp.setLayer();
			bp.deploy.visualRangeHideFloor(state: true);
		}
		bp.hidden = false;
	}

	public void hideBlocksOnlyState()
	{
		if (hideBlocksOnly.isOn)
		{
			foreach (BuilderPart bp in sys.bpList)
			{
				if ((bool)bp.deploy && bp.hidden)
				{
					ShowPart(bp);
				}
			}
			if (Stability.inst.raidMode)
			{
				return;
			}
			{
				foreach (wire wire in BuilderSystem.wireList)
				{
					if ((bool)wire && !wire.lr.enabled)
					{
						wire.showWire(state: true);
					}
				}
				return;
			}
		}
		HideFloors(0, send: false);
	}

	public void HideFloorsControl(int change)
	{
		HideFloors(change, send: true);
	}

	public void roofPlusPressed()
	{
		if (roofPlus.isOn)
		{
			popUp.inst.message("hide roofs at level");
		}
		else
		{
			popUp.inst.message("hide roofs at level disabled");
		}
	}
}
