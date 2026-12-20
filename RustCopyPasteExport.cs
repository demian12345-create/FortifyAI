using System;
using System.Collections.Generic;
using RustCopyPasteFormat;
using UnityEngine;

public class RustCopyPasteExport : MonoBehaviour
{
	private int connectId;

	private Transform centerTransform;

	public Root GatherRoot()
	{
		float num = 100f;
		connectId = 1;
		Root root = new Root();
		if (RustCopyPaste.center == null)
		{
			Transform transform = null;
			foreach (BuilderPart bp2 in BuilderSystem.inst.bpList)
			{
				if (bp2.found)
				{
					Transform transform2 = bp2._transform;
					if (transform2.position.y < num)
					{
						num = transform2.position.y;
						transform = transform2;
					}
				}
			}
			if (transform != null)
			{
				RustCopyPaste.inst.SetCenter(transform.position);
			}
			else
			{
				RustCopyPaste.inst.SetCenter(BuilderSystem.inst.bpList[0].transform.position);
			}
			popUp.inst.message("random center created, use Set Center");
		}
		centerTransform = RustCopyPaste.center.transform;
		num = centerTransform.position.y;
		Default obj = new Default();
		sVector3 sVector4 = new sVector3();
		sVector4.x = "0";
		sVector4.z = "0";
		sVector4.z = "0";
		sVector4.y = num.ToString();
		obj.position = sVector4;
		root.Default = obj;
		int num2 = -1;
		string text = "";
		for (int i = 0; i < BuilderSystem.inst.bpList.Count; i++)
		{
			BuilderPart bp = BuilderSystem.inst.bpList[i];
			Transform transform3 = bp._transform;
			Entities entities = new Entities();
			sVector3 sVector5 = new sVector3();
			sVector3 sVector6 = new sVector3();
			CodeLock codeLock = new CodeLock();
			if (num2 != bp.id)
			{
				num2 = bp.id;
				int num3 = RustCopyPaste.partList.FindIndex((RustCopyPaste.PartList item) => item.Fname == bp.name);
				text = ((num3 <= -1) ? "" : (RustCopyPaste.partList[num3].Path + RustCopyPaste.partList[num3].Name + ".prefab"));
			}
			if (text.Length < 1)
			{
				continue;
			}
			entities.prefabname = text;
			entities.grade = bp.tier;
			Vector3 position = transform3.position;
			Quaternion rotation = transform3.rotation;
			if ((bool)bp.block)
			{
				if (bp.tier == 1)
				{
					entities.skinid = RustCopyPaste.inst.woodSkinId;
				}
				else if (bp.tier == 2)
				{
					entities.skinid = RustCopyPaste.inst.stoneSkinId;
				}
				else if (bp.tier == 3)
				{
					entities.skinid = RustCopyPaste.inst.metalSkinId;
					if (entities.skinid == 10221)
					{
						entities.customColour = RustCopyPaste.inst.containerColorId;
					}
				}
				else if (bp.tier == 4)
				{
					entities.skinid = RustCopyPaste.inst.armorSkinId;
				}
				if ((bool)bp.block.wallpaper)
				{
					if (bp.block.wallpaper.matId1 != -1)
					{
						entities.wallpaperID = wallpaperPanel.rustWallpaperIds[bp.block.wallpaper.matId1];
					}
					if (bp.block.wallpaper.matId2 != -1)
					{
						entities.wallpaperID2 = wallpaperPanel.rustWallpaperIds[bp.block.wallpaper.matId2];
					}
				}
				if ((bool)bp.origin && !bp.found)
				{
					transform3.Translate(bp.origin.position - transform3.position, Space.World);
					transform3.rotation = bp.origin.rotation;
				}
				else
				{
					if (!bp.block.stairs)
					{
						transform3.Translate(Vector3.up * -0.0333f);
					}
					if (bp.block.pillar)
					{
						transform3.Translate(Vector3.forward * 0.5f);
					}
					if (bp.block.steps || bp.block.ramp)
					{
						transform3.Translate(Vector3.right * -1f);
					}
					else if (bp.block.stairs && !bp.tri)
					{
						transform3.Translate(Vector3.right * 0.5f);
						transform3.Rotate(Vector3.up * -90f);
					}
					if ((bp.block.floor || bp.block.found) && !bp.tri)
					{
						transform3.Translate(Vector3.right * -0.5f);
					}
					if (bp.block.found)
					{
						transform3.Translate(Vector3.up * 0.5f);
					}
					if (bp.tri && !bp.block.stairs && !bp.block.roof)
					{
						transform3.Rotate(Vector3.up * -90f);
					}
					if (bp.block.roof)
					{
						transform3.Rotate(Vector3.up * 90f);
						if (bp.tri)
						{
							transform3.Translate(Vector3.forward * -0.2889f);
						}
						else
						{
							transform3.Translate(Vector3.forward * -0.5f);
						}
					}
				}
			}
			else
			{
				entities.items = new List<Items>();
				if ((bool)bp.deploy.lockEnt)
				{
					string code = bp.deploy.lockEnt.code;
					if (code != "")
					{
						if (code.Length == 4)
						{
							codeLock.code = code;
						}
						else
						{
							codeLock.code = "";
						}
						codeLock.prefabname = "assets/prefabs/locks/keypad/lock.code.prefab";
						entities.codeLock = codeLock;
					}
				}
				if ((bool)bp.door || bp.deploy.frameWall || bp.deploy.windowPart)
				{
					if ((bool)bp.door)
					{
						Flags flags = new Flags();
						flags.Open = bp.door.open;
						entities.flags = flags;
						if ((bool)bp.door.doorCtrl)
						{
							entities.children = new List<Entities>();
							entities.children.Add(includeChildEntity(bp.door.doorCtrl.owner));
						}
					}
					if (!bp.deploy.frameFloor)
					{
						transform3.Translate(Vector3.up * -0.0333f);
					}
				}
				if (bp.deploy.copypaste != Deploy.copyPaste.none)
				{
					if (bp.deploy.copypaste == Deploy.copyPaste.up90)
					{
						transform3.Rotate(Vector3.up * 90f);
					}
					else if (bp.deploy.copypaste == Deploy.copyPaste.flip)
					{
						transform3.Rotate(Vector3.up * 180f);
					}
					else if (bp.deploy.copypaste == Deploy.copyPaste.r90)
					{
						transform3.Rotate(Vector3.right * -90f);
					}
					else if (bp.deploy.copypaste == Deploy.copyPaste.origin)
					{
						transform3.Translate(bp.deploy.origin.position - transform3.position, Space.World);
						transform3.rotation = bp.deploy.origin.rotation;
					}
				}
			}
			Vector3 eulerAngles = transform3.eulerAngles;
			Vector3 vector = centerTransform.InverseTransformPoint(transform3.position);
			sVector5.x = (vector.x * 3f).ToString();
			sVector5.y = ((vector.y - 0.5f) * 3f).ToString();
			sVector5.z = (vector.z * 3f).ToString();
			entities.pos = sVector5;
			sVector6.x = (eulerAngles.x * (MathF.PI / 180f)).ToString();
			sVector6.y = (eulerAngles.y * (MathF.PI / 180f)).ToString();
			sVector6.z = (eulerAngles.z * (MathF.PI / 180f)).ToString();
			entities.rot = sVector6;
			if ((bool)bp.device)
			{
				if (bp.device is doorController)
				{
					continue;
				}
				entities.ioEntity = getIOEntityData(bp, entities);
			}
			root.entities.Add(entities);
			transform3.position = position;
			transform3.rotation = rotation;
		}
		return root;
	}

