using System;
using UnityEngine;

public class TransferData
{
	[Flags]
	public enum RustLayers
	{
		Default = 1,
		TransparentFX = 2,
		IgnoreRaycast = 4,
		three = 8,
		Water = 0x10,
		UI = 0x20,
		six = 0x40,
		seven = 0x80,
		Deployed = 0x100,
		Ragdoll = 0x200,
		Invisible = 0x400,
		AI = 0x800,
		PlayerMovement = 0x1000,
		VehicleDetailed = 0x2000,
		GameTrace = 0x4000,
		VehicleWorld = 0x8000,
		World = 0x10000,
		PlayerServer = 0x20000,
		Trigger = 0x40000,
		Harvestable = 0x80000,
		PhysicsProjectile = 0x100000,
		Construction = 0x200000,
		ConstructionSocket = 0x400000,
		Terrain = 0x800000,
		Transparent = 0x1000000,
		Clutter = 0x2000000,
		Bush = 0x4000000,
		VehicleLarge = 0x8000000,
		PreventMovement = 0x10000000,
		PreventBuilding = 0x20000000,
		Tree = 0x40000000,
		PhysicsDebris = ~(Default | TransparentFX | IgnoreRaycast | three | Water | UI | six | seven | Deployed | Ragdoll | Invisible | AI | PlayerMovement | VehicleDetailed | GameTrace | VehicleWorld | World | PlayerServer | Trigger | Harvestable | PhysicsProjectile | Construction | ConstructionSocket | Terrain | Transparent | Clutter | Bush | VehicleLarge | PreventMovement | PreventBuilding | Tree)
	}

	[ContextMenu("getLayerList")]
	private void GetLayerList()
	{
		string text = "";
		for (int i = 0; i < 32; i++)
		{
			text = text + LayerMask.LayerToName(i) + ", ";
		}
		Debug.Log(text);
	}
}
