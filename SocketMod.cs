using UnityEngine;

public abstract class SocketMod : MonoBehaviour
{
	public Transform _transform;

	public BuilderPart owner;

	public string lastError;

	public virtual bool DoCheck()
	{
		return false;
	}

	public static BuilderPart GetColliderBp(Collider col)
	{
		BuilderPart component = col.transform.root.GetComponent<BuilderPart>();
		if ((bool)component)
		{
			return component;
		}
		return null;
	}
}