	private IOEntity getIOEntityData(BuilderPart bp, Entities struc)
	{
		IOEntity iOEntity = new IOEntity();
		Device device = bp.device;
		if (device.id == 0)
		{
			device.id = connectId;
			connectId++;
		}
		iOEntity.oldId = device.id;
		if (device is timerDevice)
		{
			iOEntity.timerLength = (device as timerDevice).time;
		}
		else if (device is branch)
		{
			iOEntity.branchAmount = device.value;
		}
		else if (device is counter)
		{
			if (device.value > 0)
			{
				iOEntity.targetNumber = device.value;
			}
		}
		else if (device is seismic)
		{
			if (device.value != 30)
			{
				iOEntity.range = device.value;
			}
		}
		else if (device is RF_broadcaster || device is RF_receiver)
		{
			iOEntity.frequency = device.value;
		}
		if (device is autoTurret && device.value != 0)
		{
			Items weapon = new Items();
			weapon.id = device.value;
			struc.items.Add(weapon);
			int index = RustCopyPaste.inst.weaponsList.FindIndex((RustCopyPaste.weapon w) => w.id == weapon.id);
			int ammo = RustCopyPaste.inst.weaponsList[index].ammo;
			if (ammo > -1)
			{
				Items items = new Items();
				items.id = RustCopyPaste.inst.ammoList[ammo];
				items.amount = 256;
				items.position = 1;
				struc.items.Add(items);
			}
		}
		else if (device is elevator)
		{
			struc.Floor = (device as elevator).getStackPostion();
			if ((device as elevator).top)
			{
				Flags flags = new Flags();
				flags.Reserved1 = true;
				struc.flags = flags;
			}
		}
		for (int num = 0; num < device.outputTo.Length; num++)
		{
			io io2 = device.outputTo[num];
			OutputRef outputRef = new OutputRef();
			outputRef.type = io2.type;
			if ((bool)io2.connectedTo)
			{
				outputRef.slot = io2.connectedTo.index;
				if (outputRef.slot == -1)
				{
					outputRef.slot = 0;
				}
				if (outputRef.slot == 2 && io2.connectedTo.dev is elevator)
				{
					outputRef.slot = 0;
					if (io2.connectedTo.id == 0)
					{
						io2.connectedTo.id = connectId;
						connectId++;
					}
					outputRef.id = io2.connectedTo.id;
				}
				else
				{
					if (io2.connectedTo.dev.id == 0)
					{
						io2.connectedTo.dev.id = connectId;
						connectId++;
					}
					outputRef.id = io2.connectedTo.dev.id;
				}
				if (io2.wire != null)
				{
					if (outputRef.type == 0)
					{
						outputRef.wireColour = RustCopyPaste.inst.wireColorIndexSwap(io2.wire.colorIndex, import: false);
					}
					else if (outputRef.type == 4)
					{
						outputRef.wireColour = RustCopyPaste.inst.pipeColorIndexSwap(io2.wire.colorIndex, import: false);
					}
					LineRenderer lr = io2.wire.lr;
					Vector3[] array = new Vector3[lr.positionCount];
					lr.GetPositions(array);
					Transform storage = bp._transform;
					if (device is waterPurifier)
					{
						storage = (device as waterPurifier).storage;
					}
					Vector3[] array2 = array;
					foreach (Vector3 position in array2)
					{
						Vector3 vector = storage.InverseTransformPoint(position);
						vector.x *= 3f;
						vector.y *= 3f;
						vector.z *= 3f;
						Vector3 vector2 = vector - centerTransform.position;
						vector2 = centerTransform.rotation * vector2;
						if (device is doorController)
						{
							vector2 = Quaternion.Euler(0f, 180f, 0f) * vector2;
						}
						vector = vector2 + centerTransform.position;
						fVector3 fVector4 = new fVector3();
						fVector4.x = vector.x;
						fVector4.y = vector.y;
						fVector4.z = vector.z;
						outputRef.linePoints.Add(fVector4);
					}
				}
			}
			else
			{
				outputRef.id = 0;
				outputRef.slot = 0;
			}
			if (io2.dev is waterPurifier)
			{
				struc.children = new List<Entities>();
				if ((io2.dev as waterPurifier).poweredType)
				{
					struc.children.Add(includeChildEntity(io2, null, outputRef, "assets/prefabs/deployable/playerioents/poweredwaterpurifier/poweredwaterpurifier.storage.prefab"));
				}
				else
				{
					struc.children.Add(includeChildEntity(io2, null, outputRef, "assets/prefabs/deployable/waterpurifier/waterstorage.prefab"));
				}
			}
			else
			{
				iOEntity.outputs.Add(outputRef);
			}
		}
		bool flag = device is elevator;
		for (int num3 = 0; num3 < device.inputFrom.Length; num3++)
		{
			io io3 = device.inputFrom[num3];
			InputRef inputRef = new InputRef();
			inputRef.type = io3.type;
			if (io3.connectedTo != null)
			{
				if (io3.connectedTo.dev is waterPurifier)
				{
					if (io3.connectedTo.dev.id == 0)
					{
						io3.connectedTo.id = connectId;
						connectId++;
					}
					inputRef.id = io3.connectedTo.id;
				}
				else
				{
					if (io3.connectedTo.dev.id == 0)
					{
						io3.connectedTo.dev.id = connectId;
						connectId++;
					}
					inputRef.id = io3.connectedTo.dev.id;
				}
				inputRef.slot = io3.index;
				if (inputRef.slot == -1)
				{
					inputRef.slot = 0;
				}
			}
			else
			{
				inputRef.id = 0;
				inputRef.slot = 0;
			}
			if ((num3 == 2) & flag)
			{
				if ((device as elevator).top)
				{
					struc.children = new List<Entities>();
					struc.children.Add(includeChildEntity(io3, inputRef, null, "assets/prefabs/deployable/elevator/elevatorioentity.prefab"));
				}
			}
			else
			{
				iOEntity.inputs.Add(inputRef);
			}
		}
		return iOEntity;
	}

