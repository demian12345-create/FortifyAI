using UnityEngine;

public class splitter : Device
{
	private bool powered;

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
			powered = true;
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if ((bool)outputTo[i].connectedTo)
				{
					num++;
				}
			}
			if (num > 0)
			{
				int num2 = Mathf.FloorToInt(inputPower / num);
				int num3 = inputPower % num;
				io[] array = outputTo;
				foreach (io io2 in array)
				{
					if ((bool)io2.connectedTo)
					{
						io2.power = num2;
						if (num3 > 0)
						{
							io2.power++;
							num3--;
						}
					}
					else
					{
						io2.power = 0;
					}
				}
			}
			else
			{
				io[] array = outputTo;
				for (int j = 0; j < array.Length; j++)
				{
					array[j].power = 0;
				}
			}
		}
		else
		{
			if (!powered)
			{
				return;
			}
			powered = false;
			io[] array = outputTo;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].power = 0;
			}
		}
		for (int k = 0; k < outputTo.Length; k++)
		{
			if (outputTo[k].connectedTo != null)
			{
				wiring.inst.newPID++;
				PID = wiring.inst.newPID;
				outputPower(k, PID);
			}
		}
		if (circuitEndCheck())
		{
			sendUsage(-1, 0, 0);
		}
	}

	public override void setValue(int val, bool send)
	{
	}
}
