using UnityEngine;
using UnityEngine.UI;

public class modeToggle : MonoBehaviour
{
	public bool On;

	public Toggle toggle;

	public RectTransform panelRect;

	public Color onColor;

	public Color offColor;

	public GameObject[] objects;

	public GameObject[] hideObjects;

	public bool hideBuildPlace;

	public bool addListener;

	private ColorBlock cb;

	private void Start()
	{
		if (!toggle)
		{
			toggle = GetComponent<Toggle>();
		}
		if (addListener)
		{
			toggle.onValueChanged.AddListener(OnToggleValueChanged);
		}
		cb = toggle.colors;
		offColor = cb.normalColor;
		onColor = cb.pressedColor;
		if (On)
		{
			cb.normalColor = onColor;
			toggle.colors = cb;
		}
	}

	public void OnState()
	{
		if (On)
		{
			return;
		}
		modeToggle[] modeToggles = BuilderUI.inst.modeToggles;
		foreach (modeToggle modeToggle2 in modeToggles)
		{
			if (modeToggle2 != this)
			{
				modeToggle2.hideToggleColor(hide: true);
			}
		}
		On = true;
		ColorBlock colors = toggle.colors;
		colors.normalColor = onColor;
		toggle.colors = colors;
		GameObject[] array = objects;
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: true);
			}
		}
		array = hideObjects;
		foreach (GameObject gameObject2 in array)
		{
			if ((bool)gameObject2)
			{
				gameObject2.SetActive(value: false);
			}
		}
		if (hideBuildPlace)
		{
			placePanelSwap.inst.BuildPlaceEnabed(state: false);
		}
		positionUnderPanel();
	}

	public void OffState()
	{
		if (!On)
		{
			return;
		}
		modeToggle[] modeToggles = BuilderUI.inst.modeToggles;
		foreach (modeToggle modeToggle2 in modeToggles)
		{
			if (modeToggle2 != this)
			{
				modeToggle2.hideToggleColor(hide: false);
			}
		}
		On = false;
		ColorBlock colors = toggle.colors;
		colors.normalColor = offColor;
		toggle.colors = colors;
		GameObject[] array = objects;
		foreach (GameObject gameObject in array)
		{
			if ((bool)gameObject)
			{
				gameObject.SetActive(value: false);
			}
		}
		array = hideObjects;
		foreach (GameObject gameObject2 in array)
		{
			if ((bool)gameObject2)
			{
				gameObject2.SetActive(value: true);
			}
		}
		if (hideBuildPlace)
		{
			placePanelSwap.inst.BuildPlaceEnabed(state: true);
		}
		modeToggles = BuilderUI.inst.modeToggles;
		foreach (modeToggle modeToggle3 in modeToggles)
		{
			if (modeToggle3.On)
			{
				modeToggle3.positionUnderPanel();
			}
		}
	}

	public void hideToggleColor(bool hide)
	{
		if (On)
		{
			if (hide)
			{
				cb.normalColor = offColor;
			}
			else
			{
				cb.normalColor = onColor;
			}
			toggle.colors = cb;
		}
	}

	public void OnToggleValueChanged(bool isOn)
	{
		if (isOn)
		{
			OnState();
		}
		else
		{
			OffState();
		}
	}

	public void positionUnderPanel()
	{
		if ((bool)panelRect)
		{
			BuilderUI.inst.symmetryBarRect.position = new Vector2(BuilderUI.inst.symmetryBarRect.position.x, panelRect.position.y);
		}
	}
}
