using System.Collections;
using UnityEngine;

public class Wallpaper : MonoBehaviour
{
	public block owner;

	public MeshFilter mf1;

	public MeshFilter mf2;

	public Renderer rend1;

	public Renderer rend2;

	public int matId1;

	public int matId2;

	public void setup(block block, int id1, int id2)
	{
		owner = block;
		conditionalCheck();
		if (id1 > -2)
		{
			matId1 = id1;
			rend1.enabled = id1 != -1;
		}
		if (id2 > -2 && (bool)rend2)
		{
			matId2 = id2;
			rend2.enabled = id2 != -1;
		}
		if (owner.owner.selected)
		{
			setMaterial();
			StartCoroutine(waitForMaterial());
		}
		else
		{
			owner.owner.SetMaterial();
		}
	}

	private IEnumerator waitForMaterial()
	{
		yield return new WaitForSeconds(0.5f);
		if (owner.owner.selected)
		{
			setMaterialOther(BuilderSystem.inst.highLight);
		}
		else
		{
			owner.owner.SetMaterial();
		}
	}

	public void conditionalCheck()
	{
		if (owner.wallType == block.WallType.full)
		{
			wall.State state = (owner.conditional as wall).state;
			int num = 0;
			int num2 = 0;
			switch (state)
			{
			case wall.State.right:
				num = 1;
				num2 = 2;
				break;
			case wall.State.left:
				num = 2;
				num2 = 1;
				break;
			}
			mf1.sharedMesh = MGMT.inst.wallpaperMesh[num];
			mf2.sharedMesh = MGMT.inst.wallpaperMesh[num2];
		}
	}

	public void setMaterial()
	{
		int num = MGMT.inst.wallpaperMats.Length;
		if (matId1 > -1 && matId1 < num)
		{
			rend1.sharedMaterial = MGMT.inst.wallpaperMats[matId1];
		}
		if (matId2 > -1 && (bool)rend2 && matId2 < num)
		{
			rend2.sharedMaterial = MGMT.inst.wallpaperMats[matId2];
		}
	}

	public void setMaterialOther(Material mat)
	{
		rend1.sharedMaterial = mat;
		if ((bool)rend2)
		{
			rend2.sharedMaterial = mat;
		}
	}

	public void hide(bool state)
	{
		if (matId1 > -1)
		{
			rend1.enabled = !state;
		}
		if (matId2 > -1 && (bool)rend2)
		{
			rend2.enabled = !state;
		}
	}
}
