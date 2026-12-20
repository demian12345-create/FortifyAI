using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class wallpaperPickButton : MonoBehaviour, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler, IPointerDownHandler
{
	public int index;

	private Texture texture;

	private void Awake()
	{
		texture = GetComponent<RawImage>().mainTexture;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		wallpaperPanel.inst.hoverBorder.transform.position = transform.position;
		wallpaperPanel.inst.hoverBorder.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		wallpaperPanel.inst.hoverBorder.SetActive(value: false);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Picked();
	}

	public void Picked()
	{
		wallpaperPanel.inst.selectedBorder.transform.position = transform.position;
		wallpaperPanel.inst.setMatId(index, transform.GetSiblingIndex());
	}
}
