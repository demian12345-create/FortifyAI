using UnityEngine;
using UnityEngine.InputSystem;

public class JumpController : MonoBehaviour
{
	private Actions gameActions;

	private Rigidbody rb;

	private void OnEnable()
	{
		gameActions.controls.Left.started += DoJump;
		gameActions.controls.Enable();
		rb = GetComponent<Rigidbody>();
	}

	private void DoJump(InputAction.CallbackContext obj)
	{
		rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
	}
}
