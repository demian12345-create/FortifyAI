using UnityEngine;

public class lockRotation : MonoBehaviour
{
	private float locked;

	private void Awake()
	{
		locked = transform.rotation.x;
	}

	private void LateUpdate()
	{
		transform.rotation = Quaternion.Euler(locked, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
	}
}
