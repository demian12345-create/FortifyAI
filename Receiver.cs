using System.Collections.Generic;
using Steamworks;
using UnityEngine;

public class Receiver : MonoBehaviour
{
	private BuilderSystem cs;

	public GameObject playerPrefab;

	public List<OtherPlayer> players = new List<OtherPlayer>();

	public List<Material> partColors = new List<Material>();

	public GameObject invitePanel;

	private void Awake()
	{
		cs = BuilderSystem.inst;
	}

	private void Update()
	{
		uint pcubMsgSize;
		while (SteamNetworking.IsP2PPacketAvailable(out pcubMsgSize))
		{
			readPacket(pcubMsgSize);
		}
	}

	public void playerSpawn(CSteamID steamid)
	{
		if (getPlayerIndex(steamid) <= -1)
		{
			OtherPlayer component = Object.Instantiate(playerPrefab, Vector3.zero, Quaternion.identity).GetComponent<OtherPlayer>();
			component.playerSetup(steamid);
			players.Add(component);
		}
	}

	public void playerDestroy(CSteamID id)
	{
		int playerIndex = getPlayerIndex(id);
		if (playerIndex > -1)
		{
			players[playerIndex].DestroyPlayer();
			players[playerIndex].nameText.enabled = false;
			players.RemoveAt(playerIndex);
		}
	}

