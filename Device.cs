using System.Collections;
using UnityEngine;

public abstract class Device : MonoBehaviour
{
	public bool on;

	public int usage;

	public int[] outUsage;

	public int savedUsage;

	public int power;

	public int panel_id;

	public bool usesValue;

	public bool powerSource;

	public bool combine;

	public int value;

	public bool selfLoop;

	protected bool wait;

	[HideInInspector]
	public int id;

	protected int savedOutput = -1;

	public int usageInputIndex = -1;

	public int PID;

	public int UID;

	[Header("SET INDEX FOR EACH IO")]
	public GameObject[] hideObjs;

	public io[] inputFrom;

	public io[] outputTo;

	[HideInInspector]
	public BuilderPart owner;

	[HideInInspector]
	public bool mouseOver;

	[HideInInspector]
	public bool panelOpen;

	public bool showInfoAlways;

	public static bool disabled;

	public static bool noUsage;

	private Vector3 centerPos;

	private void OnMouseEnter()
	{
		MouseEnter();
	}

	public void MouseEnter()
	{
		if ((!wiring.inst.on && !showInfoAlways) || Vector3.Distance(owner._transform.position, CameraCtrl.inst.tf.position) > 50f)
		{
			return;
		}
		mouseOver = true;
		devicePanel devPanel = wiring.inst.devPanel;
		if (devPanel.panel == null)
		{
			centerPos = owner.col.bounds.center;
			devPanel._transform.position = CameraCtrl.inst.cam.WorldToScreenPoint(centerPos);
			devPanel.text.enabled = true;
			devPanel.text.text = setMouseOverText();
			StartCoroutine(updateMouseOverText());
			if (panel_id > 0 && wiring.inst.on)
			{
				devPanel.panelIcon.enabled = true;
			}
		}
	}

	private void OnMouseOver()
	{
		if (mouseOver && wiring.inst.on)
		{
			wiring.inst.devPanel._transform.position = CameraCtrl.inst.cam.WorldToScreenPoint(centerPos);
		}
	}

	private void OnMouseUp()
	{
		if (BuilderSystem.editMode || wiring.inst.isWirePlacing() || BuilderUI.inst.mouseOverUI)
		{
			return;
		}
		if (this is timerButton)
		{
			(this as timerButton).runTimer(send: true);
		}
		else if (this is storageMonitor)
		{
			(this as storageMonitor).runTimer(send: true);
		}
		else if (this is digitalClock)
		{
			(this as digitalClock).runTimer(send: true);
		}
		else if (this is switchDevice)
		{
			setValue(getSwapValue(), send: true);
		}
		else if (wiring.inst.on)
		{
			if (panel_id > 0)
			{
				wiring.inst.devPanel.openPanel(panel_id, this);
			}
		}
		else if (this is seismic)
		{
			(this as seismic).setTriggered(-1);
		}
		else if (this is timerDevice)
		{
			(this as timerDevice).runTimer(send: true);
		}
		else if (this is triggerDevice)
		{
			triggerDevice triggerDevice2 = this as triggerDevice;
			if ((bool)triggerDevice2.laser)
			{
				triggerDevice2.laserRaycast(set: true);
			}
		}
	}

	private void OnMouseExit()
	{
		if (mouseOver)
		{
			wiring.inst.devPanel.panelIcon.enabled = false;
		}
		wiring.inst.devPanel.text.enabled = false;
		mouseOver = false;
	}

	public abstract void powerThru(int _PID);

	public bool newPowerThru()
	{
		if (disabled)
		{
			return false;
		}
		savedOutput = -2;
		wiring.inst.newPID++;
		powerThru(wiring.inst.newPID);
		return true;
	}

	public virtual IEnumerator powerThruWait()
	{
		if (!wait)
		{
			wait = true;
			newPowerThru();
			yield return new WaitForSeconds(0.5f);
			wait = false;
		}
	}

	public void sendUsage()
	{
		sendUsage(0, 0, 0);
	}

