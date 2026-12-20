using UnityEngine;
using UnityEngine.UI;

public class sliderValueText : MonoBehaviour
{
	public Text text;

	private Slider slider;

	public void Start()
	{
		slider = GetComponent<Slider>();
		text.text = slider.value.ToString();
		slider.onValueChanged.AddListener(delegate
		{
			ValueChangeCheck();
		});
	}

	public void ValueChangeCheck()
	{
		text.text = slider.value.ToString();
	}
}
