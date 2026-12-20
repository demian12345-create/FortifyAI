using UnityEngine;

public class VisualRange : MonoBehaviour
{
	public enum Type
	{
		bag,
		device,
		turret,
		trap,
		comfort,
		workbench,
		placement
	}

	public bool visable;

	public Renderer rend;

	public Renderer rend2;

	public Type type;
}
