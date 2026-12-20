using UnityEngine;

public class PlaceCheck : MonoBehaviour
{
	public DeployVolume[] deployVolumes;

	public SocketMod[] socketMods;

	private BuilderPart owner;

	public static BuilderPart placeBp;

	public static bool blocked;

	public static bool incompatible;

	public static bool anglePass;

	public static bool proximity;

	public static bool volumesCheck;

	public static bool socketsCheck;

	public static bool socketOccupied;

	public static bool cantBuildInArea;

	public static string lastPlacementError;

	public static string lastSocketError;

	private Renderer rend0;

	private Material red;

	private Material blue;

	private bool setup;

	public static bool skipSockets;

	public BuilderPart socketOccupiedBp;

	public Bounds replaceBounds;

	private void Awake()
	{
		if (setup)
		{
			return;
		}
		setup = true;
		owner = GetComponent<BuilderPart>();
		deployVolumes = GetComponentsInChildren<DeployVolume>();
		if ((bool)owner.block)
		{
			for (int i = 0; i < deployVolumes.Length; i++)
			{
				deployVolumes[i].IsBuildingBlock = owner.block;
			}
		}
		socketMods = GetComponentsInChildren<SocketMod>();
		for (int j = 0; j < socketMods.Length; j++)
		{
			socketMods[j].owner = owner;
		}
	}

	private void OnEnable()
	{
		skipSockets = false;
		blocked = false;
		incompatible = false;
		anglePass = true;
		proximity = false;
		placeBp = owner;
		rend0 = owner.rend[0];
		red = BuilderSystem.inst.checkRed;
		blue = BuilderSystem.inst.checkBlue;
	}

	private void LateUpdate()
	{
		UpdateBlockedState();
		setPlaceMaterial();
		anglePass = true;
		incompatible = false;
	}

	private void FixedUpdate()
	{
		if (placeOptions.ignoreRules)
		{
			socketsCheck = false;
		}
		else
		{
			socketsCheck = CheckSocketMods();
		}
		if (placeOptions.allowOverlap)
		{
			volumesCheck = false;
		}
		else
		{
			volumesCheck = DeployVolume.Check(deployVolumes);
		}
	}

	public static void UpdateBlockedState()
	{
		blocked = false;
		lastPlacementError = "";
		if (socketsCheck || !anglePass)
		{
			if (!anglePass)
			{
				lastPlacementError = "invalid angle";
			}
			else
			{
				lastPlacementError = lastSocketError;
			}
			blocked = true;
		}
		else if (volumesCheck)
		{
			BuilderPart colliderBp = DeployVolume.GetColliderBp(DeployVolume.lastHit);
			if ((bool)colliderBp)
			{
				lastPlacementError = "blocked by " + colliderBp.info.named;
			}
			else
			{
				lastPlacementError = "not enough space";
			}
			blocked = true;
		}
		else if (proximity)
		{
			lastPlacementError = "too close";
			blocked = true;
		}
		else if (socketOccupied)
		{
			lastPlacementError = "socket occupied";
			blocked = true;
		}
		else if (incompatible)
		{
			lastPlacementError = "incompatible";
			blocked = true;
		}
		else if (cantBuildInArea)
		{
			lastPlacementError = "can't build in area";
			blocked = true;
		}
	}

	public void blockPartCheck()
	{
		proximity = false;
		anglePass = true;
		incompatible = false;
		socketOccupied = false;
		cantBuildInArea = false;
		block block2 = owner.block;
		if (owner.found)
		{
			Proximity.inst.Check(owner);
			FoundAgainstWall();
		}
		else if (owner.block.wall)
		{
			Proximity.inst.Check(owner);
			wallSocketCheck(owner);
		}
		else if (owner.floor)
		{
			floorProximityCheck();
			floorSocketCheck();
		}
		else if (block2.roof)
		{
			wallSocketCheck(owner);
		}
		if (block2.checkForPipes())
		{
			volumesCheck = true;
		}
		UpdateBlockedState();
	}

	public static void deployPartCheck()
	{
		proximity = false;
		incompatible = false;
		socketOccupied = false;
		UpdateBlockedState();
	}

	public bool ConstructionOverlap()
	{
		if (!owner.block)
		{
			return false;
		}
		if (owner.floor && floorSocketCheck())
		{
			return true;
		}
		return DeployVolume.blockOverlapCheck(deployVolumes);
	}

	public bool CheckSocketMods()
	{
		if (skipSockets)
		{
			return false;
		}
		SocketMod[] array = socketMods;
		foreach (SocketMod socketMod in array)
		{
			if (!(socketMod is SocketMod_AngleCheck) && !socketMod.DoCheck())
			{
				lastSocketError = socketMod.lastError;
				return true;
			}
		}
		return false;
	}

