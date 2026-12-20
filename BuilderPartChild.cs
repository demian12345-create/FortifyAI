using UnityEngine;

public class BuilderPartChild : MonoBehaviour
{
	[Header("SET LAYER TO IGNORE, SET IN DEPLOY SCRIPT ")]
	public BuilderPart bp;

	private void OnMouseEnter()
	{
		bp.MouseEnter();
	}

	private void OnMouseOver()
	{
		bp.MouseOver();
	}

	private void OnMouseDown()
	{
		bp.MouseDown();
	}

	private void OnMouseExit()
	{
		bp.MouseExit();
	}
}
