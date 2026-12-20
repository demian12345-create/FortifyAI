using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class devicePanel : MonoBehaviour
{
	public static devicePanel inst;

	private Vector2 offset = new Vector2(40f, 40f);

	public TextMeshProUGUI text;

	public Transform _transform;

	public GameObject panel;

	public InputField[] inputs;

	public GameObject[] panels;

	public Device dev;

	public setScreenPos panelIcon;

	public Text[] batteryText;

	public Slider batterySlider;

	public Text timerTime;

	public Text fuelTime;

	public Slider fuelSlider;

	public RectTransform canvas;

	public RectTransform deviceParent;

	public TMP_Dropdown weaponsDrop;

	public bool sliderDrag;

	private void Awake()
	{
		inst = this;
	}

	public void moveToMouse()
	{
		_transform.position = Input.mousePosition;
	}

	public void openPanel(int index, Device _dev)
	{
		if (dev == _dev)
		{
			return;
		}
		if (panel != null)
		{
			closePanel();
		}
		dev = _dev;
		ioTrigger.inst.ioTriggerCol.position = Vector3.zero;
		wiring.inst.enabled = false;
		wiring.inst.devPanel.text.enabled = false;
		panel = panels[index];
		partPanel component = panel.GetComponent<partPanel>();
		if ((bool)component)
		{
			component.device = dev;
			dev.panelOpened(component);
		}
		panel.SetActive(value: true);
		placeOver(deviceParent);
		dev.panelOpen = true;
		switch (index)
		{
		case 1:
			inputs[index].text = (dev as timerDevice).time.ToString();
			break;
		case 3:
			inputs[index].text = dev.value.ToString();
			break;
		case 4:
			inputs[index].text = dev.value.ToString();
			break;
		case 5:
			doorCtrlPanel();
			break;
		case 6:
			StartCoroutine((dev as battery).showTime());
			break;
		case 7:
			StartCoroutine((dev as fuelGenerator).panelUpdate());
			break;
		case 8:
			if (dev is autoTurret)
			{
				weaponsDrop.gameObject.SetActive(value: true);
				if (weaponsDrop.options.Count == 1)
				{
					fillWeaponsDrop();
				}
				setWeaponsDropValue();
			}
			else
			{
				weaponsDrop.gameObject.SetActive(value: false);
			}
			sentryPanel();
			break;
		case 9:
			inputs[index].text = dev.value.ToString();
			break;
		case 10:
			conveyorPanel();
			break;
		case 11:
			onOffToggle(get: true);
			break;
		case 14:
			panels[index].GetComponentsInChildren<Toggle>()[0].SetIsOnWithoutNotify(dev.value == 30);
			break;
		}
	}

	public void placeOver(RectTransform rt)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, Input.mousePosition, null, out var localPoint);
		rt.localPosition = localPoint;
		Vector2 vector = canvas.rect.min - rt.rect.min;
		Vector2 vector2 = canvas.rect.max - rt.rect.max;
		localPoint.x = Mathf.Clamp(rt.localPosition.x, vector.x, vector2.x);
		localPoint.y = Mathf.Clamp(rt.localPosition.y, vector.y, vector2.y);
		rt.localPosition = localPoint;
	}

	public void setDeviceValue(int index)
	{
		if (dev == null)
		{
			closePanel();
			return;
		}
		if (dev is timerDevice)
		{
			timerSetTime();
		}
		else
		{
			int num = int.Parse(inputs[index].text);
			if (dev is power)
			{
				if (num < 0)
				{
					num = 0;
					inputs[index].text = num.ToString();
				}
			}
			else if (dev is branch)
			{
				if (num < 1)
				{
					num = 1;
					inputs[index].text = num.ToString();
				}
			}
			else if ((dev is RF_broadcaster || dev is RF_receiver) && num < 1)
			{
				num = 1;
				inputs[index].text = num.ToString();
			}
			dev.setValue(num, send: true);
		}
		closePanel();
	}

	public void closePanel()
	{
		if (dev != null)
		{
			dev.panelOpen = false;
		}
		panel.SetActive(value: false);
		panel = null;
		dev = null;
		ioTrigger.inst.ioTriggerCol.position = Vector3.zero;
		wiring.inst.enabled = true;
		sliderDrag = false;
	}

	public void branchAutoAmount()
	{
		inputs[3].text = (dev as branch).branchNeeds.ToString();
	}

	public void timerActivate()
	{
		if ((bool)dev)
		{
			timerSetTime();
			(dev as timerDevice).runTimer(send: true);
			closePanel();
		}
	}

	public void timerSetTime()
	{
		float num = float.Parse(inputs[1].text);
		if (num < 0.25f)
		{
			num = 0.25f;
			inputs[1].text = "0.25";
			popUp.inst.message("0.25 minimum");
		}
		dev.setValue(num, send: true);
	}

	public void timerStop()
	{
		(dev as timerDevice).stop();
	}

	public void doorCtrlPanel()
	{
		Text component = panel.transform.GetChild(1).GetComponent<Text>();
		Button component2 = panel.transform.GetChild(0).GetComponent<Button>();
		if ((dev as doorController)._door != null)
		{
			component2.interactable = false;
			component.text = "connected";
		}
		else
		{
			component2.interactable = true;
			component.text = "connect";
		}
	}

	public void doorCtrlConnect()
	{
		if (dev == null && dev is doorController)
		{
			closePanel();
			return;
		}
		StartCoroutine((dev as doorController).connectToDoor(manual: true));
		closePanel();
	}

	public void generatorTogglePower()
	{
		if (dev == null)
		{
			closePanel();
		}
		else
		{
			(dev as fuelGenerator).powerToggle();
		}
	}

	public void generatorFuelLvl()
	{
		if (dev == null)
		{
			closePanel();
		}
		else
		{
			(dev as fuelGenerator).setFuel((int)fuelSlider.value);
		}
	}

	public void setBatteryCharge()
	{
		if (dev == null)
		{
			closePanel();
		}
		else
		{
			(dev as battery).setCharge(batterySlider.value);
		}
	}

	public void sentryPanel()
	{
		Transform transform = panel.transform;
		if (dev is autoTurret)
		{
			autoTurret autoTurret2 = dev as autoTurret;
			for (int i = 0; i < 3; i++)
			{
				transform.GetChild(i).GetComponent<Toggle>().SetIsOnWithoutNotify(autoTurret2.modes[i]);
			}
		}
		else
		{
			samSite samSite2 = dev as samSite;
			for (int j = 0; j < 3; j++)
			{
				transform.GetChild(j).GetComponent<Toggle>().SetIsOnWithoutNotify(samSite2.modes[j]);
			}
		}
	}

	public void sentryToggle(int index)
	{
		if (dev is autoTurret)
		{
			autoTurret autoTurret2 = dev as autoTurret;
			autoTurret2.modes[index] = !autoTurret2.modes[index];
			autoTurret2.newPowerThru();
		}
		else
		{
			samSite samSite2 = dev as samSite;
			samSite2.modes[index] = !samSite2.modes[index];
			samSite2.newPowerThru();
		}
	}

	public void conveyorPanel()
	{
		conveyor conveyor2 = dev as conveyor;
		for (int i = 0; i < 2; i++)
		{
			panel.transform.GetChild(i).GetComponent<Toggle>().SetIsOnWithoutNotify(conveyor2.modes[i]);
		}
		panel.transform.GetChild(2).GetComponent<Toggle>().SetIsOnWithoutNotify(conveyor2.value != 0);
	}

	public void conveyorToggle(int index)
	{
		conveyor conveyor2 = dev as conveyor;
		if (index == 2)
		{
			conveyor2.setValue(conveyor2.getSwapValue(), send: true);
			return;
		}
		conveyor2.modes[index] = !conveyor2.modes[index];
		int num = 0;
		if (index == 0)
		{
			num = 1;
		}
		conveyor2.modes[num] = !conveyor2.modes[num];
		panel.transform.GetChild(num).GetComponent<Toggle>().SetIsOnWithoutNotify(!conveyor2.modes[index]);
		conveyor2.newPowerThru();
	}

	public void onOffToggle(bool get)
	{
		if (get)
		{
			panel.transform.GetChild(0).GetComponent<Toggle>().SetIsOnWithoutNotify(dev.value != 0);
		}
		else
		{
			dev.setValue(dev.getSwapValue(), send: true);
		}
	}

	public void setSentryWeapon()
	{
		if (!(dev == null))
		{
			string weapon = weaponsDrop.options[weaponsDrop.value].text;
			int id = RustCopyPaste.inst.weaponsList.Single((RustCopyPaste.weapon s) => s.name == weapon).id;
			dev.setValue(id, send: true);
		}
	}

	private void setWeaponsDropValue()
	{
		if (dev == null)
		{
			return;
		}
		string weaponNameFromID = RustCopyPaste.inst.GetWeaponNameFromID(dev.value);
		for (int i = 0; i < weaponsDrop.options.Count; i++)
		{
			if (weaponsDrop.options[i].text == weaponNameFromID)
			{
				weaponsDrop.SetValueWithoutNotify(i);
				break;
			}
		}
	}

	private void fillWeaponsDrop()
	{
		weaponsDrop.options.Clear();
		foreach (RustCopyPaste.weapon weapons in RustCopyPaste.inst.weaponsList)
		{
			weaponsDrop.options.Add(new TMP_Dropdown.OptionData
			{
				text = weapons.name
			});
		}
	}

	public void hbhfTest()
	{
		if (!(dev == null))
		{
			string s = panel.GetComponentInChildren<InputField>().text;
			StartCoroutine((dev as HBHF).test(int.Parse(s)));
		}
	}

	public void setWaterWheel(int power)
	{
		if (!(dev == null))
		{
			dev.setValue(power, send: true);
		}
	}

	public void sliderDragState(bool state)
	{
		sliderDrag = state;
	}
}
