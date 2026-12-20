using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class placeMenuFilter : MonoBehaviour
{
	public static placeMenuFilter inst;

	private static bool start = true;

	public TMP_InputField search;

	public Transform listParent;

	public GameObject label;

	public TextMeshProUGUI labelText;

	public TextMeshProUGUI descText;

	public static bool displayInfo = false;

	public Toggle infoTog;

	public toggleParts[] partList;

	public List<int> favorites;

	private bool favChange;

	public int lastIndex;

	public Scrollbar sbar;

	public toggleParts lastTogglePart;

	public GameObject favortiesHelp;

	private void Awake()
	{
		inst = this;
		if (start)
		{
			start = false;
			infoTog.isOn = PlayerPrefs.HasKey("hideDesc") && PlayerPrefs.GetInt("hideDesc") == 0;
			if (PlayerPrefs.HasKey("favorites"))
			{
				string[] array = PlayerPrefs.GetString("favorites").Split('_');
				for (int i = 0; i < array.Length - 1; i++)
				{
					favorites.Add(int.Parse(array[i]));
				}
			}
		}
		else
		{
			infoTog.isOn = displayInfo;
		}
	}

	public void displayInfoState()
	{
		displayInfo = infoTog.isOn;
	}

	private void Start()
	{
		partList = new toggleParts[listParent.childCount];
		bool flag = favorites.Count > 0;
		int num = 0;
		foreach (Transform item in listParent)
		{
			toggleParts component = item.GetComponent<toggleParts>();
			GameObject[] prefabList = MGMT.inst.prefabList;
			foreach (GameObject gameObject in prefabList)
			{
				if (gameObject != null && item.name == gameObject.name)
				{
					component.info = gameObject.GetComponent<BuilderPart>().info;
					if (flag)
					{
						component.info.favorite = favorites.Contains(component.info.id);
					}
					break;
				}
			}
			if (!component.info)
			{
				MonoBehaviour.print(item.name);
				break;
			}
			item.GetComponent<mouseOverLabel>().info = component.info;
			partList[num] = component;
			num++;
		}
	}

	public void searchFilter()
	{
		string text = search.text.ToLower();
		toggleParts[] array;
		if (text == "")
		{
			array = partList;
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = array[i].gameObject;
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
			}
			return;
		}
		array = partList;
		foreach (toggleParts toggleParts2 in array)
		{
			if (!toggleParts2.toggle.isOn)
			{
				toggleParts2.gameObject.SetActive(toggleParts2.info.named.ToLower().Contains(text));
			}
		}
	}

	public void typeFilter(int index)
	{
		favortiesHelp.SetActive(value: false);
		toggleParts[] array;
		if (index == lastIndex)
		{
			lastIndex = -1;
			array = partList;
			foreach (toggleParts toggleParts2 in array)
			{
				if (!toggleParts2.gameObject.activeSelf)
				{
					toggleParts2.gameObject.SetActive(value: true);
				}
			}
			return;
		}
		lastIndex = index;
		switch (index)
		{
		case 0:
			searchFilter();
			return;
		case 5:
		{
			int num = 0;
			array = partList;
			foreach (toggleParts toggleParts3 in array)
			{
				if (toggleParts3.info.favorite)
				{
					toggleParts3.gameObject.SetActive(value: true);
					num++;
				}
				else
				{
					toggleParts3.gameObject.SetActive(value: false);
				}
			}
			favortiesHelp.SetActive(num == 0);
			return;
		}
		}
		array = partList;
		foreach (toggleParts toggleParts4 in array)
		{
			if (toggleParts4.group.HasFlag((toggleParts.partGroups)index))
			{
				toggleParts4.gameObject.SetActive(value: true);
			}
			else
			{
				toggleParts4.gameObject.SetActive(value: false);
			}
		}
	}

	public void searchToggle()
	{
		if (!search.gameObject.activeSelf)
		{
			search.gameObject.SetActive(value: true);
			StartCoroutine(WaitForFocus());
		}
		else
		{
			search.gameObject.SetActive(value: false);
		}
	}

	public IEnumerator WaitForFocus()
	{
		yield return 0;
		search.ActivateInputField();
		search.Select();
		BuilderUI.inst.disableInput(state: true);
	}

	public void toggleFavorite()
	{
		favChange = true;
		partInfo info = BuilderSystem.inst.BPinfo.info;
		info.favorite = !info.favorite;
		if (lastIndex == 5)
		{
			toggleParts[] array = partList;
			foreach (toggleParts toggleParts2 in array)
			{
				if (toggleParts2.info == info)
				{
					toggleParts2.gameObject.SetActive(info.favorite);
					break;
				}
			}
		}
		favortiesHelp.SetActive(value: false);
	}

	private void OnApplicationQuit()
	{
		int value = Convert.ToInt32(!displayInfo);
		PlayerPrefs.SetInt("hideDesc", value);
		if (!favChange)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		toggleParts[] array = partList;
		foreach (toggleParts toggleParts2 in array)
		{
			if (toggleParts2.info.favorite)
			{
				stringBuilder.Append(toggleParts2.info.id + "_");
			}
		}
		PlayerPrefs.SetString("favorites", stringBuilder.ToString());
	}

	private void OnDestroy()
	{
	}
}
