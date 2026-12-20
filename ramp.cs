using UnityEngine;

public class ramp : ConditionalCheck
{
	private bool high = true;

	public MeshFilter mf;

	public MeshCollider meshCollider;

	public GameObject centerCollider;

	public override void RunCheck()
	{
		if (!centerCollider.activeSelf)
		{
			centerCollider.SetActive(value: true);
		}
		socket socketNamed = block.GetSocketNamed("male mid 1");
		high = socketNamed.connections.Count == 0;
		setMesh();
	}

	public override void setMesh()
	{
		Mesh mesh = null;
		Mesh mesh2 = null;
		int tier = block.owner.tier;
		if (high)
		{
			mesh = MGMT.inst.rampHigh[tier];
			mesh2 = MGMT.inst.rampHighCol[tier];
		}
		else
		{
			mesh = MGMT.inst.rampLow[tier];
			mesh2 = MGMT.inst.rampLowCol[tier];
		}
		if (!(mf.sharedMesh == mesh))
		{
			mf.sharedMesh = mesh;
			meshCollider.sharedMesh = mesh2;
		}
	}
}