	private Entities includeChildEntity(io io, InputRef input, OutputRef output, string prefabName)
	{
		Entities entities = new Entities();
		entities.prefabname = prefabName;
		if (input != null)
		{
			IOEntity iOEntity = new IOEntity();
			if (io.id == 0)
			{
				io.id = connectId;
				connectId++;
			}
			iOEntity.oldId = io.id;
			iOEntity.inputs.Add(input);
			entities.ioEntity = iOEntity;
		}
		if (output != null)
		{
			IOEntity iOEntity2 = new IOEntity();
			if (io.id == 0)
			{
				io.id = connectId;
				connectId++;
			}
			iOEntity2.oldId = io.id;
			iOEntity2.outputs.Add(output);
			entities.ioEntity = iOEntity2;
		}
		Vector3 vector = io.transform.localPosition * 3f;
		if (io.dev is waterPurifier)
		{
			vector = (io.dev as waterPurifier).storage.localPosition * 3f;
		}
		sVector3 sVector4 = new sVector3();
		sVector4.x = vector.x.ToString();
		sVector4.y = vector.y.ToString();
		sVector4.z = vector.z.ToString();
		entities.pos = sVector4;
		entities.rot = new sVector3
		{
			x = "0",
			y = "0",
			z = "0"
		};
		return entities;
	}

