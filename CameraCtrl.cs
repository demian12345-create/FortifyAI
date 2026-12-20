using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CameraCtrl : MonoBehaviour
{
	public enum Mode
	{
		free,
		third,
		ground,
		mount,
		ortho
	}

	public static CameraCtrl inst;

	public Mode mode;

	public static bool lvlCamMove;

	public bool screenshotMode;

	private bool rbMode;

	private float speed = 8f;

	private static int speedIndex = 1;

	public float[] speeds;

	public float[] shiftSpeeds;

	public Button[] speedButtons;

	public float lookMulti = 4f;

	private int yMax = 90;

	private int yMin = -90;

	private float turnRate = 10f;

	private static float xDeg = 0f;

	private static float yDeg = 0f;

	public static Ray mouseRay;

	private static Vector3 startPos;

	private static Quaternion startRot;

	private static Quaternion startRotP;

	public Camera cam;

	public Camera[] cams;

	private Vector3 dir;

	public Rigidbody rb;

	public LayerMask jumpMask;

	private Vector3 camColCenter;

	public bool climb;

	private bool jump;

	private bool crouch;

	public Toggle groundTog;

	public Toggle thridPersonTog;

	public Toggle orthoToggle;

	public Slider orthoZoomSlider;

	public Toggle hideTerrainTog;

	public Toggle walkingToggle;

	public Toggle miniToggle;

	public RectTransform speedPanelRT;

	public CapsuleCollider camCol;

	public static GameObject jointChild;

	public MiniCopter miniCopter;

	public static avatar avatar;

	public CharacterJoint joint;

	public Transform tf;

	public static Transform parent;

	public Transform fireFrom;

	private Transform head;

	private bool Crouch
	{
		get
		{
			return crouch;
		}
		set
		{
			crouch = value;
			if (crouch)
			{
				rb.isKinematic = true;
				camCol.height = 0.3f;
				camCol.center = camColCenter + new Vector3(0f, 0.1f, 0f);
				rb.isKinematic = false;
			}
			else
			{
				camCol.height = 0.55f;
				camCol.center = camColCenter;
			}
		}
	}

	private void Awake()
	{
		inst = this;
	}

	private void Start()
	{
		tf = transform;
		parent = tf.parent;
		rb = parent.GetComponent<Rigidbody>();
		setRotation();
		speedButtons[speedIndex].onClick.Invoke();
		startPos = parent.position;
		startRotP = parent.rotation;
		startRot = tf.localRotation;
		fireFrom = tf.GetChild(0);
		camCol = parent.GetComponent<CapsuleCollider>();
		camColCenter = camCol.center;
		StartCoroutine(showSpeed(2f));
	}

	public void changeMode(int index)
	{
		Mode mode = this.mode;
		this.mode = (Mode)index;
		if (this.mode == mode)
		{
			this.mode = Mode.free;
		}
		if (infoSpotPanel.inst.infoPanel.activeSelf)
		{
			infoSpotPanel.inst.exit();
		}
		if (mode == Mode.ground)
		{
			groundMode();
		}
		if (mode == Mode.third)
		{
			thirdMode();
		}
		if (mode == Mode.mount)
		{
			miniToggle.SetIsOnWithoutNotify(value: false);
			miniCopter.dismount();
		}
		if (mode == Mode.ortho)
		{
			orthoMode();
		}
		if (this.mode == Mode.ground)
		{
			groundMode();
		}
		if (this.mode == Mode.third)
		{
			thirdMode();
		}
		if (this.mode == Mode.mount)
		{
			miniToggle.SetIsOnWithoutNotify(value: true);
			miniCopter.mount();
		}
		if (this.mode == Mode.ortho)
		{
			orthoMode();
		}
	}

	private void Update()
	{
		mouseRay = cam.ScreenPointToRay(Input.mousePosition);
		if (Inputs.map.WalkMode.WasPressedThisFrame())
		{
			changeMode(2);
		}
		else
		{
			if (mode == Mode.mount)
			{
				return;
			}
			if (Inputs.map.CameraRotate.IsPressed())
			{
				Vector2 vector = Inputs.map.MouseLook.ReadValue<Vector2>() * 0.1f * lookMulti;
				xDeg += vector.x;
				if (!Options.invertY)
				{
					yDeg -= vector.y;
				}
				else
				{
					yDeg += vector.y;
				}
				yDeg = ClampAngle(yDeg, yMin, yMax);
				if (!rbMode)
				{
					parent.rotation = Quaternion.Slerp(parent.rotation, Quaternion.Euler(0f, xDeg, 0f), Time.deltaTime * turnRate);
				}
				tf.localRotation = Quaternion.Slerp(tf.localRotation, Quaternion.Euler(yDeg, 0f, 0f), Time.deltaTime * turnRate);
			}
			speed = speeds[speedIndex];
			if (Inputs.map.ZoomTo.WasPressedThisFrame() && !cam.orthographic)
			{
				zoom();
				return;
			}
			if (Inputs.map.Speed1.WasPressedThisFrame())
			{
				speedButtons[0].onClick.Invoke();
				StartCoroutine(showSpeed(1f));
			}
			if (Inputs.map.Speed2.WasPressedThisFrame())
			{
				speedButtons[1].onClick.Invoke();
				StartCoroutine(showSpeed(1f));
			}
			if (Inputs.map.Speed3.WasPressedThisFrame())
			{
				speedButtons[2].onClick.Invoke();
				StartCoroutine(showSpeed(1f));
			}
			if (Inputs.map.SpeedBoost.IsPressed() && !rbMode)
			{
				speed = shiftSpeeds[speedIndex];
			}
			dir = default;
			if (Inputs.map.Left.IsPressed())
			{
				dir.x--;
			}
			if (Inputs.map.Right.IsPressed())
			{
				dir.x++;
			}
			if (mode == Mode.ground)
			{
				groundUpdate();
				return;
			}
			if (cam.orthographic)
			{
				orthoUpdate();
			}
			else
			{
				bool flag = Inputs.map.LevelMovement.IsPressed();
				if ((lvlCamMove && !flag) || (!lvlCamMove & flag))
				{
					if (rbMode)
					{
						if (Inputs.map.Forward.IsPressed())
						{
							dir += tf.InverseTransformDirection(parent.forward) * 1f;
						}
						if (Inputs.map.Back.IsPressed())
						{
							dir += tf.InverseTransformDirection(parent.forward) * -1f;
						}
					}
					else
					{
						if (Inputs.map.Forward.IsPressed())
						{
							parent.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
						}
						if (Inputs.map.Back.IsPressed())
						{
							parent.Translate(Vector3.back * speed * Time.deltaTime, Space.Self);
						}
					}
				}
				else
				{
					if (Inputs.map.Forward.IsPressed())
					{
						dir.z++;
					}
					if (Inputs.map.Back.IsPressed())
					{
						dir.z--;
					}
				}
				if (!rbMode && !RectSelection.isSelecting)
				{
					if (Inputs.map.UpJump.IsPressed())
					{
						parent.Translate(Vector3.up * speed * Time.deltaTime, Space.World);
					}
					if (Inputs.map.DownCrouch.IsPressed())
					{
						parent.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
					}
				}
			}
			if (!rbMode)
			{
				dir = dir * speed * Time.deltaTime;
				parent.Translate(dir, tf);
				return;
			}
			if (Inputs.map.UpJump.IsPressed())
			{
				dir += tf.InverseTransformDirection(Vector3.up) * 1f;
			}
			if (Inputs.map.DownCrouch.IsPressed())
			{
				dir += tf.InverseTransformDirection(Vector3.up) * -1f;
			}
			if (mode == Mode.third && (bool)head)
			{
				headTilt();
			}
		}
	}

	private void FixedUpdate()
	{
		if (mode == Mode.mount || !rbMode)
		{
			return;
		}
		Quaternion rot = Quaternion.Lerp(rb.rotation, Quaternion.Euler(0f, xDeg, 0f), Time.fixedDeltaTime * turnRate);
		rb.MoveRotation(rot);
		if (mode == Mode.ground)
		{
			Vector3 velocity = parent.TransformDirection(dir * speed);
			if (!climb)
			{
				velocity.y = rb.velocity.y;
			}
			rb.velocity = velocity;
		}
		else
		{
			rb.velocity = tf.TransformDirection(dir * speed);
		}
	}

	public void groundMode()
	{
		parent.GetComponent<CapsuleCollider>();
		walkingToggle.SetIsOnWithoutNotify(mode == Mode.ground);
		if (mode == Mode.ground)
		{
			groundTog.SetIsOnWithoutNotify(value: true);
			popUp.inst.message("not simulating rust movement");
			jointChild = Object.Instantiate(Resources.Load("game/emptyRigidbody"), tf.position, Quaternion.identity) as GameObject;
			joint.connectedBody = jointChild.GetComponent<Rigidbody>();
			rb.useGravity = true;
			rb.isKinematic = false;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			rbMode = true;
			jump = false;
			return;
		}
		groundTog.SetIsOnWithoutNotify(value: false);
		camCol.height = 0.6f;
		rb.useGravity = false;
		rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
		rb.isKinematic = true;
		rbMode = false;
		climb = false;
		if ((bool)jointChild)
		{
			Object.Destroy(jointChild);
		}
		joint.connectedBody = null;
	}

	private void groundUpdate()
	{
		speed = speeds[0];
		if (Inputs.map.SpeedBoost.IsPressed() && !crouch && !jump && !climb)
		{
			speed += 2f;
		}
		if (Inputs.map.Forward.IsPressed())
		{
			dir.z++;
		}
		if (Inputs.map.Back.IsPressed())
		{
			dir.z--;
		}
		if (Inputs.map.UpJump.WasPressedThisFrame())
		{
			jump = true;
			float y = camCol.center.y - camCol.height * 0.5f;
			if (Physics.OverlapSphere(tf.position + new Vector3(0f, y, 0f), 0.05f, jumpMask).Length != 0)
			{
				rb.AddForce(Vector3.up * 17f, ForceMode.Impulse);
			}
		}
		else
		{
			jump = false;
		}
		if (!crouch && Inputs.map.DownCrouch.IsPressed())
		{
			Crouch = true;
		}
		if (crouch && Inputs.map.DownCrouch.WasCompletedThisFrame())
		{
			Crouch = false;
		}
		if (climb && !jump)
		{
			if (Inputs.map.Forward.IsPressed())
			{
				dir.y++;
			}
			if (Inputs.map.Back.IsPressed())
			{
				dir.y--;
			}
		}
	}

	public void orthoMode()
	{
		if (mode == Mode.ortho)
		{
			orthoToggle.SetIsOnWithoutNotify(value: true);
			orthoZoomSlider.transform.parent.gameObject.SetActive(value: true);
			RenderSettings.fog = false;
			Vector3 position = parent.transform.position;
			float y = Mathf.Clamp(position.y, 10f, 20f);
			parent.transform.position = new Vector3(position.x, y, position.z);
			cam.nearClipPlane = -35f;
			yMin = 20;
			cam.orthographic = true;
		}
		else
		{
			orthoToggle.SetIsOnWithoutNotify(value: false);
			orthoZoomSlider.transform.parent.gameObject.SetActive(value: false);
			RenderSettings.fog = true;
			cam.nearClipPlane = 0.05f;
			yMin = -90;
			cam.orthographic = false;
		}
	}

	private void orthoUpdate()
	{
		if (Inputs.map.Forward.IsPressed())
		{
			parent.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
		}
		if (Inputs.map.Back.IsPressed())
		{
			parent.Translate(Vector3.back * speed * Time.deltaTime, Space.Self);
		}
		float num = 0f;
		if (Inputs.map.UpJump.IsPressed())
		{
			num += 0.1f;
		}
		if (Inputs.map.DownCrouch.IsPressed())
		{
			num -= 0.1f;
		}
		if (num != 0f)
		{
			num = cam.orthographicSize + num;
			cam.orthographicSize = Mathf.Clamp(num, 1f, 12f);
			orthoZoomSlider.value = cam.orthographicSize;
		}
	}

	public void thirdMode()
	{
		cam.enabled = false;
		if (mode == Mode.third)
		{
			thridPersonTog.SetIsOnWithoutNotify(value: true);
			cams[1].gameObject.SetActive(value: true);
			cam = cams[1];
			enableAvatar(option: false);
			rbMode = true;
			rb.isKinematic = false;
		}
		else
		{
			thridPersonTog.SetIsOnWithoutNotify(value: false);
			cams[1].gameObject.SetActive(value: false);
			cam = cams[0];
			Object.Destroy(jointChild);
			joint.connectedBody = null;
			head = null;
			rbMode = false;
			rb.isKinematic = true;
			fireFrom = tf.GetChild(0);
		}
		cam.enabled = true;
	}

	public void enableAvatar(bool option)
	{
		if (option && jointChild != null)
		{
			Object.Destroy(jointChild);
		}
		jointChild = Object.Instantiate(MGMT.inst.avatars3rd[Options.avatarIndex], tf.position - new Vector3(0f, 0.23f, 0f), Quaternion.identity);
		jointChild.transform.Rotate(0f, tf.eulerAngles.y, 0f);
		joint.connectedBody = jointChild.GetComponent<Rigidbody>();
		avatar = jointChild.GetComponent<avatar>();
		head = avatar.head;
		avatar.swapPlayerItems(Stability.inst.raidMode);
		fireFrom = avatar.cannon.transform;
	}

	private void headTilt()
	{
		if (Stability.inst.raidMode)
		{
			Vector3 forward = cam.ScreenToWorldPoint(new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, 10f)) - fireFrom.position;
			Quaternion localRotation = Quaternion.Inverse(jointChild.transform.rotation) * Quaternion.LookRotation(forward);
			Vector3 eulerAngles = localRotation.eulerAngles;
			localRotation.eulerAngles = new Vector3(ClampHead(eulerAngles.x, -60f, 60f), ClampHead(eulerAngles.y, -20f, 20f), 0f);
			fireFrom.localRotation = localRotation;
		}
		Vector3 forward2 = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f)) - head.position;
		Quaternion b = Quaternion.Inverse(parent.rotation) * Quaternion.LookRotation(forward2);
		b.eulerAngles = new Vector3(ClampHead(b.eulerAngles.x, -30f, 30f), ClampHead(b.eulerAngles.y, -40f, 40f), b.eulerAngles.z);
		b = Quaternion.Lerp(head.localRotation, b, 0.1f);
		head.localRotation = b;
	}

	public void setlookMulti(float val)
	{
		if (val == 0f)
		{
			lookMulti = 1f;
		}
		else
		{
			lookMulti = val / 10f * 6f + 1f;
		}
	}

	public static void resetTransform()
	{
		parent.position = startPos;
		parent.rotation = startRotP;
		BuilderSystem.inst._transform.localRotation = startRot;
		setRotation();
	}

	public static void setRotation()
	{
		xDeg = parent.rotation.eulerAngles.y;
		yDeg = parent.GetChild(0).localRotation.eulerAngles.x;
	}

	public static void lookAt(Vector3 pos)
	{
		Vector3 forward = pos - parent.position;
		forward.y = 0f;
		parent.rotation = Quaternion.LookRotation(forward, Vector3.up);
		forward = pos - parent.position;
		float x = Vector3.Angle(forward, parent.forward);
		parent.GetChild(0).localRotation = Quaternion.Euler(x, 0f, 0f);
	}

	public void speedSelect(int index)
	{
		speedIndex = index;
		speed = speeds[index];
	}

	private static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public void cursorLockMode()
	{
		Cursor.lockState = CursorLockMode.Locked;
	}

	public void speedPanel(bool expand)
	{
		speedPanelRT.transform.GetChild(0).gameObject.SetActive(expand);
	}

	public void zoom()
	{
		if (Physics.Raycast(mouseRay, out var hitInfo, 250f) && hitInfo.transform.gameObject.layer != LayerMask.NameToLayer("camera"))
		{
			if (cam.orthographic)
			{
				parent.position = new Vector3(hitInfo.point.x, parent.position.y, hitInfo.point.z);
				return;
			}
			float num = Vector3.Distance(tf.position, hitInfo.point);
			lookAt(hitInfo.point);
			parent.position = Vector3.MoveTowards(parent.position, hitInfo.point, num - 5f);
			setRotation();
		}
	}

	public void hideTerrain()
	{
		if (sceneSettings.inst.terrain != null)
		{
			bool flag = sceneSettings.inst.terrain.isActiveAndEnabled;
			sceneSettings.inst.terrain.enabled = !flag;
			if ((bool)sceneSettings.inst.water)
			{
				sceneSettings.inst.water.SetActive(!flag);
			}
		}
	}

	private float ClampHead(float angle, float min, float max)
	{
		if (angle < 90f || angle > 270f)
		{
			if (angle > 180f)
			{
				angle -= 360f;
			}
			if (max > 180f)
			{
				max -= 360f;
			}
			if (min > 180f)
			{
				min -= 360f;
			}
		}
		angle = Mathf.Clamp(angle, min, max);
		if (angle < 0f)
		{
			angle += 360f;
		}
		return angle;
	}

	private IEnumerator showSpeed(float time)
	{
		speedPanel(expand: true);
		yield return new WaitForSeconds(time);
		speedPanel(expand: false);
	}
}