	public virtual void sendUsage(int circuitUsage, int ioIndex, int _UID)
	{
		bool flag = false;
		if (noUsage)
		{
			return;
		}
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
		if (this is battery)
		{
			if (ioIndex == 1)
			{
				return;
			}
			if (circuitUsage == -1)
			{
				(this as battery).setActiveUsage(0);
			}
			else
			{
				(this as battery).setActiveUsage(circuitUsage);
			}
			num = usage;
			if (flag && num == savedUsage)
			{
				return;
			}
			savedUsage = num;
		}
		else if (outUsage.Length != 0)
		{
			if (circuitUsage != -1)
			{
				if (!outputTo[ioIndex].connectedTo)
				{
					outUsage[ioIndex] = 0;
				}
				else
				{
					outUsage[ioIndex] = circuitUsage;
				}
			}
			num = usage;
			if ((this is autoTurret || this is samSite) && !on)
			{
				num = 0;
			}
			for (int i = 0; i < outUsage.Length; i++)
			{
				num += outUsage[i];
			}
			if (this is power)
			{
				(this as power).activeUsage = num;
			}
			else if (this is branch)
			{
				(this as branch).branchNeeds = num;
			}
			if (flag && num == savedUsage)
			{
				return;
			}
			savedUsage = num;
		}
		else
		{
			if (this is RF_receiver)
			{
				num = (on ? (usage + circuitUsage) : 0);
			}
			else if (this is timerDevice)
			{
				num = ((!(this as timerDevice).timerOn) ? usage : (usage + circuitUsage));
			}
			else
			{
				int num2 = 0;
				if (outputTo.Length != 0 && circuitUsage != -1)
				{
					num2 = (outputTo[0].connectedTo ? circuitUsage : 0);
				}
				num = ((on || this is timerButton) ? usage : 0);
				num += num2;
			}
			if (flag && num == savedUsage)
			{
				return;
			}
			savedUsage = num;
		}
		for (int j = 0; j < inputFrom.Length; j++)
		{
			io io2 = inputFrom[j];
			if (io2.type != 0 || !io2.connectedTo || io2.noUsage)
			{
				continue;
			}
			if (usageInputIndex > -1)
			{
				if (j == usageInputIndex)
				{
					io2.connectedTo.dev.sendUsage(num, io2.connectedTo.index, UID);
				}
				else
				{
					io2.connectedTo.dev.sendUsage(0, io2.connectedTo.index, UID);
				}
			}
			else
			{
				io2.connectedTo.dev.sendUsage(num, io2.connectedTo.index, UID);
			}
		}
	}

	public void standardOutput(int i)
	{
		if ((bool)outputTo[i].connectedTo)
		{
			if (savedOutput != outputTo[i].power)
			{
				savedOutput = outputTo[i].power;
				outputPower(i, PID);
			}
		}
		else
		{
			savedOutput = -1;
			sendUsage(-1, 0, 0);
		}
	}

	public bool circuitEndCheck()
	{
		for (int i = 0; i < outputTo.Length; i++)
		{
			if (outputTo[i].type == 0 && (bool)outputTo[i].connectedTo)
			{
				return false;
			}
		}
		return true;
	}

	public void outputPower(int ind, int _PID)
	{
		outputTo[ind].connectedTo.dev.powerThru(_PID);
		if (wiring.inst.labelsOn)
		{
			outputTo[ind].wire.updateLabel(outputTo[ind].power);
		}
	}

	[ContextMenu("getUsage")]
	public void getUsage()
	{
		Device[] array = new Device[3] { this, null, null };
		Device[] array2 = new Device[3];
		int num = 0;
		bool flag = true;
		while (flag)
		{
			Device[] array3 = array;
			foreach (Device device in array3)
			{
				flag = false;
				if (device == null)
				{
					continue;
				}
				for (int j = 0; j < device.outputTo.Length; j++)
				{
					if (device.outputTo[j] != null && device.outputTo[j].connectedTo != null && device.outputTo[j].connectedTo.power > 0)
					{
						array2[j] = device.outputTo[j].connectedTo.dev;
						num += device.usage;
						flag = true;
					}
				}
			}
			array = array2;
		}
		MonoBehaviour.print(num);
	}

	public virtual void setValue(int val, bool send)
	{
	}

	public virtual void setValue(float val, bool send)
	{
	}

	public virtual void panelChange(partPanel panel, int id)
	{
	}

	public virtual void panelOpened(partPanel panel)
	{
	}

	public IEnumerator disconnectAll()
	{
		if (this is elevator)
		{
			MGMT.inst.StartCoroutine(MGMT.inst.elevatorStackChange(this as elevator));
		}
		yield return null;
		if (mouseOver)
		{
			wiring.inst.devPanel.text.enabled = false;
			wiring.inst.devPanel.panelIcon.enabled = false;
		}
		for (int i = 0; i < inputFrom.Length; i++)
		{
			inputFrom[i].sendDisconnect(destroyed: true);
		}
		for (int j = 0; j < outputTo.Length; j++)
		{
			if (outputTo[j].wire != null)
			{
				Object.Destroy(outputTo[j].wire.gameObject);
			}
			outputTo[j].sendDisconnect(destroyed: true);
		}
		if (this is doorController && (bool)(this as doorController)._door)
		{
			(this as doorController)._door.doorCtrl = null;
		}
	}

