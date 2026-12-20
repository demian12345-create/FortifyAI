using UnityEngine;
using UnityEngine.UI;

public class stairsFlipToggle : MonoBehaviour
{
	private bool flip;

	public GameObject stairsL;

	public GameObject stairsU;

	public RectTransform stairsLTransform;

	public RectTransform stairsUTransform;

	public Toggle[] stairToggles;

	public void stairsFlip()
	{
		flip = !flip;
		Vector3 localScale = stairsLTransform.localScale;
		localScale.x *= -1f;
		stairsLTransform.localScale = localScale;
		stairsUTransform.localScale = localScale;
		if (flip)
		{
			stairsL.name = "stairs_L_mirrored";
			stairsU.name = "stairs_U_mirrored";
		}
		else
		{
			stairsL.name = "stairs_L";
			stairsU.name = "stairs_U";
		}
		if (stairToggles[0].isOn)
		{
			BuilderSystem.inst.ChangePart(stairToggles[0].name);
		}
		if (stairToggles[1].isOn)
		{
			BuilderSystem.inst.ChangePart(stairToggles[1].name);
		}
	}
}
