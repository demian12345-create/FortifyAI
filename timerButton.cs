using System.Collections;
using UnityEngine;

public class timerButton : Device
{
	public enum TimerType
	{
		button,
		phone
	}

	[Header("__________________________")]
	private Coroutine timerCR;

	public TimerType timerType;

	public bool button;

	public bool passthrough;

	public float time;

	public override void powerThru(int _PID)
	{
		if (PID != _PID)
		{
			PID = _PID;
			if (getInputPower(0) == 0)
			{
				outputTo[0].power = 0;
			}
			else if (!on)
			{
				outputTo[0].power = 0;
			}
			standardOutput(0);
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
		if (timerType == TimerType.button)
		{
			if (power)
			{
				outputTo[0].power = inputFrom[0].power;
			}
			else
			{
				seconds = 1f;
				outputTo[0].power = 2;
			}
		}
		else if (timerType == TimerType.phone)
		{
			if (!power || getInputPower(0) <= 1)
			{
				yield break;
			}
			outputTo[0].power = inputFrom[0].power - 1;
		}
		on = true;
		PID = ++wiring.inst.newPID;
		if ((bool)outputTo[0].connectedTo)
		{
			outputPower(0, PID);
		}
		yield return new WaitForSeconds(seconds);
		on = false;
		newPowerThru();
	}

	private void OnEnable()
	{
		on = false;
	}
}
