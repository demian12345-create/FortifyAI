using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RustCopyPasteFormat;
using UnityEngine;
using UnityEngine.UI;

public class RustCopyPaste : MonoBehaviour
{
	public class PartList
	{
		public string Name;

		public string Fname;

		public string Path;

		public int Id;

		public PartList(string name, string fname, string path, int id)
		{
			Name = name;
			Fname = fname;
			Path = path;
			Id = id;
		}
	}

	public class weapon
	{
		public int id;

		public string name;

		public int ammo;

		public weapon(int Id, string Name, int Ammo)
		{
			id = Id;
			name = Name;
			ammo = Ammo;
		}
	}

	public static RustCopyPaste inst;

	public RustCopyPasteExport RCP_export;

	public RustCopyPasteImport RCP_import;

	public GameObject wirePrefab;

	public GameObject centerPrefab;

	public static GameObject center;

	public BuilderSystem sys;

	public static bool getCenter;

	public Toggle offsetFixTog;

	public int woodSkinId;

	public int stoneSkinId;

	public int metalSkinId;

	public int armorSkinId;

	public int containerColorId;

	public Transform colorPicker;

	public Image containerColor;

	public List<weapon> weaponsList = new List<weapon>();

	public int[] ammoList = new int[3] { 785728077, -727717969, -1211166256 };

	public static List<PartList> partList = new List<PartList>();

	private void Awake()
	{
		inst = this;
		sys = BuilderSystem.inst;
		getCenter = false;
		setPartList();
		setWeaponList();
	}

