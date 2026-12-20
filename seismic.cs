using System.Collections;
using UnityEngine;

public class seismic : Device
{
	[Header("__________________________")]
	public Renderer[] lights;

	private int trigPower = 3;

	private bool trig;

	public Transform rangeTransform;

	public override void powerThru(int _PID)
	{
		if (PID == _PID)
		{
			return;
		}
		PID = _PID;
		if (getInputPower(0) >= usage)
		{
			if (!on)
			{
				on = true;
				lights[0].sharedMaterial = wiring.inst.lightGreen;
				lights[1].sharedMaterial = wiring.inst.lightRed;
			}
		}
		else if (on)
		{
			on = false;
			lightsOff(lights);
		}
		standardOutput(0);
	}

	public void setTriggered(int power)
	{
		if (power != -1)
		{
			trigPower = power;
		}
		StartCoroutine(triggered());
	}

	private IEnumerator triggered()
	{
		if (on && !trig && (bool)outputTo[0].connectedTo)
		{
			trig = true;
			lights[1].sharedMaterial = wiring.inst.lightGreen;
			outputTo[0].power = Mathf.Min(getInputPower(0), trigPower);
			PID = ++wiring.inst.newPID;
			standardOutput(0);
			yield return new WaitForSeconds(3f);
			lights[1].sharedMaterial = wiring.inst.lightRed;
			outputTo[0].power = 0;
			newPowerThru();
			trig = false;
		}
	}

	public override void setValue(int val, bool send)
	{
		value = val;
		float num = (float)val / 3f;
		rangeTransform.localScale = new Vector3(num, num, num);
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendDeviceValue(owner, val);
		}
	}

	public override void panelOpened(partPanel panel)
	{
		panel.inputs[0].text = value.ToString();
	}

	public override void panelChange(partPanel panel, int id)
	{
		switch (id)
		{
		case -1:
			owner.deploy.visualRangeToggle(!owner.deploy.visRange.visable);
			break;
		case 0:
		{
			int num = int.Parse(panel.inputs[0].text);
			if (num < 1)
			{
				num = 1;
			}
			else if (num > 30)
			{
				num = 30;
			}
			panel.inputs[0].text = num.ToString();
			setValue(num, send: true);
			break;
		}
		default:
			setTriggered(id);
			break;
		}
	}
}
