using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class mouseOverLabel : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public partInfo info;

	private static RectTransform rt;

	private static GameObject label;

	private void Start()
	{
		if (!label)
		{
			label = placeMenuFilter.inst.label;
			rt = label.GetComponent<RectTransform>();
			rt.pivot = new Vector2(0f, 1f);
		}
	}

	public static void labelState(bool state)
	{
		if ((bool)label)
		{
			label.SetActive(state);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		label.SetActive(value: true);
		placeMenuFilter.inst.labelText.text = info.named;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
		Transform transform = base.transform;
		if (Input.mousePosition.x > (float)(Screen.width - 150))
		{
			rt.pivot = new Vector2(1f, 0f);
		}
		else
		{
			rt.pivot = new Vector2(0f, 1f);
		}
		label.transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		placeMenuFilter.inst.label.SetActive(value: false);
	}
}
