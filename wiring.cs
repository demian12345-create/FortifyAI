using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class wiring : MonoBehaviour
{
	public enum connected
	{
		input,
		output,
		none
	}

	public static wiring inst;

	public bool on;

	public int ioMode;

	private bool tooClose;

	public RectTransform[] modeButtons;

	public Text IoText;

	public PlacingLine placingLine;

	public GameObject warningPanel;

	public bool wireFlow;

	public bool labelsOn;

	public LayerMask rayMask;

	public LayerMask ioTriggerMask;

	private BuilderSystem sys;

	public Toggle wireTog;

	public RectTransform panelRT;

	public devicePanel devPanel;

	public Text lengthText;

	public Text jointText;

	public wire wire;

	private io io1;

	private int ioLayer;

	public wire wirePrefab;

	public wire pipePrefab;

	public AudioClip[] sounds;

	private Renderer wireRend;

	public Material wireMat;

	public Material wireMatGlow;

	public Material wireMatGlowFlow;

	public TMP_FontAsset[] wirePowerFonts;

	private int[] placingColorIndex = new int[2];

	public Toggle[] modeToggles;

	public GameObject[] placingColorPanels;

	public Material[] wireMatColors;

	public Material[] wireMatColorsFlow;

	public Material[] pipeMatColors;

	public Material[] pipeMatColorsFlow;

	private LineRenderer lr;

	public Material lightGreen;

	public Material lightRed;

	public Material lightOff;

	public Material[] ioMats;

	public Material[] ioMatsOver;

	public Material[] ioMatsConnect;

	public int newPID;

	public int newUID;

	private int endIndex;

	public float wireLength;

	public connected io1Type = connected.none;

	private connected ioType;

	private RaycastHit hit;

	private Transform hitT;

	private Collider hitCol;

	private void Awake()
	{
		inst = this;
		sys = BuilderSystem.inst;
		ioLayer = LayerMask.NameToLayer("io");
		lengthText.enabled = false;
		jointText.enabled = false;
	}

	private void FixedUpdate()
	{
		if (Physics.Raycast(CameraCtrl.mouseRay, out hit, 100f, ioTriggerMask))
		{
			ioTrigger.inst.move(hit.point);
			hitT = hit.transform;
			hitCol = hit.collider;
		}
	}

	private void Update()
	{
		if (BuilderUI.inst.mouseOverUI)
		{
			return;
		}
		float num = 0f;
		if (Input.anyKey)
		{
			if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
			{
				modeToggles[0].isOn = true;
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
			{
				modeToggles[1].isOn = true;
				return;
			}
			if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
			{
				modeToggles[2].isOn = true;
				return;
			}
			if (Input.GetKeyDown(KeyCode.Backspace) && wire != null)
			{
				if (endIndex == 1)
				{
					resetWireData(triggerReset: false);
				}
				else
				{
					changeLastPoint(null, undo: true);
				}
				return;
			}
		}
		if (!hitT)
		{
			return;
		}
		if (endIndex > 0)
		{
			num = Vector3.Distance(lr.GetPosition(endIndex - 1), hit.point) * 3f;
			if (wireLength + num >= 30f)
			{
				lengthText.text = "30.00m";
				return;
			}
		}
		if (hitCol.gameObject.layer == ioLayer)
		{
			if (hitCol.CompareTag("output"))
			{
				ioType = connected.output;
			}
			else
			{
				ioType = connected.input;
			}
			if (endIndex > 0)
			{
				snapWireEnd(hitT.position);
			}
		}
		else
		{
			if (Inputs.map.Remove.WasPressedThisFrame() && wire != null)
			{
				resetWireData(triggerReset: false);
				return;
			}
			ioType = connected.none;
			if (endIndex > 0)
			{
				moveWireEnd(hit);
			}
		}
		if (Input.GetMouseButtonDown(0))
		{
			if (ioMode == 4 && endIndex > 0 && (placingLine.blocked || tooClose))
			{
				return;
			}
			if (ioType != connected.none)
			{
				if (io1Type == connected.none)
				{
					io1 = hitCol.GetComponent<io>();
					if (io1.connectedTo != null)
					{
						io1 = null;
						return;
					}
					startWire(hitT);
				}
				else
				{
					io component = hitCol.GetComponent<io>();
					if (component.connectedTo != null || !combinerCheck(component))
					{
						return;
					}
					Transform transform = component.transform;
					Transform transform2 = io1.transform;
					if (!io1.dev.selfLoop && transform2.parent == transform.parent)
					{
						return;
					}
					int color = 0;
					if (io1.type == 1)
					{
						color = 6;
						if (io1.tag == "output")
						{
							if (transform.position.y > transform2.position.y)
							{
								popUp.inst.message("connection requires pump");
							}
						}
						else if (transform2.position.y > transform.position.y)
						{
							popUp.inst.message("connection requires pump");
						}
					}
					if (io1Type != ioType)
					{
						snapWireEnd(hitT.position);
						if (io1Type == connected.input)
						{
							ioConnect(component, io1, color);
						}
						else
						{
							ioConnect(io1, component, color);
						}
						StartCoroutine(ioInfoBlock(component));
						if (ioMode == 0)
						{
							AudioPlayer.inst.playAtPoint(hitT.position, sounds[0], 1f);
						}
						else
						{
							AudioPlayer.inst.playAtPoint(hitT.position, sounds[1], 0.6f);
						}
						wire = null;
						resetWireData(triggerReset: false);
					}
				}
			}
			else if (endIndex > 0 && endIndex <= 16)
			{
				Vector3 vector = moveWireEnd(hit);
				wireLength += num;
				jointText.text = 16 - endIndex + " bends left";
				endIndex++;
				lr.positionCount++;
				lr.SetPosition(endIndex, vector);
				if (wire is pipe)
				{
					AudioPlayer.inst.playAtPoint(hitT.position, sounds[1], 0.6f);
					placingLine.updateLine(vector, vector);
					if (endIndex > 1)
					{
						(wire as pipe).buildPipe(_placing: true, undo: false);
					}
				}
			}
		}
		lengthText.text = (wireLength + num).ToString("#.00") + "m";
	}

	private void snapWireEnd(Vector3 pos)
	{
		if (ioMode == 4)
		{
			tooClose = placingLine.updateLine(Vector3.zero, pos);
		}
		lr.SetPosition(endIndex, pos);
	}

	private Vector3 moveWireEnd(RaycastHit hit)
	{
		if (ioMode == 4)
		{
			Vector3 vector = hit.point + hit.normal * 0.02f;
			lr.SetPosition(endIndex, vector);
			tooClose = placingLine.updateLine(Vector3.zero, vector);
			return vector;
		}
		Vector3 vector2 = hit.point + hit.normal * 0.01f;
		lr.SetPosition(endIndex, vector2);
		return vector2;
	}

	private void startWire(Transform hitT)
	{
		if (ioMode == 0)
		{
			AudioPlayer.inst.playAtPoint(hitT.position, sounds[0], 1f);
		}
		else
		{
			AudioPlayer.inst.playAtPoint(hitT.position, sounds[1], 0.6f);
		}
		if (ioMode == 4)
		{
			wire = UnityEngine.Object.Instantiate(pipePrefab, hit.point, Quaternion.identity);
			placingLine.transform.parent.gameObject.SetActive(value: true);
			tooClose = placingLine.updateLine(hitT.position, hit.point);
			if (placingColorIndex[1] > 0)
			{
				wire.setMat(placingColorIndex[1], circuit: false);
			}
		}
		else
		{
			wire = UnityEngine.Object.Instantiate(wirePrefab, hit.point, Quaternion.identity);
			if (placingColorIndex[0] > 0)
			{
				wire.setMat(placingColorIndex[0], circuit: false);
			}
		}
		lr = wire.lr;
		if (io1.type == 1)
		{
			lr.material = wireMatColors[6];
		}
		lr.SetPosition(endIndex, hitT.position);
		lr.SetPosition(1, hit.point);
		endIndex = 1;
		jointText.text = "16 bends left";
		lengthText.enabled = true;
		jointText.enabled = true;
		if (hit.collider.tag == "output")
		{
			io1Type = connected.output;
		}
		else
		{
			io1Type = connected.input;
		}
		ioTrigger.inst.displayByType(io1Type);
	}

	private void ioConnect(io outputIO, io inputIO, int color)
	{
		outputIO.wire = wire;
		MGMT.inst.undoListInsert();
		MGMT.inst.undoListList[0].Add(new AddedWire(wiredConnect(outputIO, inputIO, null, color, powerThru: true, send: true)));
	}

	public wire wiredConnect(io outputIO, io inputIO, Vector3[] points, int color, bool powerThru, bool send)
	{
		outputIO.connectedTo = inputIO;
		outputIO.setMaterialConnect();
		inputIO.connectedTo = outputIO;
		inputIO.setMaterialConnect();
		if ((outputIO.type == 0) & powerThru)
		{
			try
			{
				outputIO.dev.newPowerThru();
			}
			catch
			{
				MonoBehaviour.print("powerThru error");
			}
		}
		if (outputIO.wire == null)
		{
			wire wire2 = null;
			wire2 = ((outputIO.type != 4) ? UnityEngine.Object.Instantiate(wirePrefab, points[0], Quaternion.identity) : UnityEngine.Object.Instantiate(pipePrefab, points[0], Quaternion.identity));
			wire2.lr.positionCount = points.Length;
			wire2.lr.SetPositions(points);
			outputIO.wire = wire2;
		}
		else
		{
			if (points == null)
			{
				points = new Vector3[lr.positionCount];
				lr.GetPositions(points);
			}
			if (Vector3.Distance(inputIO.transform.position, points[0]) > 0.05f)
			{
				Array.Reverse(points);
				lr.SetPositions(points);
			}
		}
		wire wire3 = outputIO.wire;
		if (outputIO.type == 0)
		{
			wire3.getMidpoint(points);
			if (labelsOn)
			{
				wire3.powerDisplay.SetActive(value: true);
			}
		}
		inputIO.wire = wire3;
		wire3.output = outputIO;
		wire3.input = inputIO;
		if (wire3.colorIndex > 0)
		{
			wire3.setMat(wire3.colorIndex, circuit: false);
		}
		else
		{
			wire3.setMat(color, circuit: false);
		}
		if (wire3 is pipe)
		{
			(wire3 as pipe).buildPipe(_placing: false, undo: false);
		}
		BuilderSystem.wireList.Add(wire3);
		if (!outputIO.dev.owner)
		{
			outputIO.dev.owner = outputIO.dev.GetComponent<BuilderPart>();
		}
		BuilderPart owner = outputIO.dev.owner;
		if (!inputIO.dev.owner)
		{
			inputIO.dev.owner = inputIO.dev.GetComponent<BuilderPart>();
		}
		BuilderPart owner2 = inputIO.dev.owner;
		float level = owner.level;
		float level2 = owner2.level;
		if (level < level2)
		{
			wire3.lvl = level;
		}
		else
		{
			wire3.lvl = level2;
		}
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendWire(Multiplayer.syncObjList.IndexOf(owner), inSyncId: Multiplayer.syncObjList.IndexOf(owner2), outIndex: outputIO.index, inIndex: inputIO.index, points: points, powerThru: true, sendAll: true);
		}
		return wire3;
	}

	private void changeLastPoint(Vector3[] points, bool undo)
	{
		if (points == null)
		{
			points = new Vector3[lr.positionCount];
			lr.GetPositions(points);
		}
		int num = points.Length;
		if (undo)
		{
			num--;
		}
		Vector3[] array = new Vector3[num];
		Array.Copy(points, array, array.Length);
		array[^1] = points[^1];
		lr.positionCount = array.Length;
		lr.SetPositions(array);
		endIndex = array.Length - 1;
		jointText.text = 16 - (endIndex - 1) + " bends left";
		if (ioMode == 4)
		{
			(wire as pipe).buildPipe(_placing: true, undo: true);
			_ = ref array[endIndex];
			placingLine.transform.parent.gameObject.SetActive(value: true);
			placingLine.updateLine(array[endIndex - 1], array[endIndex]);
		}
		calcWireLength(array);
	}

	public void disconnectEnd(io io)
	{
		wire = io.wire;
		BuilderSystem.wireList.Remove(io.wire);
		lr = io.wire.lr;
		io1 = io.connectedTo;
		io.wire = null;
		io1.wire = null;
		io.sendDisconnect(destroyed: false);
		if (io1.tag == "output")
		{
			io1Type = connected.output;
		}
		else
		{
			io1Type = connected.input;
		}
		Vector3[] array = new Vector3[lr.positionCount];
		lr.GetPositions(array);
		if (Vector3.Distance(io1.transform.position, lr.GetPosition(0)) > 0.1f)
		{
			Array.Reverse(array);
			lr.SetPositions(array);
		}
		changeLastPoint(array, undo: false);
		if (BuilderSystem.multiplayer)
		{
			Sender.sendWireRemove(io);
		}
		lengthText.enabled = true;
		jointText.enabled = true;
	}

	public void wiringMode()
	{
		if (wireTog.isOn)
		{
			on = true;
			sys.hidePlacePart();
			ioTrigger.inst.ioTriggerCol.gameObject.SetActive(value: true);
			if (BuilderSystem.editMode)
			{
				BuilderUI.inst.editToggle.isOn = false;
			}
		}
		else
		{
			on = false;
			if (wirePanel.inst.panel.activeSelf)
			{
				wirePanel.inst.panel.SetActive(value: false);
			}
			ioTrigger.inst.stopDisplaying();
			ioTrigger.inst.ioTriggerCol.gameObject.SetActive(value: false);
			if (devPanel.panel != null)
			{
				devPanel.closePanel();
			}
			devPanel.text.enabled = false;
			resetWireData(triggerReset: true);
		}
		RayPlace.noPlace = on;
		if (!on)
		{
			sys.rpOverCheck();
		}
		else
		{
			overCheck();
		}
		sys.SetPlaceColMode(on);
		enabled = on;
		RectTransform[] array = modeButtons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GetChild(1).gameObject.SetActive(on);
		}
	}

	public void overCheck()
	{
		if (Physics.Raycast(CameraCtrl.mouseRay, out var hitInfo, 1000f) && hitInfo.transform.CompareTag("deploy"))
		{
			Device component = hitInfo.transform.GetComponent<Device>();
			if ((bool)component)
			{
				component.MouseEnter();
			}
		}
	}

	public void changeIoMode(int newMode)
	{
		if (!on)
		{
			wireTog.isOn = true;
		}
		if (newMode != ioMode)
		{
			ioMode = newMode;
			ioTrigger.inst.stopDisplaying();
			ioTrigger.inst.ioTriggerCol.position = Vector3.zero;
			resetWireData(triggerReset: true);
			if (ioMode == 0)
			{
				IoText.text = "Wire";
				_ = modeButtons[0];
			}
			placingColorPanels[0].SetActive(ioMode == 0);
			if (ioMode == 4)
			{
				IoText.text = "Pipe";
				_ = modeButtons[1];
			}
			placingColorPanels[1].SetActive(ioMode == 4);
			if (ioMode == 1)
			{
				IoText.text = "Hose";
				_ = modeButtons[2];
			}
		}
	}

	public void setPlacingWireColor(int index)
	{
		int num = 0;
		if (ioMode == 4)
		{
			num = 1;
		}
		placingColorIndex[num] = index;
		if ((bool)wire)
		{
			wire.setMat(placingColorIndex[num], circuit: false);
		}
	}

	private void resetWireData(bool triggerReset)
	{
		if ((bool)wire)
		{
			UnityEngine.Object.Destroy(wire.gameObject);
		}
		wire = null;
		lr = null;
		wireLength = 0f;
		endIndex = 0;
		placingLine.transform.parent.gameObject.SetActive(value: false);
		io1Type = connected.none;
		ioType = connected.none;
		if ((bool)io1)
		{
			io1.setMaterial();
			io1 = null;
		}
		lengthText.enabled = false;
		jointText.enabled = false;
		if (triggerReset)
		{
			ioTrigger.inst.stopDisplaying();
			StartCoroutine(ioTrigger.inst.resetPos());
		}
		else
		{
			ioTrigger.inst.displayByType(connected.none);
		}
	}

	private IEnumerator ioInfoBlock(io io)
	{
		io.blockPanel = true;
		yield return null;
		io.blockPanel = false;
	}

	private IEnumerator warning()
	{
		warningPanel.SetActive(value: true);
		yield return new WaitForSeconds(1f);
		warningPanel.SetActive(value: false);
	}

	private void calcWireLength(Vector3[] points)
	{
		Vector3 a = Vector3.zero;
		wireLength = 0f;
		for (int i = 0; i < points.Length - 1; i++)
		{
			if (i > 0)
			{
				wireLength += Vector3.Distance(a, points[i]) * 3f;
			}
			a = points[i];
		}
	}

	public void wireFlowMode()
	{
		wireFlow = !wireFlow;
		foreach (wire wire in BuilderSystem.wireList)
		{
			if ((bool)wire)
			{
				if (wire.lockGlow)
				{
					wire.highlightMat(state: true);
				}
				else
				{
					wire.highlightMat(state: false);
				}
			}
		}
	}

	public void showLabels(bool state)
	{
		labelsOn = state;
		camAlignStatic.inst.enabled = state;
		foreach (wire wire in BuilderSystem.wireList)
		{
			if (!(wire == null) && wire.output.type == 0)
			{
				if (!state)
				{
					wire.powerText.text = "0";
				}
				else
				{
					wire.powerText.text = wire.output.power.ToString();
				}
				wire.powerDisplay.SetActive(state);
			}
		}
	}

	public bool isWirePlacing()
	{
		if (on)
		{
			return io1Type != connected.none;
		}
		return false;
	}

	private bool combinerCheck(io io2)
	{
		if (ioMode != 0)
		{
			return true;
		}
		if (io1.dev is combiner && io1.tag == "input")
		{
			return io2.dev.combine;
		}
		if (io2.dev is combiner && io2.tag == "input")
		{
			return io1.dev.combine;
		}
		return true;
	}
}
