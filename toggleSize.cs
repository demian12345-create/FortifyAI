using UnityEngine;
using UnityEngine.UI;

public class toggleSize : MonoBehaviour
{
	private Toggle toggle;

	private RectTransform rectTransform;

	private float startWidth;

	public float width;

	private float startHeight;

	public float height;

	private void Awake()
	{
		if (!toggle)
		{
			toggle = GetComponent<Toggle>();
			rectTransform = GetComponent<RectTransform>();
			startWidth = rectTransform.rect.width;
			startHeight = rectTransform.rect.height;
			if (width == 0f)
			{
				width = startWidth;
			}
			if (height == 0f)
			{
				height = startHeight;
			}
		}
		toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	public void OnToggleValueChanged(bool isOn)
	{
		if (isOn)
		{
			rectTransform.sizeDelta = new Vector2(width, height);
		}
		else
		{
			rectTransform.sizeDelta = new Vector2(startWidth, startHeight);
		}
	}
}