	private Entities includeChildEntity(BuilderPart bp)
	{
		Entities entities = new Entities();
		int num = RustCopyPaste.partList.FindIndex((RustCopyPaste.PartList item) => item.Fname == bp.name);
		if (num > -1)
		{
			entities.prefabname = RustCopyPaste.partList[num].Path + RustCopyPaste.partList[num].Name + ".prefab";
			sVector3 sVector4 = new sVector3();
			Vector3 vector = bp._transform.localPosition * 3f;
			Vector3 vector2 = bp._transform.localEulerAngles;
			if ((bool)bp.device)
			{
				entities.ioEntity = getIOEntityData(bp, entities);
				if (bp.device is doorController)
				{
					door door2 = (bp.device as doorController)._door;
					if (!door2)
					{
						return null;
					}
					Transform transform = door2.hinge;
					if (door2.hingeName.Length > 1)
					{
						entities.parentbone = door2.hingeName;
					}
					else
					{
						entities.parentbone = door2.hinge.name;
					}
					if (door2.hingeCap && Vector3.Angle(bp._transform.forward, Vector3.down) < 1f)
					{
						transform = door2.transform.Find("hinge_cap");
						entities.parentbone = "hinge_cap";
					}
					vector = transform.InverseTransformPoint(bp._transform.position) * 3f;
					vector2 = (Quaternion.Inverse(transform.rotation) * (bp._transform.rotation * Quaternion.Euler(0f, 180f, 0f))).eulerAngles;
				}
			}
			sVector4.x = vector.x.ToString();
			sVector4.y = vector.y.ToString();
			sVector4.z = vector.z.ToString();
			entities.pos = sVector4;
			sVector3 sVector5 = new sVector3();
			sVector5.x = vector2.x.ToString();
			sVector5.y = vector2.y.ToString();
			sVector5.z = vector2.z.ToString();
			entities.rot = sVector5;
			return entities;
		}
		return null;
	}

	private Entities includeEntity(Entities refStruct, string prefabName)
	{
		return new Entities
		{
			prefabname = prefabName,
			pos = refStruct.pos,
			rot = refStruct.rot
		};
	}
}
