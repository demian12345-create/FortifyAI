using UnityEngine;
using UnityEngine.UI;

public class popUpFromUI : MonoBehaviour
{
	public void popUpSend(string s)
	{
		Toggle component = GetComponent<Toggle>();
		if (!component || component.isOn)
		{
			popUp.inst.message(s);
		}
	}
}
