using System;
using UnityEngine;
using UnityEngine.UI;

public class wallpaperPanel : MonoBehaviour
{
	private int mode;

	public static wallpaperPanel inst;

	private int matId1;

	private int matId2;

	public RawImage rawImage;

	public GameObject pickPanel;

	public GameObject selectedBorder;

	public GameObject hoverBorder;

	public Toggle hardToggle;

	public Toggle softToggle;

	public Transform[] groupPanels;

	public int[] groupPanelIndex;

	public WallpaperGuide guide;

	public static int[] rustWallpaperIds = new int[79]
	{
		0, 10242, 10246, 10243, 10258, 10260, 10259, 10244, 10245, 10268,
		10261, 10262, 10248, 10255, 10256, 10257, 10249, 10250, 10251, 10252,
		10253, 10254, 10247, 10266, 10267, 10263, 10246, 10313, 10311, 10312,
		10272, 10274, 10275, 10276, 10277, 10278, 10279, 10410, 10360, 10367,
		10370, 10383, 10372, 10386, 10368, 10369, 10384, 10408, 10361, 10362,
		10371, 10376, 10375, 10377, 10378, 10379, 10385, 10397, 10366, 10393,
		10390, 10407, 10398, 10395, 10396, 10409, 10400, 10402, 10404, 10403,
		10401, 10406, 10388, 10392, 10394, 10405, 10391, 10399, 10389
	};

	private void Awake()
	{
		inst = this;
	}

	public void togglePickPanel()
	{
		pickPanel.SetActive(!pickPanel.activeSelf);
		guide.gameObject.SetActive(pickPanel.activeSelf);
	}

	public void setMode(int num)
	{
		if (num != mode)
		{
			mode = num;
			groupPanels[mode].GetChild(groupPanelIndex[mode]).GetComponent<wallpaperPickButton>().Picked();
		}
	}

	public void setMatId(int id, int sibIndex)
	{
		matId1 = id;
		matId2 = id;
		groupPanelIndex[mode] = sibIndex;
	}

	public void addWallpaper()
	{
		if (BuilderSystem.inst.objList.Count == 0)
		{
			popUp.inst.message("needs selection");
		}
		for (int i = 0; i < BuilderSystem.inst.objList.Count; i++)
		{
			BuilderPart component = BuilderSystem.inst.objList[i].GetComponent<BuilderPart>();
			if (!component.block || component.block.frame)
			{
				continue;
			}
			if (mode == 0 && component.block.wall)
			{
				int id = matId1;
				int id2 = matId2;
				if (!softToggle.isOn)
				{
					id = -2;
				}
				if (!hardToggle.isOn)
				{
					id2 = -2;
				}
				component.block.addWallpaper(id, id2, sym: true, send: true);
			}
			if (mode == 1)
			{
				if (component.block.floor)
				{
					component.block.addWallpaper(-2, matId1, sym: true, send: true);
				}
				else if (component.block.found)
				{
					component.block.addWallpaper(matId1, -2, sym: true, send: true);
				}
			}
			if (mode == 2 && component.block.floor)
			{
				component.block.addWallpaper(matId1, -2, sym: true, send: true);
			}
		}
	}

	public void removeWallpaper()
	{
		if (BuilderSystem.inst.objList.Count == 0)
		{
			popUp.inst.message("needs selection");
		}
		bool flag = false;
		for (int i = 0; i < BuilderSystem.inst.objList.Count; i++)
		{
			BuilderPart component = BuilderSystem.inst.objList[i].GetComponent<BuilderPart>();
			if (!component.block || !component.block.wallpaper)
			{
				continue;
			}
			Wallpaper wallpaper = component.block.wallpaper;
			bool flag2 = false;
			bool flag3 = false;
			if (mode == 0 && component.block.wall)
			{
				if (softToggle.isOn)
				{
					flag2 = true;
				}
				if (hardToggle.isOn)
				{
					flag3 = true;
				}
			}
			if (mode == 1)
			{
				if (component.block.floor)
				{
					flag3 = true;
				}
				else if (component.block.found)
				{
					flag2 = true;
				}
			}
			if (mode == 2 && component.block.floor)
			{
				flag2 = true;
			}
			if (flag2 | flag3)
			{
				flag = true;
				if (flag2)
				{
					wallpaper.matId1 = -1;
				}
				if (flag3)
				{
					wallpaper.matId2 = -1;
				}
				component.block.removeWallpaper(wallpaper.matId1, wallpaper.matId2, sym: true, send: true);
			}
		}
		if (!flag)
		{
			if (mode == 0)
			{
				popUp.inst.message("no wall wallpaper match in selection");
			}
			if (mode == 1)
			{
				popUp.inst.message("no floor wallpaper in selection");
			}
			if (mode == 2)
			{
				popUp.inst.message("no ceiling wallpaper in selection");
			}
		}
	}