	public void playerDestroyAll()
	{
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i] != null)
			{
				players[i].DestroyPlayer();
			}
		}
		players.Clear();
	}

	public int getPlayerIndex(CSteamID id)
	{
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i] != null && players[i].steamid == id)
			{
				return i;
			}
		}
		return -1;
	}

	private BuilderPart getSyncObject(int index)
	{
		return Multiplayer.syncObjList[index];
	}

	private void readPacket(uint size)
	{
		byte[] array = new byte[size];
		if (!SteamNetworking.ReadP2PPacket(array, size, out var _, out var _))
		{
			return;
		}
		Packet.packetBytes = null;
		Packet.ReadPacket(array);
		switch (Packet.ReadByte())
		{
		case 1:
			popUp.inst.message("scene reseting");
			cs.ClearScene();
			cs.SceneLoader(Packet.ReadInt(), null);
			if (CameraCtrl.inst.mode != CameraCtrl.Mode.mount)
			{
				CameraCtrl.resetTransform();
			}
			BuilderSystem.disableInput = false;
			break;
		case 2:
		{
			int num8 = Packet.ReadByte();
			if (num8 < players.Count && !(players[num8] == null))
			{
				players[num8].newPos = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
				players[num8].newRot = Quaternion.Euler(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
				players[num8].headTiltX = Packet.ReadFloat();
			}
			break;
		}
		case 3:
		{
			GameObject gameObject = MGMT.inst.prefabList[Packet.ReadInt()];
			Vector3 position = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
			Vector3 euler = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
			BuilderPart component = Object.Instantiate(gameObject, position, Quaternion.Euler(euler)).GetComponent<BuilderPart>();
			component.name = gameObject.name;
			component.level = Packet.ReadFloat();
			component.stage = Packet.ReadByte();
			if ((bool)component.block)
			{
				component.tier = Packet.ReadByte();
				int num4 = Packet.ReadInt();
				if (num4 > -2)
				{
					int num5 = Packet.ReadInt();
					if (num4 > -1 || num5 > -1)
					{
						component.block.addWallpaper(num4, num5, sym: false, send: false);
					}
				}
			}
			else
			{
				if (component.device != null && component.device.usesValue)
				{
					component.device.value = Packet.ReadInt();
				}
				if ((bool)component.door && Packet.ReadInt() == 1)
				{
					StartCoroutine(component.door.changeDoorMeshState(state: false, audio: false, send: false));
				}
			}
			cs.PlacedSetup(component, send: false, notLoaded: true, sound: false, useCodeTog: false);
			break;
		}
		case 4:
		{
			BuilderPart syncObject8 = getSyncObject(Packet.ReadInt());
			if ((bool)syncObject8.block)
			{
				syncObject8.block.destroyed = true;
				syncObject8.block.UpdateNeighborLinks(removed: true);
			}
			Multiplayer.syncObjList.Remove(syncObject8);
			cs.destroyPart(syncObject8, Packet.ReadInt() == 1, receive: true);
			break;
		}
		case 5:
		{
			BuilderPart syncObject6 = getSyncObject(Packet.ReadInt());
			if ((bool)syncObject6.block)
			{
				syncObject6.block.changeTier(Packet.ReadInt(), received: true);
			}
			break;
		}
		case 6:
			SteamMatchmaking.SetLobbyMemberData((CSteamID)Multiplayer.inst.lobbyID, "colorIndex", Packet.ReadInt().ToString());
			break;
		case 7:
		{
			BuilderPart syncObject5 = getSyncObject(Packet.ReadInt());
			if (syncObject5.center != null)
			{
				syncObject5._transform.RotateAround(syncObject5.center.position, Vector3.up, Packet.ReadFloat());
			}
			else
			{
				syncObject5._transform.Rotate(Vector3.up, Packet.ReadFloat());
			}
			if ((bool)syncObject5.block)
			{
				syncObject5.block.UpdateNeighborLinks(removed: false);
			}
			break;
		}
		case 9:
		{
			BuilderPart syncObject4 = getSyncObject(Packet.ReadInt());
			int stage = Packet.ReadInt();
			syncObject4.stage = stage;
			syncObject4.SetMaterial();
			break;
		}
		case 10:
		{
			BuilderPart syncObject2 = getSyncObject(Packet.ReadInt());
			syncObject2._transform.position = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
			syncObject2._transform.rotation = Quaternion.Euler(new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat()));
			syncObject2.level = Packet.ReadFloat();
			if ((bool)syncObject2.block)
			{
				syncObject2.block.UpdateNeighborLinks(removed: false);
			}
			break;
		}
		case 11:
		{
			int num9 = Packet.ReadInt();
			if (num9 < players.Count)
			{
				Object.Destroy(players[num9].part.gameObject);
				BuilderPart component2 = Object.Instantiate(MGMT.inst.prefabList[Packet.ReadInt()], new Vector3(0f, -1000f, 0f), Quaternion.identity).GetComponent<BuilderPart>();
				component2.rend[0].sharedMaterial = partColors[num9];
				players[num9].part = component2._transform;
			}
			break;
		}
		case 12:
		{
			int num7 = Packet.ReadByte();
			if (num7 < players.Count)
			{
				players[num7].part.position = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
				players[num7].part.rotation = Quaternion.Euler(new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat()));
			}
			break;
		}
		case 13:
		{
			Vector3 pos = new Vector3(Packet.ReadFloat(), Packet.ReadFloat(), Packet.ReadFloat());
			AudioPlayer.inst.playAtPoint(pos, Packet.ReadByte());
			break;
		}
		case 14:
		{
			BuilderPart syncObject3 = getSyncObject(Packet.ReadInt());
			if (!syncObject3.device)
			{
				return;
			}
			io outputIO = syncObject3.device.outputTo[Packet.ReadByte()];
			syncObject3 = getSyncObject(Packet.ReadInt());
			if (!syncObject3.device)
			{
				return;
			}
			io inputIO = syncObject3.device.inputFrom[Packet.ReadByte()];
			int num3 = Packet.ReadByte();
			Vector3[] array2 = new Vector3[num3];
			for (int i = 0; i < num3; i++)
			{
				array2[i].x = Packet.ReadFloat();
				array2[i].y = Packet.ReadFloat();
				array2[i].z = Packet.ReadFloat();
			}
			if (Packet.ReadByte() == 1)
			{
				wiring.inst.wiredConnect(outputIO, inputIO, array2, 0, powerThru: true, send: false);
				AudioPlayer.inst.playAtPoint(array2[0], 2);
			}
			else
			{
				wiring.inst.wiredConnect(outputIO, inputIO, array2, 0, powerThru: false, send: false);
			}
			break;
		}
		case 15:
		{
			BuilderPart syncObject10 = getSyncObject(Packet.ReadInt());
			if (!(syncObject10 == null))
			{
				syncObject10._transform.GetChild(Packet.ReadByte()).GetComponent<io>().sendDisconnect(destroyed: false);
			}
			break;
		}
		case 16:
		{
			BuilderPart syncObject9 = getSyncObject(Packet.ReadInt());
			if (syncObject9 != null && (bool)syncObject9.device)
			{
				float num6 = Packet.ReadFloat();
				if (syncObject9.device is timerDevice)
				{
					syncObject9.device.setValue(num6, send: false);
				}
				else
				{
					syncObject9.device.setValue((int)num6, send: false);
				}
			}
			break;
		}
		case 17:
			foreach (wire wire in BuilderSystem.wireList)
			{
				if (wire.output.dev.powerSource)
				{
					wire.output.dev.newPowerThru();
				}
			}
			break;
		case 18:
		{
			BuilderPart syncObject7 = getSyncObject(Packet.ReadInt());
			if (!(syncObject7 == null) && (bool)syncObject7.door)
			{
				bool state = false;
				if (Packet.ReadByte() == 1)
				{
					state = true;
				}
				StartCoroutine(syncObject7.door.changeDoorMeshState(state, audio: true, send: false));
			}
			break;
		}
		case 19:
		{
			BuilderPart syncObject = getSyncObject(Packet.ReadInt());
			if (!(syncObject == null) && (bool)syncObject.block)
			{
				int num = Packet.ReadInt();
				int num2 = Packet.ReadInt();
				if (num > -1 || num2 > -1)
				{
					syncObject.block.addWallpaper(num, num2, sym: false, send: false);
				}
				else
				{
					syncObject.block.removeWallpaper(-1, -1, sym: false, send: false);
				}
			}
			break;
		}
		}
		Packet.packetBytes = null;
	}
}
