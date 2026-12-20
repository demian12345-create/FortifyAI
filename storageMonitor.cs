using System.Collections;
using UnityEngine;

public class storageMonitor : Device
{
	[Header("__________________________")]
	private Coroutine timerCR;

	public float time;

	private int savedOutput1;

	public override void powerThru(int _PID)
	{
		if (PID == _PID)
		{
			return;
		}
		PID = _PID;
		int inputPower = getInputPower(0);
		if (inputPower == 0)
		{
			outputTo[0].power = 0;
			outputTo[1].power = 0;
		}
		else
		{
			if (!on)
			{
				outputTo[0].power = 0;
			}
			outputTo[1].power = inputPower - 1;
		}
		if ((bool)outputTo[0].connectedTo)
		{
			outputPower(0, PID);
		}
		if ((bool)outputTo[1].connectedTo)
		{
			if (savedOutput1 != outputTo[1].power)
			{
				savedOutput1 = outputTo[1].power;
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

	public override void setValue(int val, bool send)
	{
		if (val == -1)
		{
			runTimer(send: false);
		}
	}

	public void runTimer(bool send)
	{
		if (!on)
		{
			if (send && BuilderSystem.multiplayer)
			{
				Sender.sendDeviceValue(owner, -1f);
			}
			StartCoroutine(playSound(GetComponent<AudioSource>()));
			timerCR = StartCoroutine(timer(inputFrom[0].power > 0));
		}
	}

	private IEnumerator timer(bool power)
	{
		float seconds = time;
		if (power)
		{
			outputTo[0].power = 1;
			on = true;
			PID = ++wiring.inst.newPID;
			if (outputTo[0].connectedTo != null)
			{
				outputPower(0, PID);
			}
			yield return new WaitForSeconds(seconds);
			on = false;
			newPowerThru();
		}
	}

	private void OnEnable()
	{
		on = false;
	}
}
