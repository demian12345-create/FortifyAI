using UnityEngine;

public class block : MonoBehaviour
{
	public enum WallType
	{
		none,
		full,
		doorway,
		window,
		half,
		low,
		frame
	}

	public class UpdateSurroundingsQueue : ObjectWorkQueue<block>
	{
		protected override void RunJob(block block)
		{
			if (!(block == null) && !block.destroyed)
			{
				block.GetNeighborLinks(updateNeighbors: false, clear: false);
				if ((bool)block.conditional)
				{
					block.conditional.RunCheck();
				}
			}
		}
	}

	public BuilderPart owner;

	public ConditionalCheck conditional;

	public Vector4 bounds;

	public Vector3 boundsCenter;

	public bool placing;

	public bool destroyed;

	public int tier;

	public bool continuous;

	public bool convexCol;

	public StabilityEntity stabilityEntity;

	public socket[] sockets;

	public Transform[] edgeCols;

	public GameObject[] baseCols;

	public Transform[] proximities;

	public Transform[] terrainChecks;

	public Transform frameCol;

	public Wallpaper wallpaper;

	public bool tri;

	public bool halfHeight;

	public WallType wallType;

	public bool roof;

	public bool found;

	public bool stairs;

	public bool spiral;

	public bool steps;

	public bool ramp;

	public bool floor;

	public bool frame;

	public bool pillar;

	public Transform snapPoint;

	public static UpdateSurroundingsQueue updateSurroundingsQueue;

	public bool wall => wallType != WallType.none;

	static block()
	{
		updateSurroundingsQueue = new UpdateSurroundingsQueue();
	}

