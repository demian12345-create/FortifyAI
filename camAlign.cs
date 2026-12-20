using UnityEngine;

public class camAlign : MonoBehaviour
{
	public Transform _transform;

	private void FixedUpdate()
	{
		_transform.rotation = camAlignStatic.camRot;
	}
}
