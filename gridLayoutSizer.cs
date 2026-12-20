using UnityEngine;
using UnityEngine.UI;

public class gridLayoutSizer : MonoBehaviour
{
	public Scrollbar scrollbar;

	public RectTransform rt;

	[ContextMenu("resize")]
	private void Resize()
	{
		RectTransform component = rt.GetChild(rt.childCount - 1).GetComponent<RectTransform>();
		float f = component.anchoredPosition.y - component.sizeDelta.y;
		rt.sizeDelta = new Vector2(rt.sizeDelta.x, Mathf.Abs(f));
		scrollbar.value = 1f;
	}
}
