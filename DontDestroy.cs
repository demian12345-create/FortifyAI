using UnityEngine;

public class DontDestroy : MonoBehaviour
{
	private bool start;

	private void Awake()
	{
		if (start)
		{
			Object.Destroy(gameObject);
			return;
		}
		start = true;
		Object.DontDestroyOnLoad(this);
	}
}