	public int getInputPower(int index)
	{
		io io2 = inputFrom[index];
		if (io2.connectedTo != null && io2.connectedTo.power > 0)
		{
			io2.power = io2.connectedTo.power;
		}
		else
		{
			io2.power = 0;
		}
		return io2.power;
	}

	public void showIOs(bool placing)
	{
		int layer = 18;
		if (placing)
		{
			layer = 2;
		}
		int ioMode = wiring.inst.ioMode;
		io[] array;
		if (wiring.inst.io1Type != wiring.connected.input)
		{
			array = inputFrom;
			foreach (io io2 in array)
			{
				if (placing || io2.type == ioMode)
				{
					io2.gameObject.SetActive(value: true);
					io2.gameObject.layer = layer;
				}
			}
		}
		if (wiring.inst.io1Type == wiring.connected.output)
		{
			return;
		}
		array = outputTo;
		foreach (io io3 in array)
		{
			if (placing || io3.type == ioMode)
			{
				io3.gameObject.SetActive(value: true);
				io3.gameObject.layer = layer;
			}
		}
	}

	public void hideIOs(bool listRemove)
	{
		if (listRemove)
		{
			ioTrigger.inst.displaying.Remove(this);
		}
		io[] array = inputFrom;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		array = outputTo;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
	}

	public IEnumerator WaitToHideIOs()
	{
		yield return new WaitForSeconds(1f);
		if (!ioTrigger.inst.displaying.Contains(this))
		{
			hideIOs(listRemove: true);
		}
	}

	public virtual void lightsOff(Renderer[] lights)
	{
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].sharedMaterial = wiring.inst.lightOff;
		}
	}

	public virtual void deviceHideState(bool hide)
	{
		GameObject[] array = hideObjs;
		foreach (GameObject gameObject in array)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(hide);
			}
		}
	}

	public void clearConnectedTo()
	{
		savedOutput = -1;
		io[] array = inputFrom;
		foreach (io obj in array)
		{
			obj.connectedTo = null;
			obj.power = 0;
			obj.wire = null;
		}
		array = outputTo;
		foreach (io obj2 in array)
		{
			obj2.connectedTo = null;
			obj2.power = 0;
			obj2.wire = null;
		}
		if (this is doorController)
		{
			(this as doorController)._door = null;
		}
		newPowerThru();
	}

	private IEnumerator waitNewPowerThru()
	{
		yield return null;
		newPowerThru();
	}

	private IEnumerator updateMouseOverText()
	{
		devicePanel dp = wiring.inst.devPanel;
		while (mouseOver && dp.panel == null)
		{
			yield return new WaitForSeconds(1f);
			if (mouseOver)
			{
				dp.text.text = setMouseOverText();
			}
		}
	}

	private string setMouseOverText()
	{
		string text = owner.info.named;
		if (this is timerDevice)
		{
			timerDevice timerDevice2 = this as timerDevice;
			text = "timer " + timerDevice2.time + "s\n";
			if (timerDevice2.timerOn)
			{
				text = text + timerDevice2.t + "s";
			}
		}
		else if (this is battery)
		{
			text = text + "\n usage: " + (this as battery).activeUsage;
		}
		else if (this is autoTurret)
		{
			autoTurret autoTurret2 = this as autoTurret;
			text = text + "\n" + autoTurret2.turretsInRange.Count + " in range";
			if (on)
			{
				text = text + " - " + autoTurret2.interfCount + " interference";
			}
			text = text + "\n" + autoTurret2.itemName;
		}
		else if (this is power)
		{
			text = text + "\n usage " + outUsage[0] + ", " + outUsage[1] + ", " + outUsage[2];
		}
		return text;
	}

	public IEnumerator playSound(AudioSource AS)
	{
		if ((bool)AS)
		{
			AS.enabled = true;
			AS.Play();
			yield return new WaitForSeconds(AS.clip.length);
			AS.enabled = false;
		}
	}

	public int getSwapValue()
	{
		if (value == 0)
		{
			return 1;
		}
		return 0;
	}

	public bool isElectric()
	{
		io[] array = inputFrom;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].type == 0)
			{
				return true;
			}
		}
		return false;
	}

	[ContextMenu("print owner")]
	public void printOwner()
	{
		MonoBehaviour.print(owner);
	}

	private void Reset()
	{
		GetComponent<BuilderPart>().device = this;
	}
}
