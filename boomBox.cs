using UnityEngine;

public class boomBox : Device
{
	[Header("__________________________")]
	public AudioSource AS;

	public static AudioSource master;

	public override void powerThru(int _PID)
	{
		if (PID == _PID)
		{
			return;
		}
		PID = _PID;
		int inputPower = getInputPower(0);
		int inputPower2 = getInputPower(1);
		if (inputPower >= usage)
		{
			if (inputPower2 > 0 && value == 0)
			{
				value = 1;
				if (!master)
				{
					master = AS;
				}
				else
				{
					AS.time = master.time;
				}
				AS.Play();
			}
			else if (inputPower2 == 0 && value == 1)
			{
				value = 0;
				if (master == AS)
				{
					master = null;
				}
				if (AS.isPlaying)
				{
					AS.Stop();
				}
			}
		}
		else
		{
			value = 0;
			if (master == AS)
			{
				master = null;
			}
			if (AS.isPlaying)
			{
				AS.Stop();
			}
		}
		if (!on && value == 1)
		{
			_ = 1;
		}
		else if (on)
		{
			_ = value == 0;
		}
		else
			_ = 0;
		on = value == 1;
		if (on)
		{
			outputTo[0].power = inputPower - usage;
		}
		else
		{
			outputTo[0].power = 0;
		}
		standardOutput(0);
	}

	public override void setValue(int val, bool send)
	{
		value = val;
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendDeviceValue(owner, val);
		}
		if (PID > 0 && inputFrom[0].power > 0)
		{
			newPowerThru();
			StartCoroutine(playSound(GetComponent<AudioSource>()));
		}
	}
}