	public string CopyPasteExport(string path, bool returns)
	{
		Root value = RCP_export.GatherRoot();
		string result = "";
		if (returns)
		{
			result = JsonConvert.SerializeObject(value, Formatting.None, new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore
			});
		}
		else
		{
			using StreamWriter streamWriter = File.CreateText(path);
			if (streamWriter == null)
			{
				popUp.inst.message("invalid characters in name?");
				return result;
			}
			JsonSerializer jsonSerializer = new JsonSerializer();
			jsonSerializer.Formatting = Formatting.Indented;
			jsonSerializer.DefaultValueHandling = DefaultValueHandling.Ignore;
			jsonSerializer.Serialize(streamWriter, value);
			popUp.inst.message("json saved");
		}
		return result;
	}

	public void CopyPasteFile(string path)
	{
		if (!File.Exists(path))
		{
			popUp.inst.message("file not found");
			return;
		}
		Root root = new Root();
		using (StreamReader reader = File.OpenText(path))
		{
			JsonTextReader reader2 = new JsonTextReader(reader);
			JsonSerializer jsonSerializer = new JsonSerializer();
			try
			{
				root = jsonSerializer.Deserialize<Root>(reader2);
			}
			catch
			{
				popUp.inst.message("json deserialize error");
				return;
			}
		}
		RCP_import.Import(root);
		if (offsetFixTog.isOn)
		{
			offsetFix();
		}
		fileList.inst.changeSaveInfo(path.Replace(".json", ""));
	}

	public void CopyPasteString(string _string)
	{
		Root root = new Root();
		JsonTextReader reader = new JsonTextReader(new StringReader(_string));
		JsonSerializer jsonSerializer = new JsonSerializer();
		try
		{
			root = jsonSerializer.Deserialize<Root>(reader);
		}
		catch
		{
			popUp.inst.message("json deserialize error");
			return;
		}
		RCP_import.Import(root);
	}

	private Vector3 NormalizePosition(Vector3 InitialPos, Vector3 CurrentPos, float diffRot)
	{
		Vector3 result = CurrentPos - InitialPos;
		float x = result.x * (float)Math.Cos(0f - diffRot) + result.z * (float)Math.Sin(0f - diffRot);
		float z = result.z * (float)Math.Cos(0f - diffRot) - result.x * (float)Math.Sin(0f - diffRot);
		result.x = x;
		result.z = z;
		return result;
	}

	public void SetCenter(Vector3 pos)
	{
		getCenter = false;
		if (center != null)
		{
			UnityEngine.Object.Destroy(center);
		}
		if (Physics.Raycast(pos + new Vector3(0f, 10f, 0f), Vector3.down, out var hitInfo, 100f, 256))
		{
			pos = hitInfo.point;
		}
		center = UnityEngine.Object.Instantiate(centerPrefab, pos, Quaternion.identity);
	}

	public void getCenterState()
	{
		getCenter = true;
		popUp.inst.message("click part to set center");
	}

	private float roundUP(float val)
	{
		val = Mathf.Round(val * 1000f) / 1000f;
		return val;
	}

	public void JSONtoggle()
	{
		if (fileList.inst.jsonToggle.isOn)
		{
			if (center != null)
			{
				center.SetActive(value: true);
			}
			BuilderUI.inst.mergeToggle.interactable = false;
		}
		else
		{
			if (center != null)
			{
				center.SetActive(value: false);
			}
			BuilderUI.inst.mergeToggle.interactable = true;
		}
		fileList.inst.loadList();
	}

	public void setWoodSkinId(int value)
	{
		switch (value)
		{
		case 0:
			woodSkinId = 0;
			break;
		case 1:
			woodSkinId = 10232;
			break;
		case 2:
			woodSkinId = 2;
			break;
		}
	}

	public void setStoneSkinId(int value)
	{
		switch (value)
		{
		case 0:
			stoneSkinId = 0;
			break;
		case 1:
			stoneSkinId = 10220;
			break;
		case 2:
			stoneSkinId = 10223;
			break;
		case 3:
			stoneSkinId = 10225;
			break;
		case 4:
			stoneSkinId = 10326;
			break;
		case 5:
			stoneSkinId = 10472;
			break;
		}
	}

	public void setMetalSkinId(int value)
	{
		switch (value)
		{
		case 0:
			metalSkinId = 0;
			break;
		case 1:
			metalSkinId = 10221;
			break;
		case 2:
			metalSkinId = 10566;
			break;
		}
	}

	public void setArmorSkinId(int value)
	{
		switch (value)
		{
		case 0:
			armorSkinId = 0;
			break;
		case 1:
			armorSkinId = 10430;
			break;
		}
	}

	public void setMetalSkinColor(int id)
	{
		containerColorId = id;
		containerColor.color = colorPicker.Find(id.ToString()).GetComponent<Image>().color;
		colorPicker.gameObject.SetActive(value: false);
	}

	public void offsetFix()
	{
		foreach (BuilderPart bp in sys.bpList)
		{
			if ((bool)bp.device && (bool)bp.deploy.offset && !(bp.device is timerButton))
			{
				Vector3 position = bp._transform.position;
				bp._transform.position = new Vector3(position.x, bp.deploy.offset.position.y, position.z);
			}
		}
	}

	public string GetWeaponNameFromID(int num)
	{
		weapon weapon2 = weaponsList.Single((weapon w) => w.id == num);
		if (weapon2 != null)
		{
			return weapon2.name;
		}
		return "";
	}

	public void setWeaponList()
	{
		if (weaponsList.Count <= 0)
		{
			weaponsList.Add(new weapon(0, "empty", -1));
			weaponsList.Add(new weapon(1545779598, "assault rifle", 2));
			weaponsList.Add(new weapon(935606207, "minigun", 2));
			weaponsList.Add(new weapon(-2069578888, "M249", 2));
			weaponsList.Add(new weapon(-1214542497, "HMLMG", 2));
			weaponsList.Add(new weapon(-1812555177, "LR-300", 2));
			weaponsList.Add(new weapon(-778367295, "L96 rifle", 2));
			weaponsList.Add(new weapon(1588298435, "bolt action rifle", 2));
			weaponsList.Add(new weapon(-348232115, "SKS", 2));
			weaponsList.Add(new weapon(28201841, "M39 rifle", 2));
			weaponsList.Add(new weapon(-904863145, "semi-automatic rifle", 2));
			weaponsList.Add(new weapon(-1758372725, "thompson", 0));
			weaponsList.Add(new weapon(1796682209, "custom smg", 0));
			weaponsList.Add(new weapon(1318558775, "MP5", 0));
			weaponsList.Add(new weapon(1373971859, "python", 0));
			weaponsList.Add(new weapon(818877484, "semi-automatic pistol", 0));
			weaponsList.Add(new weapon(1673224590, "M15 pistol", 0));
			weaponsList.Add(new weapon(-852563019, "M92 pistol", 0));
			weaponsList.Add(new weapon(1914691295, "prototype 17 pistol", 0));
			weaponsList.Add(new weapon(-92315244, "high caliber revolver", 0));
			weaponsList.Add(new weapon(649912614, "revolver", 0));
			weaponsList.Add(new weapon(2083256995, "handmade SMG", 0));
			weaponsList.Add(new weapon(678698219, "M4 Shotgun", 1));
			weaponsList.Add(new weapon(-41440462, "spas-12 shotgun", 1));
			weaponsList.Add(new weapon(795371088, "pump shotgun", 1));
			weaponsList.Add(new weapon(-765183617, "double barrel shotgun", 1));
			weaponsList.Add(new weapon(-1367281941, "waterpipe shotgun", 1));
			weaponsList.Add(new weapon(-75944661, "eoka", 1));
			weaponsList.Add(new weapon(1965232394, "crossbow", -1));
			weaponsList.Add(new weapon(884424049, "compound bow", -1));
			weaponsList.Add(new weapon(1443579727, "hunting bow", -1));
			weaponsList.Add(new weapon(273172220, "trumpet", -1));
		}
	}

	public int wireColorIndexSwap(int index, bool import)
	{
		if (import)
		{
			switch (index)
			{
			case 0:
				return 0;
			case 1:
				return 5;
			case 2:
				return 2;
			case 3:
				return 1;
			case 4:
				return 3;
			case 5:
				return 9;
			case 6:
				return 10;
			case 7:
				return 4;
			case 8:
				return 7;
			case 9:
				return 8;
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				return 0;
			case 5:
				return 1;
			case 2:
				return 2;
			case 1:
				return 3;
			case 3:
				return 4;
			case 9:
				return 5;
			case 10:
				return 6;
			case 4:
				return 7;
			case 7:
				return 8;
			case 8:
				return 9;
			}
		}
		return 0;
	}

	public int pipeColorIndexSwap(int index, bool import)
	{
		int result = index;
		if (import)
		{
			if (index == 2)
			{
				result = 4;
			}
			if (index == 3)
			{
				result = 2;
			}
			if (index == 4)
			{
				result = 3;
			}
		}
		else
		{
			if (index == 4)
			{
				result = 2;
			}
			if (index == 2)
			{
				result = 3;
			}
			if (index == 3)
			{
				result = 4;
			}
		}
		return result;
	}

	private void setPartList()
	{
		if (partList.Count > 0)
		{
			return;
		}
		partList = new List<PartList>();
		partList.Add(new PartList("foundation", "foundation", "assets/prefabs/building core/foundation/", 0));
		partList.Add(new PartList("foundation.triangle", "foundation_tri", "assets/prefabs/building core/foundation.triangle/", 0));
		partList.Add(new PartList("pillar", "pillar", "assets/prefabs/building core/pillar/", 0));
		partList.Add(new PartList("wall", "wall", "assets/prefabs/building core/wall/", 0));
		partList.Add(new PartList("wall.half", "wall_half", "assets/prefabs/building core/wall.half/", 0));
		partList.Add(new PartList("wall.low", "wall_low", "assets/prefabs/building core/wall.low/", 0));
		partList.Add(new PartList("wall.window", "wall_window", "assets/prefabs/building core/wall.window/", 0));
		partList.Add(new PartList("wall.doorway", "wall_doorway", "assets/prefabs/building core/wall.doorway/", 0));
		partList.Add(new PartList("wall.frame", "wall_frame", "assets/prefabs/building core/wall.frame/", 0));
		partList.Add(new PartList("floor", "floor", "assets/prefabs/building core/floor/", 0));
		partList.Add(new PartList("floor.frame", "floor_frame", "assets/prefabs/building core/floor.frame/", 0));
		partList.Add(new PartList("floor.triangle.frame", "floor_frame_tri", "assets/prefabs/building core/floor.triangle.frame/", 0));
		partList.Add(new PartList("floor.triangle", "floor_tri", "assets/prefabs/building core/floor.triangle/", 0));
		partList.Add(new PartList("foundation.steps", "foundation_steps", "assets/prefabs/building core/foundation.steps/", 0));
		partList.Add(new PartList("ramp", "ramp", "assets/prefabs/building core/ramp/", 0));
		partList.Add(new PartList("roof", "roof", "assets/prefabs/building core/roof/", 0));
		partList.Add(new PartList("roof.triangle", "roof_tri", "assets/prefabs/building core/roof.triangle/", 0));
		partList.Add(new PartList("block.stair.lshape", "stairs_L", "assets/prefabs/building core/stairs.l/", 0));
		partList.Add(new PartList("block.stair.lshape.mirrored", "stairs_L_mirrored", "assets/prefabs/building core/stairs.l/", 0));
		partList.Add(new PartList("block.stair.ushape", "stairs_U", "assets/prefabs/building core/stairs.u/", 0));
		partList.Add(new PartList("block.stair.ushape.mirrored", "stairs_U_mirrored", "assets/prefabs/building core/stairs.u/", 0));
		partList.Add(new PartList("block.stair.spiral", "stairs_spiral", "assets/prefabs/building core/stairs.spiral/", 0));
		partList.Add(new PartList("block.stair.spiral.triangle", "stairs_spiral_tri", "assets/prefabs/building core/stairs.spiral.triangle/", 0));
		partList.Add(new PartList("door.double.hinged.metal", "wf_ddoor_metal", "assets/prefabs/building/door.double.hinged/", 0));
		partList.Add(new PartList("medieval.door.double.hinged.metal", "wf_ddoor_metal", "assets/prefabs/building/door.double.hinged/", 0));
		partList.Add(new PartList("door.double.hinged.toptier", "wf_ddoor_armor", "assets/prefabs/building/door.double.hinged/", 0));
		partList.Add(new PartList("door.double.hinged.wood", "wf_ddoor_wood", "assets/prefabs/building/door.double.hinged/", 0));
		partList.Add(new PartList("door.hinged.metal", "door_metal", "assets/prefabs/building/door.hinged/", 0));
		partList.Add(new PartList("medieval.door.hinged.metal", "door_metal", "assets/prefabs/building/door.hinged/", 0));
		partList.Add(new PartList("door.hinged.industrial.d", "door_metal", "assets/prefabs/misc/permstore/factorydoor/", 0));
		partList.Add(new PartList("door.hinged.industrial.a", "door_metal", "assets/prefabs/misc/twitch/industrialdoora/", 0));
		partList.Add(new PartList("door.hinged.toptier", "door_armor", "assets/prefabs/building/door.hinged/", 0));
		partList.Add(new PartList("door.hinged.wood", "door_wood", "assets/prefabs/building/door.hinged/", 0));
		partList.Add(new PartList("shutter.metal.embrasure.a", "embrasure_horizontal", "assets/prefabs/building/wall.window.embrasure/", 0));
		partList.Add(new PartList("shutter.metal.embrasure.b", "embrasure_vertical", "assets/prefabs/building/wall.window.embrasure/", 0));
		partList.Add(new PartList("shutter.wood.a", "shutters", "assets/prefabs/building/wall.window.shutter/", 0));
		partList.Add(new PartList("floor.grill", "floor_grill", "assets/prefabs/building/floor.grill/", 0));
		partList.Add(new PartList("floor.triangle.grill", "floor_tri_grill", "assets/prefabs/building/floor.triangle.grill/", 0));
		partList.Add(new PartList("floor.ladder.hatch", "ff_hatch", "assets/prefabs/building/floor.ladder.hatch/", 0));
		partList.Add(new PartList("floor.triangle.ladder.hatch", "hatch_tri", "assets/prefabs/building/floor.triangle.ladder.hatch/", 0));
		partList.Add(new PartList("wall.frame.cell", "cell", "assets/prefabs/building/wall.frame.cell/", 0));
		partList.Add(new PartList("wall.frame.cell.gate", "cell_gate", "assets/prefabs/building/wall.frame.cell/", 0));
		partList.Add(new PartList("wall.frame.fence", "fence", "assets/prefabs/building/wall.frame.fence/", 0));
		partList.Add(new PartList("wall.frame.fence.gate", "fence_gate", "assets/prefabs/building/wall.frame.fence/", 0));
		partList.Add(new PartList("wall.frame.garagedoor", "garage_door", "assets/prefabs/building/wall.frame.garagedoor/", 0));
		partList.Add(new PartList("industrial.garage.door.deployable", "garage_door", "assets/prefabs/building/wall.frame.garagedoor/skins/industrial_garage_door/", 0));
		partList.Add(new PartList("wall.frame.netting", "netting", "assets/prefabs/building/wall.frame.netting/", 0));
		partList.Add(new PartList("wall.frame.shopfront", "shopfront", "assets/prefabs/building/wall.frame.shopfront/", 0));
		partList.Add(new PartList("wall.frame.shopfront.metal", "shopfront_metal", "assets/prefabs/building/wall.frame.shopfront/", 0));
		partList.Add(new PartList("wall.window.bars.metal", "window_bars_metal", "assets/prefabs/building/wall.window.bars/", 0));
		partList.Add(new PartList("wall.window.bars.toptier", "window_bars_reinforced", "assets/prefabs/building/wall.window.bars/", 0));
		partList.Add(new PartList("wall.window.bars.wood", "window_bars_wood", "assets/prefabs/building/wall.window.bars/", 0));
		partList.Add(new PartList("wall.window.glass.reinforced", "window_glass_reinforced", "assets/prefabs/building/wall.window.reinforcedglass/", 0));
		partList.Add(new PartList("autoturret_deployed", "sentry", "assets/prefabs/npc/autoturret/", 0));
		partList.Add(new PartList("industrial_autoturret_deployed", "sentry", "assets/prefabs/npc/autoturret/skins/industrial_autoturret/", 0));
		partList.Add(new PartList("barricade.concrete", "barricade_concrete", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.metal", "barricade", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.sandbags", "barricade_sandbags", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.sandbags.half", "barricade_sandbags_1", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.sandbags.three.quarter", "barricade_sandbags_2", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.sandbags.pillbox", "barricade_sandbags_4", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.stone", "barricade_stone", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.wood", "barricade_wood", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("barricade.woodwire", "barricade_woodwire", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("bbq.deployed", "BBQ", "assets/prefabs/deployable/bbq/", 0));
		partList.Add(new PartList("beartrap", "beartrap", "assets/prefabs/deployable/bear trap/", 0));
		partList.Add(new PartList("bed_deployed", "bed", "assets/prefabs/deployable/bed/", 0));
		partList.Add(new PartList("box.wooden.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("medieval.box.wooden.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.ammo.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.armor.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.charcoal.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.clothing.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.comps.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.explosives.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.food.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.guns.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.meds.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.metal.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.stone.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.scrap.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.ore.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.sulfur.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.tools.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("component.box.wood.large", "box_large", "assets/prefabs/deployable/large wood storage/", 0));
		partList.Add(new PartList("woodbox_deployed", "box", "assets/prefabs/deployable/woodenbox/", 0));
		partList.Add(new PartList("pilot_hazmat_woodbox_deployed", "box", "assets/prefabs/deployable/woodenbox/", 0));
		partList.Add(new PartList("campfire", "campfire", "assets/prefabs/deployable/campfire/", 0));
		partList.Add(new PartList("ceilinglight.deployed", "ceiling_light", "assets/prefabs/deployable/ceiling light/", 0));
		partList.Add(new PartList("chair.deployed", "chair", "assets/prefabs/deployable/chair/", 0));
		partList.Add(new PartList("cupboard.tool.deployed", "cupboard", "assets/prefabs/deployable/tool cupboard/", 0));
		partList.Add(new PartList("cupboard.tool.retro.deployed", "cupboard", "assets/prefabs/deployable/tool cupboard/retro/", 0));
		partList.Add(new PartList("cupboard.tool.shockbyte.deployed", "cupboard", "assets/prefabs/deployable/tool cupboard/shockbyte/", 0));
		partList.Add(new PartList("dropbox.deployed", "dropbox", "assets/prefabs/deployable/dropbox/", 0));
		partList.Add(new PartList("electric.windmill.small", "wind_turbine", "assets/prefabs/deployable/windmill/", 0));
		partList.Add(new PartList("fireplace.deployed", "fireplace", "assets/prefabs/deployable/fireplace/", 0));
		partList.Add(new PartList("flameturret.deployed", "flame_turret", "assets/prefabs/npc/flame turret/", 0));
		partList.Add(new PartList("fridge.deployed", "fridge", "assets/prefabs/deployable/fridge/", 0));
		partList.Add(new PartList("furnace", "furnace", "assets/prefabs/deployable/furnace/", 0));
		partList.Add(new PartList("legacy_furnace", "furnace", "assets/prefabs/deployable/legacyfurnace/", 0));
		partList.Add(new PartList("furnace.large", "furnace_large", "assets/prefabs/deployable/furnace.large/", 0));
		partList.Add(new PartList("industrial.furnace.large", "furnace_large", "assets/prefabs/deployable/furnace.large/skins/industrial_large_furnace/", 0));
		partList.Add(new PartList("gates.external.high.stone", "gate_stone", "assets/prefabs/building/gates.external.high/gates.external.high.stone/", 0));
		partList.Add(new PartList("gates.external.high.adobe", "gate_stone", "assets/prefabs/building/gates.external.high.adobe/", 0));
		partList.Add(new PartList("gates.external.high.wood", "gate_wood", "assets/prefabs/building/gates.external.high/gates.external.high.wood/", 0));
		partList.Add(new PartList("gates.external.high.legacy", "gate_wood", "assets/prefabs/building/gates.external.high.legacy/", 0));
		partList.Add(new PartList("wall.external.high.stone", "wall_ext", "assets/prefabs/building/wall.external.high.stone/", 0));
		partList.Add(new PartList("wall.external.high.adobe", "wall_ext", "assets/prefabs/building/wall.external.high.adobe/", 0));
		partList.Add(new PartList("wall.external.high.wood", "wall_ext_wood", "assets/prefabs/building/wall.external.high.wood/", 0));
		partList.Add(new PartList("wall.external.high.legacy", "wall_ext_wood", "assets/prefabs/building/wall.external.high.legacy/", 0));
		partList.Add(new PartList("graveyardfence", "graveyard_fence", "assets/prefabs/misc/halloween/graveyard_fence/", 0));
		partList.Add(new PartList("guntrap.deployed", "shotgun_trap", "assets/prefabs/deployable/single shot trap/", 0));
		partList.Add(new PartList("jackolantern.happy", "jack_o_lantern", "assets/prefabs/deployable/jack o lantern/", 0));
		partList.Add(new PartList("carvable.pumpkin", "carvable_pumpkin", "assets/prefabs/misc/halloween/carvablepumpkin/", 0));
		partList.Add(new PartList("waterpurifier.deployed", "water_purifier", "assets/prefabs/deployable/waterpurifier/", 0));
		partList.Add(new PartList("ladder.wooden.wall", "ladder_wood", "assets/prefabs/building/ladder.wall.wood/", 0));
		partList.Add(new PartList("landmine", "landmine", "assets/prefabs/deployable/landmine/", 0));
		partList.Add(new PartList("lantern.deployed", "lantern", "assets/prefabs/deployable/lantern/", 0));
		partList.Add(new PartList("locker.deployed", "locker", "assets/prefabs/deployable/locker/", 0));
		partList.Add(new PartList("mailbox.deployed", "mailbox", "assets/prefabs/deployable/mailbox/", 0));
		partList.Add(new PartList("minicopter.entity", "minicopter", "assets/content/vehicles/minicopter/", 0));
		partList.Add(new PartList("planter.large.deployed", "planter", "assets/prefabs/deployable/planters/", 0));
		partList.Add(new PartList("planter.small.deployed", "planter_small", "assets/prefabs/deployable/planters/", 0));
		partList.Add(new PartList("planter.triangle.deployed", "planter_triangle", "assets/prefabs/deployable/planters/", 0));
		partList.Add(new PartList("triangle_railroad_planter.deployed", "railroad_planter_triangle", "assets/prefabs/misc/decor_dlc/rail road planter/", 0));
		partList.Add(new PartList("bathtub.planter.deployed", "bathtub_planter", "assets/prefabs/misc/decor_dlc/bath tub planter/", 0));
		partList.Add(new PartList("minecart.planter.deployed", "minecart_planter", "assets/prefabs/misc/decor_dlc/minecart planter/", 0));
		partList.Add(new PartList("railroadplanter.deployed", "railroad_planter", "assets/prefabs/misc/decor_dlc/rail road planter/", 0));
		partList.Add(new PartList("reactivetarget_deployed", "target", "assets/prefabs/deployable/reactive target/", 0));
		partList.Add(new PartList("recycler_static", "recycler", "assets/bundled/prefabs/static/", 0));
		partList.Add(new PartList("refinery_small_deployed", "refinery", "assets/prefabs/deployable/oil refinery/", 0));
		partList.Add(new PartList("repairbench_deployed", "repair_bench", "assets/prefabs/deployable/repair bench/", 0));
		partList.Add(new PartList("mixingtable.deployed", "mixing_table", "assets/prefabs/deployable/mixingtable/", 0));
		partList.Add(new PartList("researchtable_deployed", "research_table", "assets/prefabs/deployable/research table/", 0));
		partList.Add(new PartList("sam_site_turret_deployed", "sam_site", "assets/prefabs/npc/sam_site_turret/", 0));
		partList.Add(new PartList("rowboat", "rowboat", "assets/content/vehicles/boats/rowboat/", 0));
		partList.Add(new PartList("rug.bear.deployed", "rug_bear", "assets/prefabs/deployable/rug/", 0));
		partList.Add(new PartList("rug.deployed", "rug", "assets/prefabs/deployable/rug/", 0));
		partList.Add(new PartList("searchlight.deployed", "searchlight", "assets/prefabs/deployable/search light/", 0));
		partList.Add(new PartList("sedantest.entity", "sedan", "assets/content/vehicles/sedan_a/", 0));
		partList.Add(new PartList("shelves", "shelves", "assets/prefabs/deployable/shelves/", 0));
		partList.Add(new PartList("salvaged_bamboo_shelves", "shelves", "assets/prefabs/deployable/shelves/skins/salvaged_bamboo_shelves/", 0));
		partList.Add(new PartList("salvaged_industrial_shelves.deployed", "shelves", "assets/prefabs/deployable/shelves/skins/salvaged_industrial_shelves/", 0));
		partList.Add(new PartList("wall_single_shallow_shelf", "single_wall_shelves", "assets/prefabs/deployable/wall_single_shallow_shelves/", 0));
		partList.Add(new PartList("wall_shallow_industrial_shelves.deployed", "single_wall_shelves", "assets/prefabs/deployable/wall_single_shallow_shelves/skins/wall_shallow_industrial_shelf/", 0));
		partList.Add(new PartList("halfheight_salvaged_bamboo_shelves", "bamboo_shelves_half_height", "assets/prefabs/deployable/floor_half_shelves/", 0));
		partList.Add(new PartList("halfheight_salvaged_industrial_shelves.deployed", "bamboo_shelves_half_height", "assets/prefabs/deployable/floor_half_shelves/skins/halfheight_industrial_shelves/", 0));
		partList.Add(new PartList("sign.hanging", "sign_hanging", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.hanging.banner.large", "banner_hanging", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.hanging.ornate", "sign_hanging_ornate", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.huge.wood", "sign_huge", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.large.wood", "sign_large", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.medium.wood", "sign_medium", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pictureframe.landscape", "sign_pictureframe_landscape", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pictureframe.portrait", "sign_pictureframe_portrait", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pictureframe.tall", "sign_pictureframe_tall", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pictureframe.xl", "sign_pictureframe_xl", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pictureframe.xxl", "sign_pictureframe_xxl", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.pole.banner.large", "banner_pole", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.post.double", "sign_post_double", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.post.single", "sign_post_single", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.post.town", "sign_post_town", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.post.town.roof", "sign_post_town_roof", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.small.wood", "sign_small", "assets/prefabs/deployable/signs/", 0));
		partList.Add(new PartList("sign.neon.xl", "sign_neon_large", "assets/prefabs/misc/xmas/neon_sign/", 0));
		partList.Add(new PartList("sign.neon.125x215", "sign_neon_medium", "assets/prefabs/misc/xmas/neon_sign/", 0));
		partList.Add(new PartList("sign.neon.125x125", "sign_neon_small", "assets/prefabs/misc/xmas/neon_sign/", 0));
		partList.Add(new PartList("sign.neon.125x215.animated", "sign_neon_medium_animated", "assets/prefabs/misc/xmas/neon_sign/", 0));
		partList.Add(new PartList("sign.neon.xl.animated", "sign_neon_large_animated", "assets/prefabs/misc/xmas/neon_sign/", 0));
		partList.Add(new PartList("sleepingbag_leather_deployed", "sleeping_bag", "assets/prefabs/deployable/sleeping bag/", 0));
		partList.Add(new PartList("snowman.deployed", "snowman", "assets/prefabs/misc/xmas/snowman/", 0));
		partList.Add(new PartList("solarpanel.large.deployed", "solar_panel_large", "assets/prefabs/deployable/playerioents/generators/solar_panels_roof/", 0));
		partList.Add(new PartList("spinner.wheel.deployed", "spinner_wheel", "assets/prefabs/deployable/spinner_wheel/", 0));
		partList.Add(new PartList("table.deployed", "table", "assets/prefabs/deployable/table/", 0));
		partList.Add(new PartList("tunalight.deployed", "tunacan_lamp", "assets/prefabs/deployable/tuna can wall lamp/", 0));
		partList.Add(new PartList("vendingmachine.deployed", "vending_machine", "assets/prefabs/deployable/vendingmachine/", 0));
		partList.Add(new PartList("watchtower.wood", "watchtower_wood", "assets/prefabs/building/watchtower.wood/", 0));
		partList.Add(new PartList("water_catcher_large", "water_catcher_large", "assets/prefabs/deployable/water catcher/", 0));
		partList.Add(new PartList("water_catcher_small", "water_catcher", "assets/prefabs/deployable/water catcher/", 0));
		partList.Add(new PartList("waterbarrel", "water_barrel", "assets/prefabs/deployable/liquidbarrel/", 0));
		partList.Add(new PartList("workbench1.deployed", "workbench_tier1", "assets/prefabs/deployable/tier 1 workbench/", 0));
		partList.Add(new PartList("workbench2.deployed", "workbench_tier2", "assets/prefabs/deployable/tier 2 workbench/", 0));
		partList.Add(new PartList("workbench3.deployed", "workbench_tier3", "assets/prefabs/deployable/tier 3 workbench/", 0));
		partList.Add(new PartList("xmas.lightstring.deployed", "xmas_lights", "assets/prefabs/misc/xmas/christmas_lights/", 0));
		partList.Add(new PartList("xmas_tree.deployed", "xmas_tree", "assets/prefabs/misc/xmas/xmastree/", 0));
		partList.Add(new PartList("rhib", "RHIB", "assets/content/vehicles/boats/rhib/", 0));
		partList.Add(new PartList("chippyarcademachine", "chippy_arcade", "assets/prefabs/misc/chippy arcade/", 0));
		partList.Add(new PartList("hitchtrough.deployed", "hitch_trough", "assets/prefabs/deployable/hitch & trough/", 0));
		partList.Add(new PartList("counter", "counter", "assets/prefabs/deployable/playerioents/counter/", 0));
		partList.Add(new PartList("doorcontroller.deployed", "door_controller", "assets/prefabs/deployable/playerioents/doormanipulators/", 0));
		partList.Add(new PartList("andswitch.entity", "AND_switch", "assets/prefabs/deployable/playerioents/gates/andswitch/", 0));
		partList.Add(new PartList("electrical.blocker.deployed", "blocker", "assets/prefabs/deployable/playerioents/gates/blocker/", 0));
		partList.Add(new PartList("electrical.branch.deployed", "branch", "assets/prefabs/deployable/playerioents/gates/branch/", 0));
		partList.Add(new PartList("electrical.combiner.deployed", "root_combiner", "assets/prefabs/deployable/playerioents/gates/combiner/", 0));
		partList.Add(new PartList("electrical.memorycell.deployed", "memory_cell", "assets/prefabs/deployable/playerioents/gates/dflipflop/", 0));
		partList.Add(new PartList("orswitch.entity", "OR_switch", "assets/prefabs/deployable/playerioents/gates/orswitch/", 0));
		partList.Add(new PartList("xorswitch.entity", "XOR_switch", "assets/prefabs/deployable/playerioents/gates/xorswitch/", 0));
		partList.Add(new PartList("switch", "switch", "assets/prefabs/deployable/playerioents/simpleswitch/", 0));
		partList.Add(new PartList("splitter", "splitter", "assets/prefabs/deployable/playerioents/splitter/", 0));
		partList.Add(new PartList("timer", "timer", "assets/prefabs/deployable/playerioents/timers/", 0));
		partList.Add(new PartList("pressurepad.deployed", "pressure_pad", "assets/prefabs/deployable/playerioents/detectors/pressurepad/", 0));
		partList.Add(new PartList("laserdetector", "laser_detector", "assets/prefabs/deployable/playerioents/detectors/laserdetector/", 0));
		partList.Add(new PartList("electrical.random.switch.deployed", "RAND_switch", "assets/prefabs/deployable/playerioents/gates/randswitch/", 0));
		partList.Add(new PartList("smallrechargablebattery.deployed", "battery_small", "assets/prefabs/deployable/playerioents/batteries/", 0));
		partList.Add(new PartList("medium.rechargable.battery.deployed", "battery_medium", "assets/prefabs/deployable/playerioents/batteries/medium/", 0));
		partList.Add(new PartList("large.rechargable.battery.deployed", "battery_large", "assets/prefabs/deployable/playerioents/batteries/large/", 0));
		partList.Add(new PartList("rfbroadcaster", "RF_broadcaster", "assets/prefabs/deployable/playerioents/gates/rfbroadcaster/", 0));
		partList.Add(new PartList("rfreceiver", "RF_receiver", "assets/prefabs/deployable/playerioents/gates/rfreceiver/", 0));
		partList.Add(new PartList("audioalarm", "audio_alarm", "assets/prefabs/deployable/playerioents/alarms/", 0));
		partList.Add(new PartList("hbhfsensor.deployed", "HBHF_sensor", "assets/prefabs/deployable/playerioents/detectors/hbhfsensor/", 0));
		partList.Add(new PartList("electric.sirenlight.deployed", "siren_light", "assets/prefabs/deployable/playerioents/lights/sirenlight/", 0));
		partList.Add(new PartList("electric.flasherlight.deployed", "flasher_light", "assets/prefabs/deployable/playerioents/lights/flasherlight/", 0));
		partList.Add(new PartList("generator.small", "generator_small", "assets/prefabs/deployable/playerioents/generators/", 0));
		partList.Add(new PartList("simplelight", "simple_light", "assets/prefabs/deployable/playerioents/lights/", 0));
		partList.Add(new PartList("small_fuel_generator.deployed", "fuel_generator_small", "assets/prefabs/deployable/playerioents/generators/fuel generator/", 0));
		partList.Add(new PartList("scraptransporthelicopter", "transport_helicopter", "assets/content/vehicles/scrap heli carrier/", 0));
		partList.Add(new PartList("attackhelicopter.entity", "attack_helicopter", "assets/content/vehicles/attackhelicopter/", 0));
		partList.Add(new PartList("teslacoil.deployed", "tesla_coil", "assets/prefabs/deployable/playerioents/teslacoil/", 0));
		partList.Add(new PartList("mining_quarry", "quarry", "assets/prefabs/deployable/quarry/", 0));
		partList.Add(new PartList("piano.deployed", "piano", "assets/prefabs/instruments/piano/", 0));
		partList.Add(new PartList("drumkit.deployed", "drumkit", "assets/prefabs/instruments/drumkit/", 0));
		partList.Add(new PartList("xylophone.deployed", "xylophone", "assets/prefabs/instruments/xylophone/", 0));
		partList.Add(new PartList("stocking_large_deployed", "stocking_super", "assets/prefabs/misc/xmas/stockings/", 0));
		partList.Add(new PartList("stocking_small_deployed", "stocking_small", "assets/prefabs/misc/xmas/stockings/", 0));
		partList.Add(new PartList("giantcandycane.deployed", "candycane_giant", "assets/prefabs/misc/xmas/giant_candy_cane/", 0));
		partList.Add(new PartList("pookie_deployed", "pookie", "assets/prefabs/misc/xmas/pookie/", 0));
		partList.Add(new PartList("igniter.deployed", "igniter", "assets/prefabs/deployable/playerioents/igniter/", 0));
		partList.Add(new PartList("coffinstorage", "coffin", "assets/prefabs/misc/halloween/coffin/", 0));
		partList.Add(new PartList("computerstation.deployed", "computer_station", "assets/prefabs/deployable/computerstation/", 0));
		partList.Add(new PartList("cctv_deployed", "CCTV_camera", "assets/prefabs/deployable/cctvcamera/", 0));
		partList.Add(new PartList("ptz_cctv_deployed", "PTZ_CCTV_camera", "assets/prefabs/deployable/ptz security camera/", 0));
		partList.Add(new PartList("composter", "composter", "assets/prefabs/deployable/composter/", 0));
		partList.Add(new PartList("electric.sprinkler.deployed", "sprinkler", "assets/prefabs/deployable/playerioents/sprinkler/", 0));
		partList.Add(new PartList("electrical.heater", "electric_heater", "assets/prefabs/deployable/playerioents/electricheater/", 0));
		partList.Add(new PartList("poweredwaterpurifier.deployed", "powered_water_purifier", "assets/prefabs/deployable/playerioents/poweredwaterpurifier/", 0));
		partList.Add(new PartList("fogmachine", "fogger", "assets/content/props/fog machine/", 0));
		partList.Add(new PartList("strobelight", "strobe_light", "assets/content/props/strobe light/", 0));
		partList.Add(new PartList("survivalfishtrap.deployed", "fish_trap", "assets/prefabs/deployable/survivalfishtrap/", 0));
		partList.Add(new PartList("smartalarm", "smart_alarm", "assets/prefabs/deployable/playerioents/app/smartalarm/", 0));
		partList.Add(new PartList("smartswitch", "smart_switch", "assets/prefabs/deployable/playerioents/app/smartswitch/", 0));
		partList.Add(new PartList("storagemonitor.deployed", "storage_monitor", "assets/prefabs/deployable/playerioents/app/storagemonitor/", 0));
		partList.Add(new PartList("button", "red_button", "assets/prefabs/deployable/playerioents/button/", 0));
		partList.Add(new PartList("electrical.modularcarlift.deployed", "modular_car_lift", "assets/prefabs/deployable/modular car lift/", 0));
		partList.Add(new PartList("2module_car_spawned.entity", "modular_car_small", "assets/content/vehicles/modularcar/", 0));
		partList.Add(new PartList("3module_car_spawned.entity", "modular_car_med", "assets/content/vehicles/modularcar/", 0));
		partList.Add(new PartList("4module_car_spawned.entity", "modular_car_large", "assets/content/vehicles/modularcar/", 0));
		partList.Add(new PartList("water.pump.deployed", "water_pump", "assets/prefabs/deployable/playerioents/waterpump/", 0));
		partList.Add(new PartList("fluidswitch", "fluid_switch_pump", "assets/prefabs/deployable/playerioents/fluidswitch/", 0));
		partList.Add(new PartList("elevator", "elevator", "assets/prefabs/deployable/elevator/", 0));
		partList.Add(new PartList("cursedcauldron.deployed", "cursed_cauldron", "assets/prefabs/misc/halloween/cursed_cauldron/", 0));
		partList.Add(new PartList("scarecrow.deployed", "scarecrow", "assets/prefabs/misc/halloween/scarecrow/", 0));
		partList.Add(new PartList("abovegroundpool.deployed", "pool_above_ground", "assets/prefabs/misc/summer_dlc/abovegroundpool/", 0));
		partList.Add(new PartList("paddlingpool.deployed", "pool_paddling", "assets/prefabs/misc/summer_dlc/paddling_pool/", 0));
		partList.Add(new PartList("telephone.deployed", "telephone", "assets/prefabs/voiceaudio/telephone/", 0));
		partList.Add(new PartList("sofa.deployed", "sofa", "assets/prefabs/deployable/sofa/", 0));
		partList.Add(new PartList("twitch_rivals_sofa.deployed", "sofa", "assets/prefabs/deployable/sofa/twitch_rivals/", 0));
		partList.Add(new PartList("sofa.pattern.deployed", "sofa_pattern", "assets/prefabs/deployable/sofa/", 0));
		partList.Add(new PartList("hobobarrel.deployed", "hobo_barrel", "assets/prefabs/misc/twitch/hobobarrel/", 0));
		partList.Add(new PartList("chineselantern.deployed", "chinese_lantern", "assets/prefabs/misc/chinesenewyear/chineselantern/", 0));
		partList.Add(new PartList("chineselantern_white.deployed", "chinese_lantern_white", "assets/prefabs/misc/chinesenewyear/chineselantern/", 0));
		partList.Add(new PartList("slotmachine", "slot_machine", "assets/prefabs/misc/casino/slotmachine/", 0));
		partList.Add(new PartList("barricade.cover.wood_double", "barricade_wood_cover", "assets/prefabs/deployable/barricades/", 0));
		partList.Add(new PartList("beachtowel.deployed", "beach_towel", "assets/prefabs/misc/summer_dlc/beach_towel/", 0));
		partList.Add(new PartList("beachchair.deployed", "beach_chair", "assets/prefabs/misc/summer_dlc/beach_chair/", 0));
		partList.Add(new PartList("beachparasol.deployed", "beach_parasol", "assets/prefabs/misc/summer_dlc/beach_chair/", 0));
		partList.Add(new PartList("beachtable.deployed", "beach_table", "assets/prefabs/misc/summer_dlc/beach_chair/", 0));
		partList.Add(new PartList("ball.entity", "giant_ball", "assets/content/vehicles/ball/", 0));
		partList.Add(new PartList("phonebooth.static", "phone_booth", "assets/bundled/prefabs/autospawn/phonebooth/", 0));
		partList.Add(new PartList("fluidsplitter", "fluid_splitter", "assets/prefabs/deployable/playerioents/fluidsplitter/", 0));
		partList.Add(new PartList("fluid.combiner.deployed", "fluid_combiner", "assets/prefabs/deployable/playerioents/fluidcombiner/", 0));
		partList.Add(new PartList("submarineduo.entity", "submarine_duo", "assets/content/vehicles/submarine/", 0));
		partList.Add(new PartList("submarinesolo.entity", "submarine_solo", "assets/content/vehicles/submarine/", 0));
		partList.Add(new PartList("boombox.deployed", "boom_box", "assets/prefabs/voiceaudio/boombox/", 0));
		partList.Add(new PartList("connectedspeaker.deployed", "connected_speaker", "assets/prefabs/voiceaudio/hornspeaker/", 0));
		partList.Add(new PartList("discoball.deployed", "disco_ball", "assets/prefabs/voiceaudio/discoball/", 0));
		partList.Add(new PartList("discofloor.deployed", "disco_floor", "assets/prefabs/voiceaudio/discofloor/", 0));
		partList.Add(new PartList("laserlight.deployed", "laser_light", "assets/prefabs/voiceaudio/laserlight/", 0));
		partList.Add(new PartList("skull_fire_pit", "skull_fire_pit", "assets/prefabs/misc/halloween/skull_fire_pit/", 0));
		partList.Add(new PartList("skullspikes.deployed", "skull_spikes", "assets/prefabs/misc/halloween/skull spikes/", 0));
		partList.Add(new PartList("largecandleset", "candle_set_large", "assets/prefabs/misc/halloween/candles/", 0));
		partList.Add(new PartList("smallcandleset", "candle_set_small", "assets/prefabs/misc/halloween/candles/", 0));
		partList.Add(new PartList("frankensteintable.deployed", "franken_table", "assets/prefabs/deployable/frankensteintable/", 0));
		partList.Add(new PartList("wall.external.high.ice", "wall_ext_ice", "assets/prefabs/misc/xmas/icewalls/", 0));
		partList.Add(new PartList("icewall", "ice_wall_short", "assets/prefabs/misc/xmas/icewalls/", 0));
		partList.Add(new PartList("newyeargong.deployed", "new_year_gong", "assets/prefabs/misc/chinesenewyear/newyeargong/", 0));
		partList.Add(new PartList("industrial.wall.lamp.deployed", "industrial_wall_light", "assets/prefabs/misc/permstore/industriallight/", 0));
		partList.Add(new PartList("industrial.wall.lamp.green.deployed", "industrial_wall_light_green", "assets/prefabs/misc/permstore/industriallight/", 0));
		partList.Add(new PartList("industrial.wall.lamp.red.deployed", "industrial_wall_light_red", "assets/prefabs/misc/permstore/industriallight/", 0));
		partList.Add(new PartList("industrial.wall.lamp.blue.deployed", "industrial_wall_light_blue", "assets/prefabs/misc/permstore/industriallight/", 0));
		partList.Add(new PartList("industrial.wall.lamp.red.deployed", "industrial_wall_light_red", "assets/prefabs/misc/permstore/industriallight/", 0));
		partList.Add(new PartList("tomahasnowmobile", "snowmobile_tomaha", "assets/content/vehicles/snowmobiles/", 0));
		partList.Add(new PartList("soundlight.deployed", "sound_light", "assets/prefabs/voiceaudio/soundlight/", 0));
		partList.Add(new PartList("mining.pumpjack", "pumpjack", "assets/prefabs/deployable/oil jack/", 0));
		partList.Add(new PartList("gravestone.stone.deployed", "gravestone", "assets/prefabs/misc/halloween/deployablegravestone/", 0));
		partList.Add(new PartList("gravestone.wood.deployed", "wooden_cross", "assets/prefabs/misc/halloween/deployablegravestone/", 0));
		partList.Add(new PartList("doorgarland.deployed", "garland_doorway", "assets/prefabs/misc/xmas/doorgarland/", 0));
		partList.Add(new PartList("windowgarland.deployed", "garland_window", "assets/prefabs/misc/xmas/windowgarland/", 0));
		partList.Add(new PartList("double_doorgarland.deployed", "garland_frame", "assets/prefabs/misc/xmas/double_doorgarland/", 0));
		partList.Add(new PartList("electricfurnace.deployed", "electric_furnace", "assets/prefabs/deployable/playerioents/electricfurnace/", 0));
		partList.Add(new PartList("industrial_electric_furnace.deployed", "electric_furnace", "assets/prefabs/deployable/playerioents/electricfurnace/skins/industrial_electric_furnace/", 0));
		partList.Add(new PartList("industrialconveyor.deployed", "industrial_conveyor", "assets/prefabs/deployable/playerioents/industrialconveyor/", 0));
		partList.Add(new PartList("storageadaptor.deployed", "storage_adaptor", "assets/prefabs/deployable/playerioents/industrialadaptors/", 0));
		partList.Add(new PartList("industrialcrafter.deployed", "industrial_crafter", "assets/prefabs/deployable/playerioents/industrialcrafter/", 0));
		partList.Add(new PartList("industrialsplitter.deployed", "industrial_splitter", "assets/prefabs/deployable/playerioents/industrialsplitter/", 0));
		partList.Add(new PartList("industrialcombiner.deployed", "industrial_combiner", "assets/prefabs/deployable/playerioents/industrialcombiner/", 0));
		partList.Add(new PartList("drone.deployed", "drone", "assets/prefabs/deployable/drone/", 0));
		partList.Add(new PartList("cardreader", "card_reader", "assets/prefabs/io/electric/switches/", 0));
		partList.Add(new PartList("tugboat", "tugboat", "assets/content/vehicles/boats/tugboat/", 0));
		partList.Add(new PartList("storage_barrel_b", "storage_barrel_vertical", "assets/prefabs/misc/decor_dlc/storagebarrel/", 0));
		partList.Add(new PartList("storage_barrel_a", "storage_barrel_vertical", "assets/prefabs/misc/decor_dlc/storagebarrel/", 0));
		partList.Add(new PartList("abyss_barrel_vertical", "storage_barrel_vertical", "assets/prefabs/deployable/large wood storage/skins/abyss_dlc_large_wood_box/abyss_dlc_storage_vertical/", 0));
		partList.Add(new PartList("krieg_storage_vertical", "storage_barrel_vertical", "assets/prefabs/deployable/large wood storage/skins/warhammer_dlc_large_wood_box/krieg_storage_vertical/", 0));
		partList.Add(new PartList("industrial_storage_vertical", "storage_barrel_vertical", "assets/prefabs/deployable/large wood storage/skins/industrial_dlc/industrial_storage_vertical/", 0));
		partList.Add(new PartList("storage_barrel_c", "storage_barrel_horizontal", "assets/prefabs/misc/decor_dlc/storagebarrel/", 0));
		partList.Add(new PartList("abyss_barrel_horizontal", "storage_barrel_horizontal", "assets/prefabs/deployable/large wood storage/skins/abyss_dlc_large_wood_box/abyss_dlc_storage_horizontal/", 0));
		partList.Add(new PartList("industrial_storage_horizontal", "storage_barrel_horizontal", "assets/prefabs/deployable/large wood storage/skins/industrial_dlc/industrial_storage_horizontal/", 0));
		partList.Add(new PartList("krieg_storage_horizontal", "storage_barrel_horizontal", "assets/prefabs/deployable/large wood storage/skins/warhammer_dlc_large_wood_box/krieg_storage_horizontal/", 0));
		partList.Add(new PartList("weaponrack_wide.deployed", "weapon_rack_wide", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("weaponrack_tall.deployed", "weapon_rack_tall", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("weaponrack_horizontal.deployed", "weapon_rack_horizontal", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("weaponrack_stand.deployed", "weapon_rack_stand", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("electric.seismicsensor.deployed", "seismic_sensor", "assets/prefabs/deployable/playerioents/seismicsensor/", 0));
		partList.Add(new PartList("motorbike", "motorbike", "assets/content/vehicles/bikes/", 0));
		partList.Add(new PartList("electric.digitalclock.deployed", "digital_clock", "assets/prefabs/deployable/playerioents/digitalclock/", 0));
		partList.Add(new PartList("cardtable.deployed", "card_table", "assets/prefabs/deployable/card table/", 0));
		partList.Add(new PartList("blackjackmachine.caboose", "blackjack_table", "assets/content/vehicles/trains/caboose/blackjackmachine/", 0));
		partList.Add(new PartList("ballistagun.static.entity", "ballista", "assets/content/vehicles/siegeweapons/ballista/", 0));
		partList.Add(new PartList("beehive.deployed", "beehive", "assets/prefabs/deployable/beehive/", 0));
		partList.Add(new PartList("chickencoop.deployed", "chicken_coop", "assets/prefabs/deployable/chickencoop/", 0));
		partList.Add(new PartList("io.table.deployed", "engineering_workbench", "assets/prefabs/deployable/io research table/", 0));
		partList.Add(new PartList("cookingworkbench.deployed", "cooking_workbench", "assets/prefabs/deployable/cookingworkbench/", 0));
		partList.Add(new PartList("hopper.deployed", "hopper", "assets/prefabs/deployable/hopper/", 0));
		partList.Add(new PartList("plantpot.single.deployed", "single_plant_pot", "assets/prefabs/deployable/plant pots/", 0));
		partList.Add(new PartList("spikes.floor", "floor_spikes", "assets/prefabs/deployable/floor spikes/", 0));
		partList.Add(new PartList("bamboo_barrel", "bamboo_barrel", "assets/prefabs/deployable/large wood storage/skins/jungle_dlc_large_wood_box/", 0));
		partList.Add(new PartList("wicker_barrel", "wicker_barrel", "assets/prefabs/deployable/large wood storage/skins/jungle_dlc_large_wood_box/", 0));
		partList.Add(new PartList("weaponrack_single1.deployed", "bolts_single_item_rack", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("weaponrack_single2.deployed", "horseshoe_single_item_rack", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("weaponrack_single3.deployed", "horns_single_item_rack", "assets/prefabs/deployable/weaponracks/", 0));
		partList.Add(new PartList("fishtrophy.deployed", "fish_trophy", "assets/prefabs/misc/decor_dlc/huntingtrophy_fish/", 0));
		partList.Add(new PartList("huntingtrophysmall.deployed", "small_hunting_trophy", "assets/prefabs/misc/decor_dlc/huntingtrophy_small/", 0));
		partList.Add(new PartList("huntingtrophylarge.deployed", "large_hunting_trophy", "assets/prefabs/misc/decor_dlc/huntingtrophy_large/", 0));
		partList.Add(new PartList("torchholder.deployed", "torch_holder", "assets/prefabs/misc/decor_dlc/torchholder/", 0));
		partList.Add(new PartList("rockingchair.rockingchair3.deployed", "rocking_chair", "assets/prefabs/misc/decor_dlc/rockingchair/", 0));
		partList.Add(new PartList("rockingchair.rockingchair2.deployed", "rocking_chair", "assets/prefabs/misc/decor_dlc/rockingchair/", 0));
		partList.Add(new PartList("rockingchair.rockingchair1.deployed", "rocking_chair", "assets/prefabs/misc/decor_dlc/rockingchair/", 0));
		partList.Add(new PartList("door.double.hinged.bardoors", "frontier_bar_doors", "assets/prefabs/misc/decor_dlc/bardoors/", 0));
		partList.Add(new PartList("minifridge.deployed", "mini_fridge", "assets/prefabs/deployable/minifridge/", 0));
		partList.Add(new PartList("gamesroom.minifridge.deployed", "mini_fridge", "assets/prefabs/deployable/minifridge/skins/gamesroom_minifridge/", 0));
		partList.Add(new PartList("electric.wallcabinet.deployed", "wall_cabinet", "assets/prefabs/deployable/wall cabinet/", 0));
		partList.Add(new PartList("mannequin_deployed", "clothing_mannequin", "assets/prefabs/deployable/mannequin/", 0));
		partList.Add(new PartList("beanbag.seat.fabric.deployed", "beanbag", "assets/prefabs/deployable/chair/skins/cozy_beanbag_seat/", 0));
		partList.Add(new PartList("beanbag.seat.leather.deployed", "beanbag", "assets/prefabs/deployable/chair/skins/cozy_beanbag_seat/", 0));
		partList.Add(new PartList("electric.fluorescentlight.deployed", "fluorescent_light", "assets/prefabs/deployable/playerioents/lights/cozypack/fluorescentlights/", 0));
		partList.Add(new PartList("electric.fluorescentlight.ceiling.deployed", "ceiling_fluorescent_light", "assets/prefabs/deployable/playerioents/lights/cozypack/fluorescentlights/ceiling/", 0));
		partList.Add(new PartList("floor.ladder.hatch.toptier", "hatch_armored", "assets/prefabs/building/floor.ladder.hatch.toptier/", 0));
		partList.Add(new PartList("floor.triangle.ladder.hatch.toptier", "hatch_tri_armored", "assets/prefabs/building/floor.ladder.hatch.toptier/", 0));
		partList.Add(new PartList("electric.waterwheel", "water_wheel", "assets/prefabs/deployable/water wheel/", 0));
		partList.Add(new PartList("clantable.deployed", "clan_table", "assets/prefabs/deployable/clan table/", 0));
		partList.Add(new PartList("electric.spotlight.tripod.deployed", "spotlight_tripod", "assets/prefabs/deployable/playerioents/lights/cozypack/orientablespotlight/tripod/", 0));
		partList.Add(new PartList("electric.spotlight.deployed", "spotlight", "assets/prefabs/deployable/playerioents/lights/cozypack/orientablespotlight/", 0));
		partList.Add(new PartList("biofuel_generator.deployed", "biofuel_generator", "assets/prefabs/deployable/biofuel generator/", 0));
		partList.Add(new PartList("pooltable.deployed", "pool_table", "assets/prefabs/deployable/pooltable/", 0));
		partList.Add(new PartList("animalfence.deployed", "animal_fence", "assets/prefabs/deployable/animal fence/", 0));
		partList.Add(new PartList("animalfencegate.deployed", "animal_fence_gate", "assets/prefabs/deployable/animal fence/", 0));
		partList.Add(new PartList("mortarblue", "mortar_blue", "assets/prefabs/deployable/fireworks/", 0));
		partList.Add(new PartList("mortarchampagne", "mortar_champagne", "assets/prefabs/deployable/fireworks/", 0));
		partList.Add(new PartList("mortargreen", "mortar_green", "assets/prefabs/deployable/fireworks/", 0));
		partList.Add(new PartList("mortarorange", "mortar_orange", "assets/prefabs/deployable/fireworks/", 0));
		partList.Add(new PartList("mortarred", "mortar_red", "assets/prefabs/deployable/fireworks/", 0));
		partList.Add(new PartList("mortarviolet", "mortar_violet", "assets/prefabs/deployable/fireworks/", 0));
		for (int i = 0; i < partList.Count; i++)
		{
			string fname = partList[i].Fname;
			for (int j = 0; j < MGMT.inst.prefabList.Length; j++)
			{
				if (fname == MGMT.inst.prefabList[j].name)
				{
					partList[i].Id = j;
					break;
				}
			}
		}
	}
}
