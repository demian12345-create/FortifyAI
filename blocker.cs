using System.Collections;
using UnityEngine;

public class blocker : Device
{
	[Header("__________________________")]
	public Renderer[] lights;

	private Coroutine waitCR;

	private bool waitRun;

	public override void powerThru(int _PID)
	{
		if (waitRun || PID == _PID)
		{
			return;
		}
		PID = _PID;
		int inputPower = getInputPower(0);
		int num = inputFrom[1].power;
		int inputPower2 = getInputPower(1);
		bool flag = num != inputPower2;
		if (inputPower > 0)
		{
			if (inputPower2 > 0)
			{
				lights[0].sharedMaterial = wiring.inst.lightRed;
				outputTo[0].power = 0;
			}
			else
			{
				lights[0].sharedMaterial = wiring.inst.lightGreen;
				outputTo[0].power = inputPower;
			}
		}
		else
		{
			lightsOff(lights);
			outputTo[0].power = 0;
		}
		if ((bool)outputTo[0].connectedTo)
		{
			if (flag)
			{
				StartCoroutine(waitPowerThru());
			}
			else if (savedOutput != outputTo[0].power)
			{
				outputPower(0, PID);
			}
			savedOutput = outputTo[0].power;
		}
		else
		{
			savedOutput = -1;
			sendUsage(-1, 0, 0);
		}
	}

	private IEnumerator waitPowerThru()
	{
		waitRun = true;
		int power2 = outputTo[0].power;
		yield return new WaitForSeconds(0.1f);
		outputTo[0].power = power2;
		wiring.inst.newPID++;
		PID = wiring.inst.newPID;
		if ((bool)outputTo[0].connectedTo)
		{
			outputPower(0, PID);
		}
		waitRun = false;
	}

	public override void sendUsage(int circuitUsage, int ioIndex, int _UID)
	{
		bool flag = false;
		if (_UID == 0)
		{
			wiring.inst.newUID++;
			UID = wiring.inst.newUID;
		}
		else if (_UID == UID)
		{
			flag = true;
		}
		else
		{
			UID = _UID;
		}
		int num = 0;
		if (inputFrom[1].power == 0 && circuitUsage != -1 && (bool)outputTo[0].connectedTo)
		{
			num = circuitUsage;
		}
		if (flag && num == savedUsage)
		{
			return;
		}
		savedUsage = num;
		for (int i = 0; i < inputFrom.Length; i++)
		{
			io io2 = inputFrom[i];
			if (io2.type == 0 && io2.connectedTo != null)
			{
				if (i == 1)
				{
					num = 0;
				}
				io2.connectedTo.dev.sendUsage(num, io2.connectedTo.index, UID);
			}
		}
	}

	public override void setValue(int val, bool send)
	{
	}
}