	public void setColliderLayer(int edgeLayerId, int baseLayerId, int frameLayerId)
	{
		if (ramp)
		{
			edgeCols[0].gameObject.layer = baseLayerId;
			return;
		}
		if ((bool)frameCol)
		{
			frameCol.gameObject.layer = frameLayerId;
		}
		Transform[] array = edgeCols;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = edgeLayerId;
		}
		GameObject[] array2 = baseCols;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].layer = baseLayerId;
		}
	}

	public void getColliderLayer(int mode)
	{
		int edgeLayerId = 2;
		if (mode == 0)
		{
			edgeLayerId = 16;
		}
		int baseLayerId = 2;
		if (mode == 2)
		{
			baseLayerId = 16;
		}
		int frameLayerId = 2;
		if (mode == 3)
		{
			frameLayerId = 16;
		}
		if (mode == 4)
		{
			edgeLayerId = 16;
			baseLayerId = 16;
		}
		setColliderLayer(edgeLayerId, baseLayerId, frameLayerId);
	}

	public void colliderToggle(int mode)
	{
		bool flag = true;
		if (mode == 1 || mode == 2 || mode == 4)
		{
			flag = false;
		}
		Transform[] array = edgeCols;
		foreach (Transform obj in array)
		{
			obj.GetComponent<Collider>().enabled = flag;
			obj.gameObject.layer = 16;
		}
		if (mode == 4)
		{
			flag = true;
		}
		if ((bool)frameCol)
		{
			frameCol.GetComponent<Collider>().enabled = flag;
			frameCol.gameObject.layer = 16;
		}
		if (mode == 3 || mode == 4)
		{
			flag = false;
		}
		GameObject[] array2 = baseCols;
		foreach (GameObject obj2 in array2)
		{
			obj2.GetComponent<Collider>().enabled = flag;
			obj2.layer = 16;
		}
	}

	public void GetNeighborLinks(bool updateNeighbors, bool clear)
	{
		if (sockets.Length == 0)
		{
			return;
		}
		if (clear)
		{
			ClearNeighborLinks();
		}
		float w = bounds.w;
		int num = tools.blockNeighborCheck(getBoundsCenter(), w);
		for (int i = 0; i < num; i++)
		{
			block component = tools.hit[i].transform.root.GetComponent<block>();
			if ((bool)component && !(component == this) && !component.placing)
			{
				LinkSockets(component);
				if (updateNeighbors)
				{
					updateSurroundingsQueue.Add(component);
				}
			}
		}
	}

	private void LinkSockets(block other)
	{
		if (other.sockets.Length == 0)
		{
			return;
		}
		for (int i = 0; i < sockets.Length; i++)
		{
			socket socket2 = sockets[i];
			Vector3 position = socket2._transform.position;
			for (int j = 0; j < other.sockets.Length; j++)
			{
				socket socket3 = other.sockets[j];
				if (socket2.connectCheck(socket3, position))
				{
					if (!socket2.connections.Contains(socket3))
					{
						socket2.connections.Add(socket3);
					}
					if (!socket3.connections.Contains(socket2))
					{
						socket3.connections.Add(socket2);
					}
					break;
				}
			}
		}
	}

	public void UpdateNeighborLinks(bool removed)
	{
		if (sockets.Length == 0)
		{
			return;
		}
		for (int i = 0; i < sockets.Length; i++)
		{
			socket socket2 = sockets[i];
			for (int num = socket2.connections.Count - 1; num >= 0; num--)
			{
				socket socket3 = socket2.connections[num];
				if (!(socket3 == null) && !socket3.owner.destroyed)
				{
					socket3.connections.Remove(socket2);
					updateSurroundingsQueue.Add(socket3.owner);
					if (removed)
					{
						StabilityEntity stabilityEntity = socket3.owner.stabilityEntity;
						if (stabilityEntity.cachedDistanceFromGround >= this.stabilityEntity.cachedDistanceFromGround)
						{
							stabilityEntity.UpdateStability();
						}
					}
				}
			}
		}
		if (!removed)
		{
			ClearNeighborLinks();
			updateSurroundingsQueue.Add(this);
		}
	}

	public void UpdateNeighborState()
	{
		if (sockets.Length == 0)
		{
			return;
		}
		for (int i = 0; i < sockets.Length; i++)
		{
			socket socket2 = sockets[i];
			for (int j = 0; j < socket2.connections.Count; j++)
			{
				socket socket3 = socket2.connections[j];
				if (socket3 != null)
				{
					updateSurroundingsQueue.Add(socket3.owner);
				}
			}
		}
	}

	public socket GetSocketNamed(string named)
	{
		for (int i = 0; i < sockets.Length; i++)
		{
			if (sockets[i].name == named)
			{
				return sockets[i];
			}
		}
		return null;
	}

	public void ClearNeighborLinks()
	{
		for (int i = 0; i < sockets.Length; i++)
		{
			sockets[i].connections.Clear();
		}
	}

	public bool checkForPipes()
	{
		if (placeOptions.allowOverlap)
		{
			return false;
		}
		if (frame || roof)
		{
			return false;
		}
		Bounds bounds = owner.GetComponent<MeshFilter>().sharedMesh.bounds;
		Collider[] array = Physics.OverlapBox(owner._transform.position, bounds.size / 2f, owner._transform.rotation, 4, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].CompareTag("pipeCollider"))
			{
				return true;
			}
		}
		return false;
	}

	[ContextMenu("update socket list")]
	private void UpdateSocketList()
	{
		socket[] componentsInChildren = GetComponentsInChildren<socket>(includeInactive: true);
		sockets = componentsInChildren;
	}

	public bool OpenEdgeCheck()
	{
		if (found)
		{
			GameObject[] array = baseCols;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].activeSelf)
				{
					return true;
				}
			}
			return false;
		}
		for (int j = 0; j < sockets.Length; j++)
		{
			socket socket2 = sockets[j];
			if (socket2.partType != socket.Part.floor)
			{
				continue;
			}
			foreach (socket connection in socket2.connections)
			{
				if (connection != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Transform getClosestEdgeCol(Vector3 hitPos)
	{
		int num = 0;
		float num2 = 100f;
		for (int i = 0; i < edgeCols.Length; i++)
		{
			float magnitude = (edgeCols[i].position - hitPos).magnitude;
			if (magnitude < num2)
			{
				num2 = magnitude;
				num = i;
			}
		}
		return edgeCols[num];
	}

	public bool heightCheck()
	{
		if (placeOptions.ignoreRules)
		{
			return false;
		}
		RaycastHit hitInfo;
		if (found)
		{
			for (int i = 0; i < terrainChecks.Length; i++)
			{
				Vector3 position = terrainChecks[i].position;
				if (i == 0)
				{
					if (!Physics.Raycast(position, Vector3.down, 1f, 256))
					{
						return true;
					}
					continue;
				}
				if (!Physics.Raycast(new Ray(position + Vector3.up * 100f, Vector3.down), 100f, 256))
				{
					return true;
				}
				if (Physics.Raycast(position + Vector3.up * 1f, Vector3.down, out hitInfo, 100f, 256) && hitInfo.distance > 1f)
				{
					return true;
				}
			}
			return false;
		}
		if (ramp)
		{
			if (rampCenterCheck())
			{
				return false;
			}
			for (int j = 0; j < terrainChecks.Length; j++)
			{
				Vector3 position2 = terrainChecks[j].position;
				if (!Physics.Raycast(new Ray(position2 + Vector3.up * 100f, Vector3.down), 100f, 256))
				{
					return true;
				}
				if (Physics.Raycast(position2 + Vector3.up * 1f, Vector3.down, out hitInfo, 100f, 256) && hitInfo.distance > 1f)
				{
					return true;
				}
			}
		}
		else if (Physics.Raycast(owner._transform.GetChild(0).position, Vector3.down, out hitInfo, 50f) && hitInfo.distance > 0.07f)
		{
			return true;
		}
		return false;
	}

	public bool rampCenterCheck()
	{
		if (Physics.Raycast(owner.center.position, Vector3.down, out var hitInfo, 0.51f, 16384))
		{
			MonoBehaviour.print("hit");
			if (hitInfo.transform.CompareTag("block"))
			{
				BuilderPart component = hitInfo.transform.GetComponent<BuilderPart>();
				if (!component.tri && (component.block.found || component.block.floor))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void changeTier(int newTier, bool received)
	{
		tier = newTier;
		if (found || ramp)
		{
			conditional.setMesh();
		}
		if (roof)
		{
			UpdateNeighborLinks(removed: false);
		}
		if (!owner.selected)
		{
			owner.SetMaterial();
		}
		if (!received && BuilderSystem.multiplayer)
		{
			Multiplayer.tierSend(owner);
		}
	}

	public Vector3 getBoundsCenter()
	{
		return owner._transform.TransformPoint(new Vector3(bounds.x, bounds.y, bounds.z));
	}

	public void addWallpaper(int id1, int id2, bool sym, bool send)
	{
		if (id1 == -1 && id2 == -1)
		{
			return;
		}
		if (!wallpaper)
		{
			int num = 0;
			if (wall)
			{
				if (wallType == WallType.frame)
				{
					return;
				}
				if (wallType != WallType.full)
				{
					if (wallType == WallType.doorway)
					{
						num = 1;
					}
					else if (wallType == WallType.window)
					{
						num = 2;
					}
					else if (wallType == WallType.half)
					{
						num = 3;
					}
					else if (wallType == WallType.low)
					{
						num = 4;
					}
				}
			}
			else if (floor)
			{
				if (frame)
				{
					return;
				}
				num = ((!tri) ? 5 : 6);
			}
			else if (found)
			{
				num = ((!tri) ? 8 : 7);
			}
			Transform transform = owner._transform;
			wallpaper = Object.Instantiate(MGMT.inst.wallpaper[num], transform.position, transform.rotation, transform).GetComponent<Wallpaper>();
		}
		if (sym && (bool)owner.sg && Symmetry.inst.isOn)
		{
			owner.sg.groupAddWallpaper(id1, id2);
		}
		if (send && BuilderSystem.multiplayer)
		{
			Sender.sendWallpaperChange(owner, id1, id2);
		}
		wallpaper.setup(this, id1, id2);
	}

	public void removeWallpaper(int id1, int id2, bool sym, bool send)
	{
		if ((bool)wallpaper)
		{
			if (sym && (bool)owner.sg && Symmetry.inst.isOn)
			{
				owner.sg.groupRemoveWallpaper(id1, id2);
			}
			if (send && BuilderSystem.multiplayer)
			{
				Sender.sendWallpaperChange(owner, id1, id2);
			}
			if (id1 > -1 || id2 > -1)
			{
				wallpaper.setup(this, id1, id2);
			}
			else
			{
				Object.Destroy(wallpaper.gameObject);
			}
		}
	}

	public int getWallpaperId1()
	{
		if (!wallpaper)
		{
			return -1;
		}
		return wallpaper.matId1;
	}

	public int getWallpaperId2()
	{
		if (!wallpaper)
		{
			return -1;
		}
		return wallpaper.matId2;
	}

	public bool rayPlaceSnapCheck(string placingName)
	{
		if (!snapPoint)
		{
			return false;
		}
		if (tri)
		{
			if (placingName == "planter_triangle" || placingName == "railroad_planter_triangle")
			{
				return true;
			}
		}
		else
		{
			switch (placingName)
			{
			case "planter":
			case "railroad_planter":
				return true;
			case "chicken_coop":
				return true;
			}
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(owner._transform.TransformPoint(new Vector3(bounds.x, bounds.y, bounds.z)), bounds.w);
	}
}
