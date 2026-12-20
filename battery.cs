using System;
using System.Collections;
using UnityEngine;

public class battery : Device
{
	public enum Size
	{
		small,
		medium,
		large
	}

	[Header("__________________________")]
	private bool drained;

	public Size size;

	public int chargePower;

	private int chargeMax;

	private int outputMax;

	private int chargeRateMax;

	public int activeUsage;

	private string time;

	private Coroutine dischargeCR;

	private bool charging;

	private bool fullyCharged;

	private void Awake()
	{
		on = true;
		if (size == Size.small)
		{
			chargePower = 1200;
			chargeMax = 24000;
			outputMax = 15;
		}
		else if (size == Size.medium)
		{
			chargePower = 6000;
			chargeMax = 540000;
			outputMax = 50;
		}
		else
		{
			chargePower = 12000;
			chargeMax = 1440000;
			outputMax = 100;
		}
		usage = outputMax;
		chargeRateMax = outputMax * 4;
	}

	public override void powerThru(int _PID)
	{
		if (PID != _PID)
		{
			PID = _PID;
			int inputPower = getInputPower(0);
			if ((bool)inputFrom[0].connectedTo && inputPower > 0 && !charging)
			{
				StartCoroutine(charge());
			}
			if (inputPower == 0 && charging)
			{
				charging = false;
			}
			if (drained)
			{
				outputTo[0].power = 0;
			}
			else
			{
				outputTo[0].power = outputMax;
			}
			if ((bool)outputTo[0].connectedTo)
			{
				outputPower(0, PID);
			}
			else
			{
				sendUsage(activeUsage, 0, 0);
				stopDischarge();
				activeUsage = 0;
			}
			if ((bool)outputTo[1].connectedTo && fullyCharged)
			{
				outputPower(1, PID);
			}
		}
	}

	public void setActiveUsage(int amount)
	{
		if (activeUsage != amount)
		{
			if (amount == 0)
			{
				stopDischarge();
			}
			else if (activeUsage == 0)
			{
				startDischarge();
			}
		}
		activeUsage = Mathf.Min(amount, outputMax);
	}

	private IEnumerator charge()
	{
		charging = true;
		while (charging)
		{
			if (drained && chargePower > activeUsage)
			{
				drained = false;
				on = true;
				newPowerThru();
			}
			yield return new WaitForSeconds(1f);
			if (chargePower >= chargeMax)
			{
				chargePower = chargeMax;
			}
			else
			{
				chargePower += Mathf.Min(chargeRateMax, Mathf.RoundToInt((float)inputFrom[0].power * 0.8f));
			}
			if (!fullyCharged && chargePower == chargeMax)
			{
				fullyChargedState(state: true);
			}
		}
	}

	private IEnumerator discharge()
	{
		while (chargePower > 0)
		{
			yield return new WaitForSeconds(1f);
			chargePower -= activeUsage;
			if (fullyCharged && chargePower < chargeMax)
			{
				fullyChargedState(state: false);
			}
		}
		drained = true;
		on = false;
		newPowerThru();
		dischargeCR = null;
	}

	public IEnumerator showTime()
	{
		string maxString = "/" + chargeMax / 60 + " rWm";
		time = "";
		while (panelOpen)
		{
			string text = "";
			if (chargePower < activeUsage)
			{
				time = "0s";
			}
			else if (activeUsage > 0 || time.Length == 0)
			{
				int num = chargePower / Mathf.Max(activeUsage, 1);
				if (num >= 3600)
				{
					text += Mathf.Floor(num / 3600).ToString("0h ");
				}
				if (num >= 60)
				{
					text += Mathf.Floor(num / 60 % 60).ToString("0m ");
				}
				text += Mathf.Floor(num % 60).ToString("0s");
				time = text;
			}
			devicePanel.inst.batteryText[0].text = time;
			devicePanel.inst.batteryText[1].text = "Active Usage: " + activeUsage;
			devicePanel.inst.batteryText[2].text = chargePower / 60 + maxString;
			float num2 = (float)chargePower / (float)chargeMax;
			if (!devicePanel.inst.sliderDrag)
			{
				devicePanel.inst.batterySlider.value = (float)Math.Round(num2, 2);
			}
			yield return new WaitForSeconds(1f);
		}
	}

	public void setCharge(float sliderValue)
	{
		chargePower = (int)(sliderValue * (float)chargeMax);
		if (chargePower > 0 && drained)
		{
			drained = false;
			on = true;
			newPowerThru();
		}
		if (fullyCharged && chargePower < chargeMax)
		{
			fullyChargedState(state: false);
		}
		else if (!fullyCharged && chargePower == chargeMax)
		{
			fullyChargedState(state: true);
		}
		time = "";
		if (BuilderSystem.multiplayer)
		{
			Sender.sendDeviceValue(owner, chargePower);
		}
	}

	public void startDischarge()
	{
		if (!drained && dischargeCR == null)
		{
			dischargeCR = StartCoroutine(discharge());
		}
	}

	public void stopDischarge()
	{
		if (dischargeCR != null)
		{
			StopCoroutine(dischargeCR);
			dischargeCR = null;
		}
	}

	private void fullyChargedState(bool state)
	{
		if (fullyCharged != state)
		{
			if (state)
			{
				outputTo[1].power = 1;
			}
			else
			{
				outputTo[1].power = 0;
			}
			fullyCharged = state;
			if ((bool)outputTo[1].connectedTo)
			{
				PID = ++wiring.inst.newPID;
				outputPower(1, PID);
			}
		}
	}

	private void OnEnable()
	{
		if (dischargeCR != null)
		{
			StartCoroutine(discharge());
		}
		if (charging)
		{
			StartCoroutine(charge());
		}
	}

	public override void setValue(int val, bool send)
	{
		chargePower = val;
		if (chargePower > 0 && drained)
		{
			drained = false;
			on = true;
			newPowerThru();
		}
		if (fullyCharged && chargePower < chargeMax)
		{
			fullyChargedState(state: false);
		}
		else if (!fullyCharged && chargePower == chargeMax)
		{
			fullyChargedState(state: true);
		}
		time = "";
	}

	private void OnDestroy()
	{
		panelOpen = false;
	}
}
