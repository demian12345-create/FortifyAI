using UnityEngine;

public class FlyCamera : MonoBehaviour
{
	private float mainSpeed = 10f;

	private float shiftAdd = 250f;

	private float maxShift = 1000f;

	private float camSens = 0.25f;

	private Vector3 lastMouse = new Vector3(255f, 255f, 255f);

	private float totalRun = 1f;

	private void Update()
	{
		lastMouse = Input.mousePosition - lastMouse;
		lastMouse = new Vector3((0f - lastMouse.y) * camSens, lastMouse.x * camSens, 0f);
		lastMouse = new Vector3(transform.eulerAngles.x + lastMouse.x, transform.eulerAngles.y + lastMouse.y, 0f);
		transform.eulerAngles = lastMouse;
		lastMouse = Input.mousePosition;
		Vector3 vector = GetBaseInput();
		if (Input.GetKey(KeyCode.LeftShift))
		{
			totalRun += Time.deltaTime;
			vector = vector * totalRun * shiftAdd;
			vector.x = Mathf.Clamp(vector.x, 0f - maxShift, maxShift);
			vector.y = Mathf.Clamp(vector.y, 0f - maxShift, maxShift);
			vector.z = Mathf.Clamp(vector.z, 0f - maxShift, maxShift);
		}
		else
		{
			totalRun = Mathf.Clamp(totalRun * 0.5f, 1f, 1000f);
			vector *= mainSpeed;
		}
		vector *= Time.deltaTime;
		Vector3 position = transform.position;
		if (Input.GetKey(KeyCode.Space))
		{
			transform.Translate(vector);
			position.x = transform.position.x;
			position.z = transform.position.z;
			transform.position = position;
		}
		else
		{
			transform.Translate(vector);
		}
	}

	private Vector3 GetBaseInput()
	{
		return default;
	}
}