	public void removeAllWallpaper()
	{
		for (int i = 0; i < BuilderSystem.inst.objList.Count; i++)
		{
			BuilderPart component = BuilderSystem.inst.objList[i].GetComponent<BuilderPart>();
			if ((bool)component.block)
			{
				component.block.removeWallpaper(-1, -1, sym: true, send: true);
			}
		}
	}

	public void selectAllType()
	{
		int num = 0;
		foreach (BuilderPart bp in BuilderSystem.inst.bpList)
		{
			if ((bool)bp.block && (bool)bp.block.wallpaper && (bp.block.wallpaper.matId1 == matId1 || bp.block.wallpaper.matId2 == matId1))
			{
				if (!bp.selected)
				{
					BuilderSystem.inst.objList.Add(bp.gameObject);
					BuilderSystem.inst.changeSelection(bp, add: true);
					num++;
				}
			}
			else if (bp.selected)
			{
				BuilderSystem.inst.objList.Remove(bp.gameObject);
				BuilderSystem.inst.changeSelection(bp, add: false);
			}
		}
		if (num == 0)
		{
			popUp.inst.message("no matching wallpaper found");
		}
		else
		{
			popUp.inst.message(num + " blocks selected");
		}
	}

	public void placeGuideEnter(BuilderPart bp)
	{
		if (!pickPanel.activeSelf || !bp.block || bp.block.frame)
		{
			return;
		}
		float x = -0.5f;
		if (bp.block.tri)
		{
			x = -0.283f;
		}
		if (mode == 0 && bp.block.wall)
		{
			guide._transform.position = bp._transform.position + new Vector3(0f, 0.5f, 0f);
			guide._transform.rotation = bp._transform.rotation;
			guide.rend1.enabled = softToggle.isOn;
			guide.rend2.enabled = hardToggle.isOn;
		}
		if (mode == 1 && (bp.block.floor || bp.block.found))
		{
			guide._transform.SetPositionAndRotation(bp._transform.position, bp._transform.rotation);
			if (bp.block.found)
			{
				guide._transform.Translate(new Vector3(x, 0.5f, 0f));
			}
			else
			{
				guide._transform.Translate(new Vector3(x, 0f, 0f));
			}
			guide._transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			guide.rend1.enabled = false;
			guide.rend2.enabled = true;
		}
		if (mode == 2 && bp.block.floor)
		{
			guide._transform.SetPositionAndRotation(bp._transform.position, bp._transform.rotation);
			guide._transform.Translate(new Vector3(x, 0f, 0f));
			guide._transform.rotation = Quaternion.Euler(0f, 0f, 90f);
			guide.rend1.enabled = true;
			guide.rend2.enabled = false;
		}
	}

	public void placeGuideExit()
	{
		if (guide.gameObject.activeSelf)
		{
			guide.rend1.enabled = false;
			guide.rend2.enabled = false;
		}
	}

	public int getMatId(int rustId)
	{
		return Array.IndexOf(rustWallpaperIds, rustId);
	}

	public void closeCheck()
	{
		if (pickPanel.activeSelf)
		{
			GetComponent<Toggle>().isOn = false;
		}
	}

	[ContextMenu("set button ids")]
	private void setButtonIds()
	{
		Material[] wallpaperMats = GameObject.Find("MGMT").GetComponent<MGMT>().wallpaperMats;
		wallpaperPickButton[] componentsInChildren = pickPanel.GetComponentsInChildren<wallpaperPickButton>();
		MonoBehaviour.print(componentsInChildren.Length);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			string named = componentsInChildren[i].GetComponent<RawImage>().texture.name;
			int num = Array.FindIndex(wallpaperMats, (Material mat) => mat.name == named);
			if (num != -1)
			{
				componentsInChildren[i].index = num;
			}
			else
			{
				MonoBehaviour.print(named);
			}
		}
	}
}
