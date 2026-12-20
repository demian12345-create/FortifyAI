public class storageAdaptor : Device
{
	public override void powerThru(int _PID)
	{
		if (PID != _PID)
		{
			PID = _PID;
			int inputPower = getInputPower(1);
			if (inputPower >= usage)
			{
				on = true;
				outputTo[1].power = inputPower - usage;
			}
			else
			{
				on = false;
				outputTo[1].power = 0;
			}
			standardOutput(1);
		}
	}

	public override void setValue(int val, bool send)
	{
	}
}
