using UnityEngine;

public class rocketDir : MonoBehaviour
{
	public Rigidbody rb;

	private Transform _transform;

	private void Start()
	{
		_transform = transform;
	}

	private void FixedUpdate()
	{
		if (rb.velocity.sqrMagnitude > 0.01f)
		{
			_transform.rotation = Quaternion.LookRotation(rb.velocity);
		}
	}
}
