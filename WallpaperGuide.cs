using UnityEngine;

public class WallpaperGuide : MonoBehaviour
{
	public Transform _transform;

	public Renderer rend1;

	public Renderer rend2;

	private void Start()
	{
		_transform = transform;
	}

	private void OnEnable()
	{
		_transform.position = Vector3.zero;
	}

	private void OnDisable()
	{
		_transform.position = Vector3.zero;
	}
}
