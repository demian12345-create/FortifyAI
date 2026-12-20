using System;
using System.Collections.Generic;
using System.IO;
using RustCopyPasteFormat;
using UnityEngine;

public class RustCopyPasteImport : MonoBehaviour
{
	private float highY;

	public void Import(Root root)
	{
		Symmetry.inst.symTog.isOn = false;
		Symmetry.inst.centerSet = false;
		GameObject gameObject = null;
		BuilderSystem.inst.ClearScene();
		BuilderSystem.inst.SceneLoader(2, null);
		RustCopyPaste.center = UnityEngine.Object.Instantiate(RustCopyPaste.inst.centerPrefab, Vector3.zero, Quaternion.identity);
		List<OutputIO> list = new List<OutputIO>();
		List<InputIO> list2 = new List<InputIO>();
		List<Device> list3 = new List<Device>();
		int num = 0;
		List<BuilderPart> list4 = new List<BuilderPart>();
		float num2 = 0f;
		GameObject gameObject2 = null;
		string rustPrefab = "";
		Vector3 position = default;
		Vector3 euler = default;
		for (int i = 0; i < root.entities.Count; i++)
		{
			Entities entities = root.entities[i];
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(entities.prefabname);
			if (fileNameWithoutExtension != rustPrefab)
			{
				rustPrefab = fileNameWithoutExtension;
				int num3 = RustCopyPaste.partList.FindIndex((RustCopyPaste.PartList item) => item.Name == rustPrefab);
				if (num3 < 0)
				{
					continue;
				}
				gameObject2 = MGMT.inst.prefabList[RustCopyPaste.partList[num3].Id];
			}
			if (gameObject2 == null)
			{
				continue;
			}
			position.x = Convert.ToSingle(entities.pos.x) * 0.33333f;
			position.y = Convert.ToSingle(entities.pos.y) * 0.33333f + 0.5f;
			position.z = Convert.ToSingle(entities.pos.z) * 0.33333f;
			if (position.y > highY)
			{
				highY = position.y;
			}
			euler.x = Convert.ToSingle(entities.rot.x) * 57.29578f;
			euler.y = Convert.ToSingle(entities.rot.y) * 57.29578f;
			euler.z = Convert.ToSingle(entities.rot.z) * 57.29578f;
			GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2, position, Quaternion.Euler(euler));
			gameObject3.name = gameObject2.name;
			BuilderPart component = gameObject3.GetComponent<BuilderPart>();
			Transform transform = component._transform;
			component.level = 0f;
			if ((bool)component.block)
			{
				if (entities.grade != 5)
				{
					component.tier = entities.grade;
					component.rend[0].sharedMaterial = BuilderSystem.inst.tierMats[component.tier];
				}
				if (!component.block.roof)
				{
					int num4 = -1;
					if (entities.wallpaperID > -1)
					{
						num4 = wallpaperPanel.inst.getMatId((int)entities.wallpaperID);
					}
					int num5 = -1;
					if (entities.wallpaperID2 > -1)
					{
						num5 = wallpaperPanel.inst.getMatId((int)entities.wallpaperID2);
					}
					if (num4 > -1 || num5 > -1)
					{
						component.block.addWallpaper(num4, num5, sym: false, send: false);
					}
				}
				if ((bool)component.origin && !component.found)
				{
					transform.rotation = component.origin.rotation;
					transform.Translate(transform.position - component.origin.position, Space.World);
				}
				else
				{
					if (!component.block.stairs)
					{
						transform.Translate(Vector3.up * 0.0333f);
					}
					if (component.block.pillar)
					{
						transform.Translate(Vector3.forward * -0.5f);
					}
					if ((component.block.floor || component.block.found) && !component.tri)
					{
						transform.Translate(Vector3.right * 0.5f);
					}
					if (component.block.steps || component.block.ramp)
					{
						transform.Translate(Vector3.right * 1f);
					}
					else if (component.block.stairs && !component.tri)
					{
						transform.Rotate(Vector3.up * 90f);
						transform.Translate(Vector3.right * -0.5f);
					}
					if (component.found)
					{
						transform.Translate(Vector3.down * 0.5f);
						if (transform.position.y < num2)
						{
							num2 = transform.position.y;
						}
						if (gameObject == null)
						{
							gameObject = gameObject3;
						}
					}
					if (component.tri && !component.block.stairs && !component.block.roof)
					{
						transform.Rotate(Vector3.up * 90f);
					}
					if (component.block.roof)
					{
						if (component.tri)
						{
							transform.Translate(Vector3.forward * 0.2889f);
						}
						else
						{
							transform.Translate(Vector3.forward * 0.5f);
						}
						transform.Rotate(Vector3.up * -90f);
					}
				}
				goto IL_0bec;
			}
			Device device;
			IOEntity ioEntity;
			Vector3 wireOriginPos;
			if (entities.ioEntity != null)
			{
				device = component.device;
				if ((bool)device)
				{
					ioEntity = entities.ioEntity;
					wireOriginPos = transform.position;
					try
					{
						if (device is branch)
						{
							if (ioEntity.branchAmount != -2)
							{
								device.setValue(ioEntity.branchAmount, send: false);
							}
							goto IL_07ef;
						}
						if (device is timerDevice)
						{
							if (ioEntity.timerLength != -2f)
							{
								device.setValue(ioEntity.timerLength, send: false);
							}
							goto IL_07ef;
						}
						if (device is counter)
						{
							if (ioEntity.targetNumber != -2)
							{
								device.setValue(ioEntity.targetNumber, send: false);
							}
							goto IL_07ef;
						}
						if (device is seismic)
						{
							if (ioEntity.range != -2)
							{
								device.setValue(ioEntity.range, send: false);
							}
							goto IL_07ef;
						}
						if (device is RF_broadcaster || device is RF_receiver)
						{
							if (ioEntity.frequency != -2)
							{
								device.setValue(ioEntity.frequency, send: false);
							}
							goto IL_07ef;
						}
						if (device is doorController)
						{
							BuilderPart builderPart = list4[num];
							num++;
							if (!builderPart)
							{
								continue;
							}
							builderPart.door.doorCtrl = device as doorController;
							(device as doorController).connect(builderPart);
							Transform transform2 = (device as doorController)._door.hinge;
							if (entities.parentbone != null && entities.parentbone == "hinge_cap")
							{
								transform2 = builderPart._transform.Find("hinge_cap");
							}
							transform.position = transform2.TransformPoint(convertPos(entities.pos));
							transform.rotation = transform2.rotation * convertEulerRot(entities.rot);
							transform.Rotate(0f, 180f, 0f, Space.Self);
							wireOriginPos = component._transform.position;
							goto IL_07ef;
						}
						if (device is elevator)
						{
							if (entities.children != null && entities.children.Count > 0)
							{
								list2.Add(new InputIO(device, entities.children[0].ioEntity.oldId, 2));
							}
						}
						else if (device is waterPurifier && entities.children != null && entities.children.Count > 0)
						{
							Entities entities2 = entities.children[0];
							if (entities2.ioEntity.outputs.Count > 0)
							{
								ioEntity.outputs.Add(entities2.ioEntity.outputs[0]);
							}
							wireOriginPos = transform.TransformPoint(convertPos(entities2.pos));
						}
						goto IL_07ef;
						IL_07ef:
						if (device is autoTurret && entities.items != null)
						{
							foreach (Items item in entities.items)
							{
								int num6 = item.id;
								if (num6 != 0 && RustCopyPaste.inst.weaponsList.FindIndex((RustCopyPaste.weapon w) => w.id == num6) > 0)
								{
									device.setValue(num6, send: false);
									break;
								}
							}
						}
						goto IL_088c;
					}
					catch
					{
						goto IL_088c;
					}
				}
			}
			goto IL_09fa;
			IL_09fa:
			if ((bool)component.door)
			{
				Flags flags = entities.flags;
				if (flags != null && !flags.Open)
				{
					StartCoroutine(component.door.changeDoorMeshState(state: false, audio: false, send: false));
				}
				if (entities.children != null && entities.children.Count > 0)
				{
					root.entities.Add(entities.children[0]);
					list4.Add(component);
				}
			}
			if ((bool)component.deploy.lockEnt && entities.codeLock != null)
			{
				locks.inst.addCodelock(component, entities.codeLock.code);
			}
			if (((bool)component.door || component.deploy.frameWall || component.deploy.windowPart) && !component.deploy.frameFloor)
			{
				transform.Translate(Vector3.up * 0.0333f);
			}
			if (component.deploy.copypaste != Deploy.copyPaste.none)
			{
				if (component.deploy.copypaste == Deploy.copyPaste.origin)
				{
					Quaternion quaternion = transform.rotation * Quaternion.Inverse(component.deploy.origin.rotation);
					transform.rotation = quaternion * transform.rotation;
					transform.position += transform.position - component.deploy.origin.position;
				}
				else if (component.deploy.copypaste == Deploy.copyPaste.up90)
				{
					transform.Rotate(Vector3.up * -90f);
				}
				else if (component.deploy.copypaste == Deploy.copyPaste.flip)
				{
					transform.Rotate(Vector3.up * 180f);
				}
				else if (component.deploy.copypaste == Deploy.copyPaste.r90)
				{
					transform.Rotate(Vector3.right * 90f);
				}
			}
			goto IL_0bec;
			IL_088c:
			if (ioEntity.inputs != null)
			{
				foreach (InputRef input in ioEntity.inputs)
				{
					if (input.id > 0)
					{
						list2.Add(new InputIO(device, ioEntity.oldId));
						break;
					}
				}
			}
			if (ioEntity.outputs != null)
			{
				bool flag = false;
				int num7 = -1;
				foreach (OutputRef output2 in ioEntity.outputs)
				{
					num7++;
					if (output2.id == 0)
					{
						continue;
					}
					flag = true;
					if (num7 == device.outputTo.Length)
					{
						continue;
					}
					io io2 = device.outputTo[num7];
					int count = output2.linePoints.Count;
					if (count >= 1)
					{
						Vector3[] array = new Vector3[count];
						for (int num8 = 0; num8 < output2.linePoints.Count; num8++)
						{
							array[num8] = convertLinePoint(output2.linePoints[num8], transform, wireOriginPos, device is doorController);
						}
						list.Add(new OutputIO(io2, output2.id, output2.slot, output2.wireColour, array));
					}
				}
				if (flag && device.powerSource)
				{
					list3.Add(device);
				}
			}
			goto IL_09fa;
			IL_0bec:
			BuilderSystem.inst.PlacedSetup(component, send: false, notLoaded: false, sound: false, useCodeTog: false);
		}
		BuilderSystem.inst.checkAllConditionals(clearNeighbors: false);
		if (num2 < -0.4f)
		{
			popUp.inst.message("applying underground fix");
			Vector3 vector = new Vector3(0f, Mathf.Abs(num2 - -0.4f), 0f);
			foreach (BuilderPart bp in BuilderSystem.inst.bpList)
			{
				bp._transform.position += vector;
			}
			foreach (OutputIO item2 in list)
			{
				for (int num9 = 0; num9 < item2.points.Length; num9++)
				{
					item2.points[num9] += vector;
				}
			}
		}
		if (highY > 10000f)
		{
			popUp.inst.message("ERROR: too far from origin");
			BuilderSystem.inst.ClearScene();
			return;
		}
		CameraCtrl.parent.position = new Vector3(10f, highY + 5f, 10f);
		if (gameObject != null)
		{
			CameraCtrl.lookAt(gameObject.transform.position);
			CameraCtrl.setRotation();
		}
		GetComponent<SetLevels>().setLevels();
		if (BuilderSystem.multiplayer)
		{
			Multiplayer.sendResetCmd(BuilderSystem.inst.currentScene.buildIndex, 0uL);
			Multiplayer.inst.sendScene(sendAll: true);
		}
		foreach (OutputIO output in list)
		{
			if (output.io.dev is ioCopyPaste)
			{
				io parentOutputIO = (output.io.dev as ioCopyPaste).getParentOutputIO();
				if (!(parentOutputIO != null))
				{
					MonoBehaviour.print("IO connect error");
					continue;
				}
				output.io = parentOutputIO;
			}
			int num10 = list2.FindIndex((InputIO item) => item.id == output.id);
			if (num10 == -1)
			{
				MonoBehaviour.print(output.io.dev.name + " missing connection");
				continue;
			}
			InputIO inputIO = list2[num10];
			io io3 = null;
			if (inputIO.slotSwap > -1)
			{
				output.slot = inputIO.slotSwap;
			}
			if (inputIO.dev.inputFrom.Length <= output.slot)
			{
				continue;
			}
			io3 = inputIO.dev.inputFrom[output.slot];
			if (output.io.type == io3.type)
			{
				int color = output.color;
				if (output.io.type == 0)
				{
					color = RustCopyPaste.inst.wireColorIndexSwap(output.color, import: true);
				}
				else if (output.io.type == 1)
				{
					color = 6;
				}
				else if (output.io.type == 4)
				{
					color = RustCopyPaste.inst.pipeColorIndexSwap(output.color, import: true);
				}
				wiring.inst.wiredConnect(output.io, io3, output.points, color, powerThru: false, send: false);
			}
		}
		foreach (Device item3 in list3)
		{
			item3.newPowerThru();
		}
	}

	public Vector3 convertLinePoint(fVector3 linePoint, Transform tf, Vector3 wireOriginPos, bool doorCtrl)
	{
		Vector3 vector = new Vector3
		{
			x = linePoint.x * 0.3333f,
			y = linePoint.y * 0.3333f,
			z = linePoint.z * 0.3333f
		};
		vector += wireOriginPos;
		Vector3 vector2 = vector - wireOriginPos;
		vector2 = tf.rotation * vector2;
		if (doorCtrl)
		{
			vector2 = Quaternion.Euler(0f, 180f, 0f) * vector2;
		}
		return vector2 + wireOriginPos;
	}

	public Vector3 convertPos(sVector3 fv3)
	{
		return new Vector3
		{
			x = Convert.ToSingle(fv3.x) * 0.33333f,
			y = Convert.ToSingle(fv3.y) * 0.33333f,
			z = Convert.ToSingle(fv3.z) * 0.33333f
		};
	}

	public Quaternion convertEulerRot(sVector3 fv3)
	{
		return Quaternion.Euler(new Vector3
		{
			x = float.Parse(fv3.x),
			y = float.Parse(fv3.y),
			z = float.Parse(fv3.z)
		});
	}
}
