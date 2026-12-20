using UnityEngine;
using UnityEngine.UI;

public class partPanel : MonoBehaviour
{
	public Device device;

	public GameObject panel;

	public InputField[] inputs;

	public Text[] texts;

	public void panelChange(int id)
	{
		if ((bool)device)
		{
			device.panelChange(this, id);
		}
	}
}
