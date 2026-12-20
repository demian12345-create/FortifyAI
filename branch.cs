using System.Collections;
using UnityEngine;

public class branch : Device
{
	[Header("__________________________")]
	public Renderer[] lights;

	private int savedOutput0;

	private int savedOutput1;

	private bool powered;

	private bool waitOff;

	public int branchNeeds;

	public override void powerThru(int _PID)
	{
		if (PID == _PID)
		{
			return;
		}
		PID = _PID;
		int inputPower = getInputPower(0);
		if (inputPower > 0)
		{
			if (!powered)
			{
				lightsOff(lights);
				powered = true;
			}
			lights[0].sharedMaterial = wiring.inst.lightGreen;
			if (inputPower <= value)
			{
				outputTo[1].power = inputPower;
				outputTo[0].power = 0;
			}
			else
			{
				outputTo[1].power = value;
				outputTo[0].power = inputPower - value;
			}
		}
		else
		{
			if (powered)
			{
				lightsOff(lights);
				powered = false;
			}
			outputTo[0].power = 0;
			outputTo[1].power = 0;
		}
		if ((bool)outputTo[0].connectedTo)
		{
			if (savedOutput0 != outputTo[0].power)
			{
				savedOutput0 = outputTo[0].power;
				outputPower(0, PID);
			}
		}
		else
		{
			savedOutput0 = -1;
		}
		if ((bool)outputTo[1].connectedTo)
		{
			if (savedOutput1 != outputTo[1].power)
			{
				savedOutput1 = outputTo[1].power;
				wiring.inst.newPID++;
				PID = wiring.inst.newPID;
				outputPower(1, PID);
			}
		}
		else
		{
			savedOutput1 = -1;
		}
		if (circuitEndCheck())
		{
			sendUsage(-1, 0, 0);
		}
	}

	private IEnumerator waitForOff()
	{
		waitOff = true;
		yield return new WaitForSeconds(0.05f);
		wiring.inst.newPID++;
		PID = wiring.inst.newPID;
		outputPower(1, PID);
		waitOff = false;
	}

	public override void setValue(int val, bool send)
	{
		value = val;
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendDeviceValue(owner, val);
		}
		if (PID > 0)
		{
			newPowerThru();
		}
	}
}
