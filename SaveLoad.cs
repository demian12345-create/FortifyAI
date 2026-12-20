using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Pastebin;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoad : MonoBehaviour
{
	public class ioPair
	{
		public io output;

		public io input;

		public int color;

		public Vector3[] points;
	}

	private BuilderUI ui;

	private BuilderSystem sys;

	[HideInInspector]
	public string folderPath;

	[HideInInspector]
	private string loadPath;

	public InputField inputField;

	public InputField[] pastebinFields;

	public Toggle pastebinImportTog;

	public Text pastebinLabel;

	public GameObject codeToggle;

	public GameObject stabilityToggle;

	public GameObject loadWarnPanel;

	private Toggle codes;

	private bool addCodes = true;

	private bool pastebinWait;

	public Transform infoCanvas;

	private string[] partData;

	private string[] autosavePaths;

	private int autosaveIndex;

	private void Awake()
	{
		CultureInfo cultureInfo = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();
		cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
		Thread.CurrentThread.CurrentCulture = cultureInfo;
		sys = BuilderSystem.inst;
		ui = BuilderUI.inst;
		if (codeToggle != null)
		{
			codes = codeToggle.GetComponent<Toggle>();
		}
		folderPath = Application.dataPath + "/Saves/";
		if (!Directory.Exists(folderPath))
		{
			Directory.CreateDirectory(folderPath);
			BuilderUI.inst.menuToggle.isOn = true;
			BuilderUI.inst.guidePopUp.SetActive(value: true);
		}
		else
		{
			BuilderUI.inst.guidePopUp.SetActive(value: false);
		}
		string dataPath = Application.dataPath;
		autosavePaths = new string[3]
		{
			dataPath + "/Saves/autosave01.txt",
			dataPath + "/Saves/autosave02.txt",
			dataPath + "/Saves/autosave03.txt"
		};
		StartCoroutine(Autosave());
	}

	public void SavePressed()
	{
		if (fileList.inst.storedPath != "")
		{
			if (fileList.inst.jsonToggle.isOn)
			{
				RustCopyPaste.inst.CopyPasteExport(fileList.inst.storedPath + ".json", returns: false);
			}
			else
			{
				SaveFile(fileList.inst.storedPath + ".txt");
			}
		}
	}

	public void SaveAsPressed()
	{
		string text = inputField.text;
		if (string.IsNullOrEmpty(text))
		{
			popUp.inst.message("no name?");
			return;
		}
		if (text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			popUp.inst.message("invalid character in name");
			return;
		}
		string text2 = Path.Combine(folderPath, text);
		if (fileList.inst.jsonToggle.isOn)
		{
			RustCopyPaste.inst.CopyPasteExport(text2 += ".json", returns: false);
		}
		else
		{
			SaveFile(text2 += ".txt");
		}
		if (File.Exists(text2))
		{
			fileList.inst.changeSaveInfo(text2);
			fileList.inst.loadList();
		}
		else
		{
			popUp.inst.message("save failed");
		}
	}

	public void SaveFile(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			File.WriteAllText(path, Save(infoSpots: true));
			Debug.Log(path + " saved");
			string text = new DirectoryInfo(folderPath).Name;
			if (text != "Saves")
			{
				popUp.inst.message("saved in " + text);
			}
			else
			{
				popUp.inst.message("saved");
			}
		}
	}

	public string Save(bool infoSpots)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Transform transform = BuilderSystem.inst._transform;
		int num = 0;
		string text = "|" + roundUP(transform.position.x) + "|" + roundUP(transform.position.y) + "|" + roundUP(transform.position.z) + "|" + roundUP(transform.eulerAngles.x) + "|" + roundUP(transform.parent.eulerAngles.y);
		stringBuilder.Append(sys.currentScene.name + text + ";");
		if (sys.bpList.Count < 1)
		{
			return stringBuilder.ToString();
		}
		int id = sys.bpList[0].id;
		for (int i = 0; i < sys.bpList.Count; i++)
		{
			if (sys.bpList[i] == null)
			{
				continue;
			}
			BuilderPart builderPart = sys.bpList[i];
			if (i == 0 || id != builderPart.id)
			{
				if (i != 0)
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(sys.bpList[i].name);
				id = builderPart.id;
			}
			Transform transform2 = builderPart._transform;
			Vector3 vector = roundUpV3(transform2.position);
			string text2 = "," + vector.x + "|" + vector.y + "|" + vector.z;
			string text3 = "";
			if (builderPart.stage > 1)
			{
				text3 = builderPart.stage.ToString();
			}
			if ((bool)builderPart.block)
			{
				text2 = text2 + "|" + roundUP(transform2.eulerAngles.y) + "|" + builderPart.tier + "_" + builderPart.level + "_" + text3;
				if ((bool)builderPart.block.wallpaper)
				{
					Wallpaper wallpaper = builderPart.block.wallpaper;
					if (wallpaper.matId1 > -1 || wallpaper.matId2 > -1)
					{
						text2 += "_";
						if (wallpaper.matId1 > -1)
						{
							text2 += wallpaper.matId1;
						}
						if (wallpaper.matId2 > -1)
						{
							text2 = text2 + "/" + wallpaper.matId2;
						}
					}
				}
				else
				{
					text2 += "_";
				}
				stringBuilder.Append(text2);
				continue;
			}
			Vector3 vector2 = roundUpV3(transform2.eulerAngles);
			text2 = text2 + "|" + vector2.x + "_" + vector2.y + "_" + vector2.z + "|_" + builderPart.level + "_" + text3;
			if ((bool)builderPart.deploy && (bool)builderPart.deploy.lockEnt)
			{
				text2 += "|";
				if (addCodes)
				{
					text2 += builderPart.deploy.lockEnt.code;
				}
			}
			if ((bool)builderPart.door && !builderPart.door.open)
			{
				text2 += "_";
			}
			Device device = builderPart.device;
			if (device != null)
			{
				string text4 = "|";
				if (device is timerDevice)
				{
					text4 = text4 + (device as timerDevice).time + "\\";
				}
				else
				{
					text4 = ((!(device is counter) || (device as counter).resetValue <= 0) ? (text4 + device.value + "\\") : (text4 + device.value + "_" + (device as counter).resetValue + "\\"));
				}
				int num2 = 0;
				for (int j = 0; j < device.outputTo.Length; j++)
				{
					io io2 = device.outputTo[j];
					if (!io2.connectedTo)
					{
						continue;
					}
					num2++;
					text4 += "\\";
					if (io2.connectedTo.id != 0)
					{
						text4 = text4 + io2.connectedTo.id + "_0_" + j;
						io2.connectedTo.id = 0;
					}
					else
					{
						num++;
						text4 = text4 + num + "_0_" + j;
						io2.connectedTo.id = num;
					}
					if (io2.wire != null)
					{
						if (io2.wire.colorIndex > 0)
						{
							text4 = text4 + "_" + io2.wire.colorIndex;
						}
						LineRenderer lr = io2.wire.lr;
						Vector3[] array = new Vector3[lr.positionCount];
						lr.GetPositions(array);
						Vector3[] array2 = array;
						for (int k = 0; k < array2.Length; k++)
						{
							Vector3 vector3 = array2[k];
							text4 = text4 + "_" + roundUP(vector3.x) + "/" + roundUP(vector3.y) + "/" + roundUP(vector3.z);
						}
					}
					if (num2 > 1)
					{
						text4 = text4 ?? "";
					}
				}
				for (int l = 0; l < device.inputFrom.Length; l++)
				{
					io io3 = device.inputFrom[l];
					if ((bool)io3.connectedTo)
					{
						num2++;
						if (num2 > 1)
						{
							text4 += "\\";
						}
						if (io3.id == 0)
						{
							num = (io3.id = num + 1);
							text4 = text4 + num + "_1_" + l;
						}
						else
						{
							text4 = text4 + io3.id + "_1_" + l;
							io3.id = 0;
						}
					}
				}
				text2 += text4;
			}
			stringBuilder.Append(text2);
		}
		if (infoSpots)
		{
			List<infoSpot> spots = infoSpotPanel.inst.spots;
			if (spots.Count > 0)
			{
				string text5 = ";infoSpot";
				for (int m = 0; m < spots.Count; m++)
				{
					Vector3 vector4 = roundUpV3(spots[m].savedPos);
					text5 = text5 + "," + vector4.x + "|" + vector4.y + "|" + vector4.z;
					Quaternion savedRot = spots[m].savedRot;
					text5 = text5 + "|" + roundUP(savedRot.x) + "_" + roundUP(savedRot.y) + "_" + roundUP(savedRot.z) + "_" + roundUP(savedRot.w);
					string infoString = spots[m].infoString;
					infoString = infoString.Replace(",", "<");
					infoString = infoString.Replace(".", ">");
					text5 = text5 + "|" + infoString;
				}
				stringBuilder.Append(text5);
			}
		}
		if (RustCopyPaste.center != null)
		{
			Vector3 vector5 = roundUpV3(RustCopyPaste.center.transform.position);
			string value = ";center," + vector5.x + "|" + vector5.y + "|" + vector5.z;
			stringBuilder.Append(value);
		}
		if (Symmetry.inst.centerSet)
		{
			Vector3 vector6 = roundUpV3(Symmetry.inst.symTransform.position);
			Vector3 vector7 = roundUpV3(Symmetry.inst.symTransform.rotation.eulerAngles);
			string value2 = ";symmetry," + vector6.x + "|" + vector6.y + "|" + vector6.z + "|" + vector7.x + "_" + vector7.y + "_" + vector7.z + "|" + Symmetry.inst.getSymType();
			stringBuilder.Append(value2);
		}
		return stringBuilder.ToString();
	}

	public void LoadFile(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		if (!fileInfo.Exists)
		{
			popUp.inst.message("file not found");
			return;
		}
		if (fileInfo.Length == 0L)
		{
			popUp.inst.message("file is empty");
			return;
		}
		if (fileInfo.Name.Length > 7 && fileInfo.Name.Substring(0, 8) == "autosave")
		{
			popUp.inst.message("save as new file");
		}
		Debug.Log(path);
		if (Load(File.ReadAllText(path), clear: true))
		{
			fileList.inst.changeSaveInfo(path);
			if (BuilderSystem.multiplayer)
			{
				Multiplayer.sendResetCmd(sys.currentScene.buildIndex, 0uL);
				Multiplayer.inst.sendScene(sendAll: true);
			}
		}
		else
		{
			fileList.inst.changeSaveInfo("");
		}
	}

	public void loadFileButton(string path)
	{
		if (sys.bpList.Count > 0)
		{
			loadPath = path;
			loadWarnPanel.SetActive(value: true);
		}
		else
		{
			LoadFile(path);
		}
	}

	private bool Load(string LoadString, bool clear)
	{
		Symmetry.inst.symTog.isOn = false;
		if (LoadString[0].ToString() == "{")
		{
			popUp.inst.message("change file mode to rust copy-paste");
			return false;
		}
		popUp.inst.message("loading");
		if (clear)
		{
			sys.ClearScene();
		}
		bool isOn = BuilderUI.inst.mergeToggle.isOn;
		if (isOn)
		{
			popUp.inst.message("click to place merged");
			BuilderUI.inst.mergeToggle.isOn = false;
		}
		else
		{
			Symmetry.inst.centerSet = false;
		}
		string[] array = LoadString.Split(';');
		bool flag = false;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = false;
		Vector3 pos = Vector3.zero;
		float num = 0f;
		infoSpotPanel.inst.show = true;
		List<ioPair> list = new List<ioPair>();
		List<Device> list2 = new List<Device>();
		List<Vector3> list3 = new List<Vector3>();
		list.Add(new ioPair());
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (flag2)
			{
				flag2 = false;
				string[] array3 = text.Split('|');
				if (array3[0] == "terrain2d" || array3[0] == "terrain3d" || array3[0] == "caves" || array3[0] == "icebergs" || array3[0] == "water")
				{
					flag3 = false;
				}
				if (!isOn)
				{
					if (!flag3)
					{
						if (array3.Length == 6)
						{
							flag4 = true;
							Transform transform = BuilderSystem.inst._transform;
							Transform parent = transform.parent;
							parent.position = new Vector3(Convert.ToSingle(array3[1]), Convert.ToSingle(array3[2]), Convert.ToSingle(array3[3]));
							transform.localRotation = Quaternion.Euler(new Vector3(Convert.ToSingle(array3[4]), transform.localRotation.y, transform.localRotation.z));
							parent.rotation = Quaternion.Euler(new Vector3(parent.rotation.x, Convert.ToSingle(array3[5]), parent.rotation.z));
							CameraCtrl.setRotation();
						}
						sys.SceneLoader(-1, array3[0]);
						continue;
					}
					sys.SceneLoader(2, null);
				}
				else if (!flag3)
				{
					continue;
				}
			}
			string[] array4 = text.Split(',');
			string text2 = array4[0].ToString();
			switch (text2)
			{
			case "infoSpot":
				if (!isOn)
				{
					infoSpotPanel.inst.show = false;
					Transform parent2 = infoSpotPanel.inst.infoPanel.transform.parent;
					for (int j = 1; j < array4.Length; j++)
					{
						GameObject obj = UnityEngine.Object.Instantiate(Resources.Load(text2), Vector3.zero, Quaternion.identity) as GameObject;
						infoSpot component = obj.GetComponent<infoSpot>();
						infoSpotPanel.inst.spots.Add(component);
						partData = array4[j].Split('|');
						component.savedPos = partDataPosition();
						string[] array5 = partData[3].Split('_');
						component.savedRot.x = Convert.ToSingle(array5[0]);
						component.savedRot.y = Convert.ToSingle(array5[1]);
						component.savedRot.z = Convert.ToSingle(array5[2]);
						component.savedRot.w = Convert.ToSingle(array5[3]);
						string text3 = partData[4];
						text3 = text3.Replace("<", ",");
						text3 = text3.Replace(">", ".");
						component.infoString = text3;
						obj.transform.SetParent(parent2);
					}
				}
				continue;
			case "center":
				if (!isOn)
				{
					partData = array4[1].Split('|');
					Vector3 position = partDataPosition();
					(RustCopyPaste.center = UnityEngine.Object.Instantiate(Resources.Load(text2), position, Quaternion.identity) as GameObject).SetActive(value: false);
				}
				continue;
			case "symmetry":
				if (!isOn)
				{
					partData = array4[1].Split('|');
					Symmetry.inst.symTransform.position = partDataPosition();
					string[] stringArr = partData[3].Split('_');
					Symmetry.inst.symTransform.rotation = Quaternion.Euler(stringToV3(stringArr));
					int num2 = int.Parse(partData[4]);
					if (num2 < Symmetry.inst.togList.Count)
					{
						Symmetry.inst.togList[num2].isOn = true;
						Symmetry.inst.centerSet = true;
					}
				}
				continue;
			}
			GameObject prefabFromName = MGMT.inst.getPrefabFromName(text2);
			if (!prefabFromName)
			{
				flag = true;
				MonoBehaviour.print(text2);
				continue;
			}
			for (int k = 1; k < array4.Length; k++)
			{
				partData = array4[k].Split('|');
				if (partData.Length < 4)
				{
					continue;
				}
				Vector3 vector = partDataPosition();
				if (vector.y < -100f)
				{
					continue;
				}
				if (!flag4)
				{
					if (vector.y > num)
					{
						num = vector.y;
					}
					if (k == 1)
					{
						pos = vector;
					}
				}
				string[] stringArr2 = partData[3].Split('_');
				Vector3 euler = stringToV3(stringArr2);
				BuilderPart component2 = UnityEngine.Object.Instantiate(prefabFromName, vector, Quaternion.Euler(euler)).GetComponent<BuilderPart>();
				component2.name = prefabFromName.name;
				if (partData.Length >= 5 && partData[4].Length != 0)
				{
					string[] array6 = partData[4].Split('_');
					if ((bool)component2.block)
					{
						if (array6[0].Length > 0)
						{
							component2.tier = IntParseFast(array6[0]);
							component2.rend[0].sharedMaterial = sys.tierMats[component2.tier];
						}
						if (array6.Length == 4 && array6[3].Length > 0)
						{
							string[] array7 = array6[3].Split('/');
							int id = -1;
							int id2 = -1;
							if (array7[0].Length > 0)
							{
								id = IntParseFast(array7[0]);
							}
							if (array7.Length > 1)
							{
								id2 = IntParseFast(array7[1]);
							}
							component2.block.addWallpaper(id, id2, sym: false, send: false);
						}
					}
					if (!flag3)
					{
						component2.level = float.Parse(array6[1]);
					}
					else
					{
						component2.level = 0f;
					}
					if (array6.Length >= 3 && array6[2] != "")
					{
						component2.stage = IntParseFast(array6[2]);
					}
				}
				if (partData.Length >= 6 && partData[5] != "")
				{
					Device device = component2.device;
					if (device != null)
					{
						if (device.powerSource)
						{
							list2.Add(device);
						}
						string[] array8 = partData[5].Split('\\');
						if (device.usesValue)
						{
							if (device is timerDevice)
							{
								device.setValue(float.Parse(array8[0]), send: false);
							}
							else if (device is counter)
							{
								string[] array9 = array8[0].Split('_');
								device.setValue(int.Parse(array9[0]), send: false);
								if (array9.Length > 1)
								{
									(device as counter).resetValue = int.Parse(array9[1]);
								}
							}
							else
							{
								int num3 = int.Parse(array8[0]);
								if (device is power && num3 == 0)
								{
									num3 = 100;
								}
								device.setValue(num3, send: false);
							}
						}
						for (int l = 1; l < array8.Length; l++)
						{
							string[] array10 = array8[l].Split('_');
							if (array10.Length == 1)
							{
								continue;
							}
							int num4 = int.Parse(array10[0]);
							if (num4 >= list.Count)
							{
								list.Add(new ioPair());
							}
							int num5 = int.Parse(array10[2]);
							if (int.Parse(array10[1]) == 0)
							{
								if (num4 > list.Count - 1)
								{
									list.RemoveAt(list.Count - 1);
									Debug.Log("connection ID error");
									continue;
								}
								if (num5 < device.outputTo.Length)
								{
									list[num4].output = device.outputTo[num5];
								}
								list3.Clear();
								for (int m = 3; m < array10.Length; m++)
								{
									if (array10[m].Length < 3)
									{
										list[num4].color = int.Parse(array10[m]);
										continue;
									}
									string[] stringArr3 = array10[m].Split('/');
									list3.Add(stringToV3(stringArr3));
								}
								if (list3.Count > 1)
								{
									list[num4].points = list3.ToArray();
								}
							}
							else if (num4 > list.Count - 1)
							{
								list.RemoveAt(list.Count - 1);
								Debug.Log("connection ID error");
							}
							else if (num5 < device.inputFrom.Length)
							{
								list[num4].input = device.inputFrom[num5];
							}
						}
					}
					else
					{
						string[] array11 = partData[5].Split('_');
						if (array11.Length == 1)
						{
							if (array11[0] == "_")
							{
								if ((bool)component2.door)
								{
									StartCoroutine(component2.door.changeDoorMeshState(state: false, audio: false, send: false));
								}
							}
							else if ((bool)component2.deploy && (bool)component2.deploy.lockEnt)
							{
								locks.inst.addCodelock(component2, array11[0]);
							}
						}
						else
						{
							if ((bool)component2.deploy && (bool)component2.deploy.lockEnt)
							{
								locks.inst.addCodelock(component2, array11[0]);
							}
							if ((bool)component2.door)
							{
								StartCoroutine(component2.door.changeDoorMeshState(state: false, audio: false, send: false));
							}
						}
					}
				}
				if (isOn)
				{
					component2.selected = true;
					if ((bool)component2.device)
					{
						component2.device.owner = component2;
					}
					sys.objList.Add(component2.gameObject);
					if (flag3)
					{
						component2.gameObject.layer = 0;
					}
				}
				else
				{
					sys.PlacedSetup(component2, send: false, notLoaded: false, sound: false, useCodeTog: false);
				}
			}
		}
		int count = sys.bpList.Count;
		for (int n = 0; n < count; n++)
		{
			if ((bool)sys.bpList[n].block)
			{
				sys.bpList[n].block.GetNeighborLinks(updateNeighbors: false, clear: false);
			}
		}
		for (int num6 = 0; num6 < count; num6++)
		{
			block block2 = sys.bpList[num6].block;
			if ((bool)block2)
			{
				if ((bool)block2.conditional)
				{
					block2.conditional.RunCheck();
				}
				if ((bool)block2.stabilityEntity)
				{
					block2.stabilityEntity.UpdateStability();
				}
			}
		}
		infoSpotPanel.inst.toggleSpots(hide: false);
		if (flag)
		{
			popUp.inst.message("invalid part data, incomplete save string?");
		}
		else if (!isOn)
		{
			ui.saveButton.interactable = true;
		}
		for (int num7 = 1; num7 < list.Count; num7++)
		{
			ioPair ioPair2 = list[num7];
			if (ioPair2.output == null || ioPair2.input == null)
			{
				Debug.Log("IO pair missing");
			}
			else if (ioPair2.output.type != ioPair2.input.type)
			{
				Debug.Log("IO type mismatch");
			}
			else
			{
				wiring.inst.wiredConnect(ioPair2.output, ioPair2.input, ioPair2.points, ioPair2.color, powerThru: false, send: false);
			}
		}
		list.Clear();
		foreach (Device item in list2)
		{
			item.newPowerThru();
		}
		if (!isOn)
		{
			if (!flag4)
			{
				CameraCtrl.parent.position = new Vector3(pos.x + 10f, num + 5f, pos.z + 10f);
				CameraCtrl.lookAt(pos);
				CameraCtrl.setRotation();
			}
			if (flag3)
			{
				GetComponent<SetLevels>().setLevels();
			}
		}
		else
		{
			ui.menuToggle.isOn = false;
		}
		return true;
	}

	public void continueLoading(bool load)
	{
		if (load && loadPath != null)
		{
			LoadFile(loadPath);
		}
		loadPath = null;
		loadWarnPanel.SetActive(value: false);
	}

	public void ClipboardExport()
	{
		if (!codes.isOn)
		{
			addCodes = false;
		}
		if (fileList.inst.jsonToggle.isOn)
		{
			GUIUtility.systemCopyBuffer = RustCopyPaste.inst.CopyPasteExport(null, returns: true);
		}
		else
		{
			GUIUtility.systemCopyBuffer = Save(infoSpots: true);
		}
		addCodes = true;
	}

	public void ClipboardImport()
	{
		if (fileList.inst.jsonToggle.isOn)
		{
			RustCopyPaste.inst.CopyPasteString(GUIUtility.systemCopyBuffer);
		}
		else
		{
			Load(GUIUtility.systemCopyBuffer, clear: true);
		}
		fileList.inst.changeSaveInfo("");
		if (BuilderSystem.multiplayer)
		{
			Multiplayer.sendResetCmd(sys.currentScene.buildIndex, 0uL);
			Multiplayer.inst.sendScene(sendAll: true);
		}
	}

	public void WorkshopLoad(string content)
	{
		Load(content, clear: true);
		fileList.inst.changeSaveInfo("");
		if (BuilderSystem.multiplayer)
		{
			Multiplayer.sendResetCmd(sys.currentScene.buildIndex, 0uL);
			Multiplayer.inst.sendScene(sendAll: true);
		}
	}

	public void MergeFile(string path)
	{
		if (!BuilderSystem.editMode)
		{
			ui.editToggle.isOn = true;
		}
		foreach (GameObject obj in sys.objList)
		{
			sys.changeSelection(obj, add: false);
		}
		Load(File.ReadAllText(path), clear: false);
		copyMove.inst.CopyMove(_merge: true);
	}

	private IEnumerator Autosave()
	{
		bool flag = false;
		while (true)
		{
			float seconds = (float)Options.autosaveFreq * 60f;
			if (flag)
			{
				seconds = 60f;
			}
			yield return new WaitForSeconds(seconds);
			if (Stability.inst.raidMode)
			{
				flag = true;
				continue;
			}
			if (autosaveIndex > 2)
			{
				autosaveIndex = 0;
			}
			File.WriteAllText(autosavePaths[autosaveIndex], Save(infoSpots: true));
			autosaveIndex++;
			flag = false;
		}
	}

	public void PastebinModeState()
	{
		if (pastebinImportTog.isOn)
		{
			pastebinLabel.text = "Import Pastebin";
			pastebinFields[0].gameObject.SetActive(value: false);
			pastebinFields[1].gameObject.SetActive(value: true);
		}
		else
		{
			pastebinLabel.text = "Get Pastebin Link";
			pastebinFields[0].gameObject.SetActive(value: true);
			pastebinFields[1].gameObject.SetActive(value: false);
		}
	}

	public void PastebinButtPressed()
	{
		if (pastebinImportTog.isOn)
		{
			PastebinImport();
		}
		else
		{
			PastebinGetLink();
		}
	}

	public void CopyPastebinLink()
	{
		GUIUtility.systemCopyBuffer = PastebinCreate.response;
		popUp.inst.message("copied to clipboard");
	}

	private void PastebinGetLink()
	{
		if (!pastebinWait)
		{
			string text = "";
			text = ((!fileList.inst.jsonToggle.isOn) ? PastebinCreate.Send(Save(infoSpots: true), fileList.inst.storedText.text) : PastebinCreate.Send(RustCopyPaste.inst.CopyPasteExport(null, returns: true), fileList.inst.storedText.text));
			pastebinFields[0].text = text;
			GUIUtility.systemCopyBuffer = text;
			StartCoroutine(PastebinWait());
		}
		else
		{
			popUp.inst.message("10 sec. wait between pastebins");
		}
	}

	private void PastebinImport()
	{
		if (pastebinFields[1].text == "")
		{
			popUp.inst.message("code/link missing from field");
			return;
		}
		string text = pastebinFields[1].text.Split(new char[1] { '/' }).Last();
		if (text == "")
		{
			popUp.inst.message("incorrect code/link");
			return;
		}
		if (fileList.inst.jsonToggle.isOn)
		{
			RustCopyPaste.inst.CopyPasteString(PastebinCreate.Get(text));
		}
		else
		{
			Load(PastebinCreate.Get(text), clear: true);
		}
		fileList.inst.changeSaveInfo("");
		if (BuilderSystem.multiplayer)
		{
			Multiplayer.sendResetCmd(sys.currentScene.buildIndex, 0uL);
			Multiplayer.inst.sendScene(sendAll: true);
		}
	}

	private IEnumerator PastebinWait()
	{
		pastebinWait = true;
		yield return new WaitForSeconds(10f);
		pastebinWait = false;
	}

	private int SortById(BuilderPart bp1, BuilderPart bp2)
	{
		return bp1.id.CompareTo(bp2.id);
	}

	public static int IntParseFast(string value)
	{
		int num = 0;
		foreach (char c in value)
		{
			num = 10 * num + (c - 48);
		}
		return num;
	}

	private float roundUP(float val)
	{
		val = Mathf.Round(val * 1000f) / 1000f;
		return val;
	}

	private Vector3 roundUpV3(Vector3 v3)
	{
		Vector3 result = default;
		result.x = Mathf.Round(v3.x * 1000f) / 1000f;
		result.y = Mathf.Round(v3.y * 1000f) / 1000f;
		result.z = Mathf.Round(v3.z * 1000f) / 1000f;
		return result;
	}

	private Vector3 partDataPosition()
	{
		Vector3 result = default;
		result.x = Convert.ToSingle(partData[0]);
		result.y = Convert.ToSingle(partData[1]);
		result.z = Convert.ToSingle(partData[2]);
		return result;
	}

	private Vector3 stringToV3(string[] stringArr)
	{
		Vector3 result = Vector3.zero;
		if (stringArr.Length == 3)
		{
			result.x = Convert.ToSingle(stringArr[0]);
			result.y = Convert.ToSingle(stringArr[1]);
			result.z = Convert.ToSingle(stringArr[2]);
		}
		else
		{
			result = new Vector3(0f, Convert.ToSingle(partData[3]), 0f);
		}
		return result;
	}
}
