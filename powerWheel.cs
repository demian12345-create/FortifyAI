public class powerWheel : Device
{
	private void OnEnable()
	{
		outputTo[0].power = power;
	}

	public override void powerThru(int _PID)
	{
		PID = _PID;
		power = value;
		if ((bool)outputTo[0].connectedTo)
		{
			outputTo[0].power = value;
			outputPower(0, PID);
		}
	}

	public override void setValue(int val, bool send)
	{
		value = val;
		power = value;
		newPowerThru();
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendDeviceValue(owner, val);
		}
	}
}
