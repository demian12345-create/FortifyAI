using UnityEngine;
using UnityEngine.EventSystems;

public class DoubleClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public void OnPointerClick(PointerEventData pointerEventData)
	{
		if (pointerEventData.button == PointerEventData.InputButton.Right)
		{
			Debug.Log(name + " Game Object Right Clicked!");
		}
		if (pointerEventData.button == PointerEventData.InputButton.Left)
		{
			Debug.Log(name + " Game Object Left Clicked!");
		}
		if (pointerEventData.clickCount == 2)
		{
			Debug.Log("double click");
		}
	}
}