	private bool floorProximityCheck()
	{
		if (placeOptions.ignoreRules)
		{
			return false;
		}
		block block2 = owner.block;
		float w = block2.bounds.w;
		int num = tools.blockNeighborCheck(owner.block.getBoundsCenter(), w);
		for (int i = 0; i < num; i++)
		{
			block component = tools.hit[i].transform.root.GetComponent<block>();
			if (!component || component == this || component.placing || !component.roof)
			{
				continue;
			}
			for (int j = 0; j < block2.sockets.Length; j++)
			{
				socket socket2 = block2.sockets[j];
				Vector3 position = socket2.transform.position;
				for (int k = 0; k < component.sockets.Length; k++)
				{
					socket socket3 = component.sockets[k];
					if (socket2.distanceCheck(socket3, position) && (socket3.name == "neighbor 1" || socket3.name == "neighbor 2"))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void wallSocketCheck(BuilderPart bp)
	{
		socketOccupied = false;
		if (placeOptions.ignoreRules)
		{
			return;
		}
		block block2 = bp.block;
		int num = tools.blockNeighborCheck(radius: block2.bounds.w, pos: block2.getBoundsCenter());
		for (int i = 0; i < num; i++)
		{
			block component = tools.hit[i].transform.root.GetComponent<block>();
			if ((bool)component && !(component == this) && !component.placing && (component.wall || component.roof) && Vector3.Distance(component.owner.transform.position, bp._transform.position) <= 0.01f)
			{
				socketOccupied = true;
				break;
			}
		}
	}

	public bool floorSocketCheck()
	{
		socketOccupied = false;
		Transform child = owner._transform.GetChild(0);
		Collider[] array = Physics.OverlapBox(child.position, new Vector3(0.1125f, 0.05f, 0.1125f), child.rotation, 512, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
			if ((bool)component && component != owner && !component.deploy)
			{
				socketOccupied = true;
				socketOccupiedBp = component;
				return true;
			}
		}
		return false;
	}

	public bool placeOnSocketCheck()
	{
		socketOccupied = false;
		if (placeOptions.allowOverlap || !owner.deploy.socketCollider)
		{
			return false;
		}
		Collider[] array = Physics.OverlapSphere(owner.deploy.socketCollider.position, 0.01f, 512, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
			if ((bool)component && component != owner && !component.block)
			{
				socketOccupied = true;
				socketOccupiedBp = component;
				return true;
			}
		}
		return false;
	}

	public BuilderPart getParentFromSocket()
	{
		Collider[] array = Physics.OverlapSphere(owner.deploy.socketCollider.position, 0.01f, 512, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			BuilderPart component = array[i].transform.root.GetComponent<BuilderPart>();
			if ((bool)component && (bool)component.block)
			{
				return component;
			}
		}
		return null;
	}

	public void setPlaceMaterial()
	{
		Material material = null;
		material = ((!blocked) ? blue : red);
		if (!(rend0.sharedMaterial == material))
		{
			for (int i = 0; i < owner.rend.Length; i++)
			{
				owner.rend[i].sharedMaterial = material;
			}
		}
	}

	public static void sendLastPlacementError()
	{
		popUp.inst.messageQuick(lastPlacementError);
	}

	public bool DeployStableCheck()
	{
		SocketMod[] array = socketMods;
		foreach (SocketMod socketMod in array)
		{
			if (socketMod is SocketMod_AreaCheck && !socketMod.DoCheck())
			{
				return true;
			}
		}
		return false;
	}

	public void DestroyOverlapObj()
	{
	}

	public void DestroySocketOccupier()
	{
		if ((bool)socketOccupiedBp)
		{
			MGMT.inst.undoListInsert();
			MGMT.inst.addDeletedPart(socketOccupiedBp, undo: true);
			BuilderSystem.inst.destroyPart(socketOccupiedBp, audio: false, receive: false);
		}
	}

	public void DestroyPlacedOn(BuilderPart bp)
	{
		if (!bp)
		{
			return;
		}
		OBB oBB = new OBB(owner._transform.TransformPoint(replaceBounds.center), replaceBounds.size, owner._transform.rotation);
		Collider[] array = Physics.OverlapBox(oBB.position, oBB.extents, oBB.rotation, 512, QueryTriggerInteraction.Collide);
		MGMT.inst.undoListInsert();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			BuilderPart component = array2[i].transform.root.GetComponent<BuilderPart>();
			if (!(component == owner) && !(component == bp))
			{
				MGMT.inst.addDeletedPart(component, undo: true);
				BuilderSystem.inst.destroyPart(component, audio: false, receive: false);
			}
		}
		MGMT.inst.addDeletedPart(bp, undo: true);
		BuilderSystem.inst.destroyPart(bp, audio: false, receive: false);
	}

	public bool FoundAgainstWall()
	{
		cantBuildInArea = false;
		block block2 = owner.block;
		float w = block2.bounds.w;
		int num = tools.blockNeighborCheck(block2.getBoundsCenter(), w);
		for (int i = 0; i < num; i++)
		{
			block component = tools.hit[i].transform.root.GetComponent<block>();
			if (!component || component.wallType == block.WallType.none)
			{
				continue;
			}
			Vector3 position = component.owner._transform.position;
			for (int j = 0; j < block2.baseCols.Length; j++)
			{
				if (Vector3.Distance(block2.baseCols[j].transform.position, position) <= 0.01f)
				{
					cantBuildInArea = true;
					return true;
				}
			}
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = Matrix4x4.TRS(transform.TransformPoint(replaceBounds.center), transform.rotation, transform.lossyScale);
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(Vector3.zero, replaceBounds.extents * 2f);
	}
}
