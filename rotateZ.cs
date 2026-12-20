using UnityEngine;

public class rotateZ : MonoBehaviour
{
	private Transform t;

	public float speed;

	private void Awake()
	{
		t = transform;
	}

	private void Update()
	{
		t.Rotate(0f, 0f, speed * Time.deltaTime);
	}
}
