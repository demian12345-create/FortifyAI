using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class Actions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct ControlsActions(Actions wrapper)
	{
		private Actions m_Wrapper = wrapper;

		public InputAction Left => m_Wrapper.m_controls_Left;

		public InputAction Right => m_Wrapper.m_controls_Right;

		public InputAction Forward => m_Wrapper.m_controls_Forward;

		public InputAction Back => m_Wrapper.m_controls_Back;

		public InputAction UpJump => m_Wrapper.m_controls_UpJump;

		public InputAction DownCrouch => m_Wrapper.m_controls_DownCrouch;

		public InputAction CameraRotate => m_Wrapper.m_controls_CameraRotate;

		public InputAction SpeedBoost => m_Wrapper.m_controls_SpeedBoost;

		public InputAction Speed1 => m_Wrapper.m_controls_Speed1;

		public InputAction Speed2 => m_Wrapper.m_controls_Speed2;

		public InputAction Speed3 => m_Wrapper.m_controls_Speed3;

		public InputAction ZoomTo => m_Wrapper.m_controls_ZoomTo;

		public InputAction LevelMovement => m_Wrapper.m_controls_LevelMovement;

		public InputAction VehicleFreeLook => m_Wrapper.m_controls_VehicleFreeLook;

		public InputAction Fire => m_Wrapper.m_controls_Fire;

		public InputAction WalkMode => m_Wrapper.m_controls_WalkMode;

		public InputAction Remove => m_Wrapper.m_controls_Remove;

		public InputAction SwapGroupPart => m_Wrapper.m_controls_SwapGroupPart;

		public InputAction PartRotateRight => m_Wrapper.m_controls_PartRotateRight;

		public InputAction PartRotateLeft => m_Wrapper.m_controls_PartRotateLeft;

		public InputAction BuildPlaceModes => m_Wrapper.m_controls_BuildPlaceModes;

		public InputAction HalfHeightMode => m_Wrapper.m_controls_HalfHeightMode;

		public InputAction HideFloors => m_Wrapper.m_controls_HideFloors;

		public InputAction HideFloorsUp => m_Wrapper.m_controls_HideFloorsUp;

		public InputAction HideFloorDown => m_Wrapper.m_controls_HideFloorDown;

		public InputAction PartPicker => m_Wrapper.m_controls_PartPicker;

		public InputAction ExtendMode => m_Wrapper.m_controls_ExtendMode;

		public InputAction WiringMode => m_Wrapper.m_controls_WiringMode;

		public InputAction EditMode => m_Wrapper.m_controls_EditMode;

		public InputAction Menu => m_Wrapper.m_controls_Menu;

		public InputAction QuickMenu => m_Wrapper.m_controls_QuickMenu;

		public InputAction RectangleSelect => m_Wrapper.m_controls_RectangleSelect;

		public InputAction Symmetry => m_Wrapper.m_controls_Symmetry;

		public InputAction ResourceCount => m_Wrapper.m_controls_ResourceCount;

		public InputAction Scroll => m_Wrapper.m_controls_Scroll;

		public InputAction MouseLook => m_Wrapper.m_controls_MouseLook;

		public bool enabled => Get().enabled;

		public InputActionMap Get()
		{
			return m_Wrapper.m_controls;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(ControlsActions set)
		{
			return set.Get();
		}

		public void AddCallbacks(IControlsActions instance)
		{
			if (instance != null && !m_Wrapper.m_ControlsActionsCallbackInterfaces.Contains(instance))
			{
				m_Wrapper.m_ControlsActionsCallbackInterfaces.Add(instance);
				Left.started += instance.OnLeft;
				Left.performed += instance.OnLeft;
				Left.canceled += instance.OnLeft;
				Right.started += instance.OnRight;
				Right.performed += instance.OnRight;
				Right.canceled += instance.OnRight;
				Forward.started += instance.OnForward;
				Forward.performed += instance.OnForward;
				Forward.canceled += instance.OnForward;
				Back.started += instance.OnBack;
				Back.performed += instance.OnBack;
				Back.canceled += instance.OnBack;
				UpJump.started += instance.OnUpJump;
				UpJump.performed += instance.OnUpJump;
				UpJump.canceled += instance.OnUpJump;
				DownCrouch.started += instance.OnDownCrouch;
				DownCrouch.performed += instance.OnDownCrouch;
				DownCrouch.canceled += instance.OnDownCrouch;
				CameraRotate.started += instance.OnCameraRotate;
				CameraRotate.performed += instance.OnCameraRotate;
				CameraRotate.canceled += instance.OnCameraRotate;
				SpeedBoost.started += instance.OnSpeedBoost;
				SpeedBoost.performed += instance.OnSpeedBoost;
				SpeedBoost.canceled += instance.OnSpeedBoost;
				Speed1.started += instance.OnSpeed1;
				Speed1.performed += instance.OnSpeed1;
				Speed1.canceled += instance.OnSpeed1;
				Speed2.started += instance.OnSpeed2;
				Speed2.performed += instance.OnSpeed2;
				Speed2.canceled += instance.OnSpeed2;
				Speed3.started += instance.OnSpeed3;
				Speed3.performed += instance.OnSpeed3;
				Speed3.canceled += instance.OnSpeed3;
				ZoomTo.started += instance.OnZoomTo;
				ZoomTo.performed += instance.OnZoomTo;
				ZoomTo.canceled += instance.OnZoomTo;
				LevelMovement.started += instance.OnLevelMovement;
				LevelMovement.performed += instance.OnLevelMovement;
				LevelMovement.canceled += instance.OnLevelMovement;
				VehicleFreeLook.started += instance.OnVehicleFreeLook;
				VehicleFreeLook.performed += instance.OnVehicleFreeLook;
				VehicleFreeLook.canceled += instance.OnVehicleFreeLook;
				Fire.started += instance.OnFire;
				Fire.performed += instance.OnFire;
				Fire.canceled += instance.OnFire;
				WalkMode.started += instance.OnWalkMode;
				WalkMode.performed += instance.OnWalkMode;
				WalkMode.canceled += instance.OnWalkMode;
				Remove.started += instance.OnRemove;
				Remove.performed += instance.OnRemove;
				Remove.canceled += instance.OnRemove;
				SwapGroupPart.started += instance.OnSwapGroupPart;
				SwapGroupPart.performed += instance.OnSwapGroupPart;
				SwapGroupPart.canceled += instance.OnSwapGroupPart;
				PartRotateRight.started += instance.OnPartRotateRight;
				PartRotateRight.performed += instance.OnPartRotateRight;
				PartRotateRight.canceled += instance.OnPartRotateRight;
				PartRotateLeft.started += instance.OnPartRotateLeft;
				PartRotateLeft.performed += instance.OnPartRotateLeft;
				PartRotateLeft.canceled += instance.OnPartRotateLeft;
				BuildPlaceModes.started += instance.OnBuildPlaceModes;
				BuildPlaceModes.performed += instance.OnBuildPlaceModes;
				BuildPlaceModes.canceled += instance.OnBuildPlaceModes;
				HalfHeightMode.started += instance.OnHalfHeightMode;
				HalfHeightMode.performed += instance.OnHalfHeightMode;
				HalfHeightMode.canceled += instance.OnHalfHeightMode;
				HideFloors.started += instance.OnHideFloors;
				HideFloors.performed += instance.OnHideFloors;
				HideFloors.canceled += instance.OnHideFloors;
				HideFloorsUp.started += instance.OnHideFloorsUp;
				HideFloorsUp.performed += instance.OnHideFloorsUp;
				HideFloorsUp.canceled += instance.OnHideFloorsUp;
				HideFloorDown.started += instance.OnHideFloorDown;
				HideFloorDown.performed += instance.OnHideFloorDown;
				HideFloorDown.canceled += instance.OnHideFloorDown;
				PartPicker.started += instance.OnPartPicker;
				PartPicker.performed += instance.OnPartPicker;
				PartPicker.canceled += instance.OnPartPicker;
				ExtendMode.started += instance.OnExtendMode;
				ExtendMode.performed += instance.OnExtendMode;
				ExtendMode.canceled += instance.OnExtendMode;
				WiringMode.started += instance.OnWiringMode;
				WiringMode.performed += instance.OnWiringMode;
				WiringMode.canceled += instance.OnWiringMode;
				EditMode.started += instance.OnEditMode;
				EditMode.performed += instance.OnEditMode;
				EditMode.canceled += instance.OnEditMode;
				Menu.started += instance.OnMenu;
				Menu.performed += instance.OnMenu;
				Menu.canceled += instance.OnMenu;
				QuickMenu.started += instance.OnQuickMenu;
				QuickMenu.performed += instance.OnQuickMenu;
				QuickMenu.canceled += instance.OnQuickMenu;
				RectangleSelect.started += instance.OnRectangleSelect;
				RectangleSelect.performed += instance.OnRectangleSelect;
				RectangleSelect.canceled += instance.OnRectangleSelect;
				Symmetry.started += instance.OnSymmetry;
				Symmetry.performed += instance.OnSymmetry;
				Symmetry.canceled += instance.OnSymmetry;
				ResourceCount.started += instance.OnResourceCount;
				ResourceCount.performed += instance.OnResourceCount;
				ResourceCount.canceled += instance.OnResourceCount;
				Scroll.started += instance.OnScroll;
				Scroll.performed += instance.OnScroll;
				Scroll.canceled += instance.OnScroll;
				MouseLook.started += instance.OnMouseLook;
				MouseLook.performed += instance.OnMouseLook;
				MouseLook.canceled += instance.OnMouseLook;
			}
		}

		private void UnregisterCallbacks(IControlsActions instance)
		{
			Left.started -= instance.OnLeft;
			Left.performed -= instance.OnLeft;
			Left.canceled -= instance.OnLeft;
			Right.started -= instance.OnRight;
			Right.performed -= instance.OnRight;
			Right.canceled -= instance.OnRight;
			Forward.started -= instance.OnForward;
			Forward.performed -= instance.OnForward;
			Forward.canceled -= instance.OnForward;
			Back.started -= instance.OnBack;
			Back.performed -= instance.OnBack;
			Back.canceled -= instance.OnBack;
			UpJump.started -= instance.OnUpJump;
			UpJump.performed -= instance.OnUpJump;
			UpJump.canceled -= instance.OnUpJump;
			DownCrouch.started -= instance.OnDownCrouch;
			DownCrouch.performed -= instance.OnDownCrouch;
			DownCrouch.canceled -= instance.OnDownCrouch;
			CameraRotate.started -= instance.OnCameraRotate;
			CameraRotate.performed -= instance.OnCameraRotate;
			CameraRotate.canceled -= instance.OnCameraRotate;
			SpeedBoost.started -= instance.OnSpeedBoost;
			SpeedBoost.performed -= instance.OnSpeedBoost;
			SpeedBoost.canceled -= instance.OnSpeedBoost;
			Speed1.started -= instance.OnSpeed1;
			Speed1.performed -= instance.OnSpeed1;
			Speed1.canceled -= instance.OnSpeed1;
			Speed2.started -= instance.OnSpeed2;
			Speed2.performed -= instance.OnSpeed2;
			Speed2.canceled -= instance.OnSpeed2;
			Speed3.started -= instance.OnSpeed3;
			Speed3.performed -= instance.OnSpeed3;
			Speed3.canceled -= instance.OnSpeed3;
			ZoomTo.started -= instance.OnZoomTo;
			ZoomTo.performed -= instance.OnZoomTo;
			ZoomTo.canceled -= instance.OnZoomTo;
			LevelMovement.started -= instance.OnLevelMovement;
			LevelMovement.performed -= instance.OnLevelMovement;
			LevelMovement.canceled -= instance.OnLevelMovement;
			VehicleFreeLook.started -= instance.OnVehicleFreeLook;
			VehicleFreeLook.performed -= instance.OnVehicleFreeLook;
			VehicleFreeLook.canceled -= instance.OnVehicleFreeLook;
			Fire.started -= instance.OnFire;
			Fire.performed -= instance.OnFire;
			Fire.canceled -= instance.OnFire;
			WalkMode.started -= instance.OnWalkMode;
			WalkMode.performed -= instance.OnWalkMode;
			WalkMode.canceled -= instance.OnWalkMode;
			Remove.started -= instance.OnRemove;
			Remove.performed -= instance.OnRemove;
			Remove.canceled -= instance.OnRemove;
			SwapGroupPart.started -= instance.OnSwapGroupPart;
			SwapGroupPart.performed -= instance.OnSwapGroupPart;
			SwapGroupPart.canceled -= instance.OnSwapGroupPart;
			PartRotateRight.started -= instance.OnPartRotateRight;
			PartRotateRight.performed -= instance.OnPartRotateRight;
			PartRotateRight.canceled -= instance.OnPartRotateRight;
			PartRotateLeft.started -= instance.OnPartRotateLeft;
			PartRotateLeft.performed -= instance.OnPartRotateLeft;
			PartRotateLeft.canceled -= instance.OnPartRotateLeft;
			BuildPlaceModes.started -= instance.OnBuildPlaceModes;
			BuildPlaceModes.performed -= instance.OnBuildPlaceModes;
			BuildPlaceModes.canceled -= instance.OnBuildPlaceModes;
			HalfHeightMode.started -= instance.OnHalfHeightMode;
			HalfHeightMode.performed -= instance.OnHalfHeightMode;
			HalfHeightMode.canceled -= instance.OnHalfHeightMode;
			HideFloors.started -= instance.OnHideFloors;
			HideFloors.performed -= instance.OnHideFloors;
			HideFloors.canceled -= instance.OnHideFloors;
			HideFloorsUp.started -= instance.OnHideFloorsUp;
			HideFloorsUp.performed -= instance.OnHideFloorsUp;
			HideFloorsUp.canceled -= instance.OnHideFloorsUp;
			HideFloorDown.started -= instance.OnHideFloorDown;
			HideFloorDown.performed -= instance.OnHideFloorDown;
			HideFloorDown.canceled -= instance.OnHideFloorDown;
			PartPicker.started -= instance.OnPartPicker;
			PartPicker.performed -= instance.OnPartPicker;
			PartPicker.canceled -= instance.OnPartPicker;
			ExtendMode.started -= instance.OnExtendMode;
			ExtendMode.performed -= instance.OnExtendMode;
			ExtendMode.canceled -= instance.OnExtendMode;
			WiringMode.started -= instance.OnWiringMode;
			WiringMode.performed -= instance.OnWiringMode;
			WiringMode.canceled -= instance.OnWiringMode;
			EditMode.started -= instance.OnEditMode;
			EditMode.performed -= instance.OnEditMode;
			EditMode.canceled -= instance.OnEditMode;
			Menu.started -= instance.OnMenu;
			Menu.performed -= instance.OnMenu;
			Menu.canceled -= instance.OnMenu;
			QuickMenu.started -= instance.OnQuickMenu;
			QuickMenu.performed -= instance.OnQuickMenu;
			QuickMenu.canceled -= instance.OnQuickMenu;
			RectangleSelect.started -= instance.OnRectangleSelect;
			RectangleSelect.performed -= instance.OnRectangleSelect;
			RectangleSelect.canceled -= instance.OnRectangleSelect;
			Symmetry.started -= instance.OnSymmetry;
			Symmetry.performed -= instance.OnSymmetry;
			Symmetry.canceled -= instance.OnSymmetry;
			ResourceCount.started -= instance.OnResourceCount;
			ResourceCount.performed -= instance.OnResourceCount;
			ResourceCount.canceled -= instance.OnResourceCount;
			Scroll.started -= instance.OnScroll;
			Scroll.performed -= instance.OnScroll;
			Scroll.canceled -= instance.OnScroll;
			MouseLook.started -= instance.OnMouseLook;
			MouseLook.performed -= instance.OnMouseLook;
			MouseLook.canceled -= instance.OnMouseLook;
		}

		public void RemoveCallbacks(IControlsActions instance)
		{
			if (m_Wrapper.m_ControlsActionsCallbackInterfaces.Remove(instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public void SetCallbacks(IControlsActions instance)
		{
			foreach (IControlsActions controlsActionsCallbackInterface in m_Wrapper.m_ControlsActionsCallbackInterfaces)
			{
				UnregisterCallbacks(controlsActionsCallbackInterface);
			}
			m_Wrapper.m_ControlsActionsCallbackInterfaces.Clear();
			AddCallbacks(instance);
		}
	}

	public interface IControlsActions
	{
		void OnLeft(InputAction.CallbackContext context);

		void OnRight(InputAction.CallbackContext context);

		void OnForward(InputAction.CallbackContext context);

		void OnBack(InputAction.CallbackContext context);

		void OnUpJump(InputAction.CallbackContext context);

		void OnDownCrouch(InputAction.CallbackContext context);

		void OnCameraRotate(InputAction.CallbackContext context);

		void OnSpeedBoost(InputAction.CallbackContext context);

		void OnSpeed1(InputAction.CallbackContext context);

		void OnSpeed2(InputAction.CallbackContext context);

		void OnSpeed3(InputAction.CallbackContext context);

		void OnZoomTo(InputAction.CallbackContext context);

		void OnLevelMovement(InputAction.CallbackContext context);

		void OnVehicleFreeLook(InputAction.CallbackContext context);

		void OnFire(InputAction.CallbackContext context);

		void OnWalkMode(InputAction.CallbackContext context);

		void OnRemove(InputAction.CallbackContext context);

		void OnSwapGroupPart(InputAction.CallbackContext context);

		void OnPartRotateRight(InputAction.CallbackContext context);

		void OnPartRotateLeft(InputAction.CallbackContext context);

		void OnBuildPlaceModes(InputAction.CallbackContext context);

		void OnHalfHeightMode(InputAction.CallbackContext context);

		void OnHideFloors(InputAction.CallbackContext context);

		void OnHideFloorsUp(InputAction.CallbackContext context);

		void OnHideFloorDown(InputAction.CallbackContext context);

		void OnPartPicker(InputAction.CallbackContext context);

		void OnExtendMode(InputAction.CallbackContext context);

		void OnWiringMode(InputAction.CallbackContext context);

		void OnEditMode(InputAction.CallbackContext context);

		void OnMenu(InputAction.CallbackContext context);

		void OnQuickMenu(InputAction.CallbackContext context);

		void OnRectangleSelect(InputAction.CallbackContext context);

		void OnSymmetry(InputAction.CallbackContext context);

		void OnResourceCount(InputAction.CallbackContext context);

		void OnScroll(InputAction.CallbackContext context);

		void OnMouseLook(InputAction.CallbackContext context);
	}

	private readonly InputActionMap m_controls;

	private List<IControlsActions> m_ControlsActionsCallbackInterfaces = new List<IControlsActions>();

	private readonly InputAction m_controls_Left;

	private readonly InputAction m_controls_Right;

	private readonly InputAction m_controls_Forward;

	private readonly InputAction m_controls_Back;

	private readonly InputAction m_controls_UpJump;

	private readonly InputAction m_controls_DownCrouch;

	private readonly InputAction m_controls_CameraRotate;

	private readonly InputAction m_controls_SpeedBoost;

	private readonly InputAction m_controls_Speed1;

	private readonly InputAction m_controls_Speed2;

	private readonly InputAction m_controls_Speed3;

	private readonly InputAction m_controls_ZoomTo;

	private readonly InputAction m_controls_LevelMovement;

	private readonly InputAction m_controls_VehicleFreeLook;

	private readonly InputAction m_controls_Fire;

	private readonly InputAction m_controls_WalkMode;

	private readonly InputAction m_controls_Remove;

	private readonly InputAction m_controls_SwapGroupPart;

	private readonly InputAction m_controls_PartRotateRight;

	private readonly InputAction m_controls_PartRotateLeft;

	private readonly InputAction m_controls_BuildPlaceModes;

	private readonly InputAction m_controls_HalfHeightMode;

	private readonly InputAction m_controls_HideFloors;

	private readonly InputAction m_controls_HideFloorsUp;

	private readonly InputAction m_controls_HideFloorDown;

	private readonly InputAction m_controls_PartPicker;

	private readonly InputAction m_controls_ExtendMode;

	private readonly InputAction m_controls_WiringMode;

	private readonly InputAction m_controls_EditMode;

	private readonly InputAction m_controls_Menu;

	private readonly InputAction m_controls_QuickMenu;

	private readonly InputAction m_controls_RectangleSelect;

	private readonly InputAction m_controls_Symmetry;

	private readonly InputAction m_controls_ResourceCount;

	private readonly InputAction m_controls_Scroll;

	private readonly InputAction m_controls_MouseLook;

	private int m_KeyboardSchemeIndex = -1;

	private int m_GamepadSchemeIndex = -1;

	public InputActionAsset asset { get; }

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public IEnumerable<InputBinding> bindings => asset.bindings;

	public ControlsActions controls => new ControlsActions(this);

	public InputControlScheme KeyboardScheme
	{
		get
		{
			if (m_KeyboardSchemeIndex == -1)
			{
				m_KeyboardSchemeIndex = asset.FindControlSchemeIndex("Keyboard");
			}
			return asset.controlSchemes[m_KeyboardSchemeIndex];
		}
	}

	public InputControlScheme GamepadScheme
	{
		get
		{
			if (m_GamepadSchemeIndex == -1)
			{
				m_GamepadSchemeIndex = asset.FindControlSchemeIndex("Gamepad");
			}
			return asset.controlSchemes[m_GamepadSchemeIndex];
		}
	}

	public Actions()
	{
		asset = InputActionAsset.FromJson("{\n    \"name\": \"Actions\",\n    \"maps\": [\n        {\n            \"name\": \"controls\",\n            \"id\": \"35b8ea24-45cf-4166-b1c7-360b6c415d71\",\n            \"actions\": [\n                {\n                    \"name\": \"Left\",\n                    \"type\": \"Button\",\n                    \"id\": \"b2af7336-b120-42bd-92c0-5670b09de81e\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Right\",\n                    \"type\": \"Button\",\n                    \"id\": \"b48d6bc2-ae4d-4d5c-953d-e265e8ed1af2\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Forward\",\n                    \"type\": \"Button\",\n                    \"id\": \"ca83309d-5653-4156-824c-0a31d9e21296\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Back\",\n                    \"type\": \"Button\",\n                    \"id\": \"faf2284f-1e01-4084-a5f2-24ae9bc120ca\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"UpJump\",\n                    \"type\": \"Button\",\n                    \"id\": \"79d602e8-91e4-4e3b-b098-7c31f7bf1b6f\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"DownCrouch\",\n                    \"type\": \"Button\",\n                    \"id\": \"a9c63236-9e49-4708-ba48-d468e4b7d5de\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"CameraRotate\",\n                    \"type\": \"Button\",\n                    \"id\": \"86f25c68-664a-49ed-9dcd-ae625f379143\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SpeedBoost\",\n                    \"type\": \"Button\",\n                    \"id\": \"53312de5-5ef5-45f1-a5cb-077353b4fad6\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Speed1\",\n                    \"type\": \"Button\",\n                    \"id\": \"4ce66a9b-41ec-4c17-b067-ba7903b4d297\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Speed2\",\n                    \"type\": \"Button\",\n                    \"id\": \"72034a92-ef84-4888-ba5c-2e8d69333702\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Speed3\",\n                    \"type\": \"Button\",\n                    \"id\": \"0d5debc7-bf46-49ce-a919-a8f61cd4263f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ZoomTo\",\n                    \"type\": \"Button\",\n                    \"id\": \"d13366ce-46a5-4ceb-a571-be02ede96f1c\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"LevelMovement\",\n                    \"type\": \"Button\",\n                    \"id\": \"dade3b26-2365-409e-a75c-4b9fab42a0e0\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"VehicleFreeLook\",\n                    \"type\": \"Button\",\n                    \"id\": \"2fe46825-96c3-4599-9263-17a5a6daa9a6\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Fire\",\n                    \"type\": \"Button\",\n                    \"id\": \"8fd77825-9e67-4e24-b366-5f592ada398d\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"WalkMode\",\n                    \"type\": \"Button\",\n                    \"id\": \"0a209a97-07d3-42a6-ba5b-4b6d7ff468fa\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Remove\",\n                    \"type\": \"Button\",\n                    \"id\": \"df2023b0-bfec-4b27-bdbc-937cbce26aac\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"SwapGroupPart\",\n                    \"type\": \"Button\",\n                    \"id\": \"3a01364f-2d67-44dc-ac85-db2c9fb31b0a\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"PartRotateRight\",\n                    \"type\": \"Button\",\n                    \"id\": \"b8f8b9a9-3780-460a-868f-6c3477a6a71f\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"PartRotateLeft\",\n                    \"type\": \"Button\",\n                    \"id\": \"5e7b325c-79eb-4bfd-9aac-897083869726\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"BuildPlaceModes\",\n                    \"type\": \"Button\",\n                    \"id\": \"93fa688e-d698-4d5e-8ac2-936fc4001a10\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HalfHeightMode\",\n                    \"type\": \"Button\",\n                    \"id\": \"04289360-7412-4c10-bcb1-34b6a96400b0\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HideFloors\",\n                    \"type\": \"Button\",\n                    \"id\": \"e69a9ffe-dfe4-4236-8141-ebfe824dad78\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HideFloorsUp\",\n                    \"type\": \"Button\",\n                    \"id\": \"1757aea2-e673-47c6-8118-fd3acc6f1c0a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"HideFloorDown\",\n                    \"type\": \"Button\",\n                    \"id\": \"6daa994f-7143-4851-a84b-f54924d291d9\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"PartPicker\",\n                    \"type\": \"Button\",\n                    \"id\": \"f17f4577-5761-4ebe-85a7-d26d0d652ef9\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ExtendMode\",\n                    \"type\": \"Button\",\n                    \"id\": \"b5f8a71b-e34c-48c0-aaee-6ec25e6f3735\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"WiringMode\",\n                    \"type\": \"Button\",\n                    \"id\": \"e2da5feb-8ba8-44c4-891d-1811022587c1\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"EditMode\",\n                    \"type\": \"Button\",\n                    \"id\": \"93495268-600f-4ad8-ba60-e1465930f851\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Menu\",\n                    \"type\": \"Button\",\n                    \"id\": \"16fe928d-16ec-4208-bc83-4ed050407dc5\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"QuickMenu\",\n                    \"type\": \"Button\",\n                    \"id\": \"b5c2cebd-e876-424b-b48c-3f68e77e04d4\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RectangleSelect\",\n                    \"type\": \"Button\",\n                    \"id\": \"1caead78-8e82-4db1-99ea-eeb92e5076c6\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Symmetry\",\n                    \"type\": \"Button\",\n                    \"id\": \"91178571-7e5f-43a3-bdaf-0ba4724c300b\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Resource Count\",\n                    \"type\": \"Button\",\n                    \"id\": \"603b1d98-4a9c-403f-9458-407456a87d1e\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Scroll\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"3e9d2f93-391d-4c0f-b0f1-517408fe646c\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"MouseLook\",\n                    \"type\": \"Value\",\n                    \"id\": \"480ea7d9-03a4-4bb6-afea-b10f28e7f5e6\",\n                    \"expectedControlType\": \"Delta\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"af755a11-fbad-44c5-8d20-c71087726b50\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Left\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8aa2da60-2e39-4068-a624-984a6979dd62\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard\",\n                    \"action\": \"Left\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"34b652aa-13a8-4740-8265-f00e9b986890\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Right\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"79868cd3-6a20-4d65-b2cc-fd6e74d57af2\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Right\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"53dffb77-dbc4-4567-9159-6f0236dc816d\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Forward\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2fae702e-903e-43df-a60f-bdf2e35480f3\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Forward\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1b756ed0-b1c8-426b-9fd0-80f6d5415b82\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"69b23944-6a7f-4cd7-a07c-a8decc1095a8\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Back\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6a878538-e38d-44d7-9b41-09ffd5c70994\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"CameraRotate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"b458dcfb-e2e3-4727-96df-b55c5998bef4\",\n                    \"path\": \"<Keyboard>/leftCtrl\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"DownCrouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"589c3f68-a119-48c3-87ae-1d78115c2ede\",\n                    \"path\": \"<Keyboard>/r\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Remove\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"98aea92b-2bd0-4997-9f0c-3671e9ba2491\",\n                    \"path\": \"<Keyboard>/delete\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Remove\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"719a14ea-214e-4564-8748-15a27cf0f31b\",\n                    \"path\": \"<Keyboard>/tab\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"BuildPlaceModes\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c29bd05a-e0d8-4969-806d-71beb064dec2\",\n                    \"path\": \"<Keyboard>/f\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"HideFloors\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2b2192cf-521e-4e0d-8ead-391f5d1a2cb9\",\n                    \"path\": \"<Keyboard>/pageUp\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"HideFloorsUp\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2cb168c5-4f5e-4440-a668-aad7075fedde\",\n                    \"path\": \"<Keyboard>/pageDown\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"HideFloorDown\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"d83e3265-8d3c-4a21-bc95-67ea236b6f94\",\n                    \"path\": \"<Keyboard>/g\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"WalkMode\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"7a5b0c44-a2be-40ae-ae21-badd8dd5dde2\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"UpJump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ffd01a6d-15c1-43d7-abc3-48aa7c916445\",\n                    \"path\": \"<Keyboard>/q\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"PartRotateLeft\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f7c13ed9-38cc-408f-8049-745f6f3fdd93\",\n                    \"path\": \"<Keyboard>/e\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"PartRotateRight\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"56d00a00-7946-462d-b059-452e619f6739\",\n                    \"path\": \"<Mouse>/backButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"SwapGroupPart\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"125c51f8-1648-4a36-b89b-78293a8c3166\",\n                    \"path\": \"<Keyboard>/escape\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Menu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"17277a52-5b26-4788-bb43-74f1947ba534\",\n                    \"path\": \"<Keyboard>/x\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"EditMode\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"07ffa78c-1cf9-465f-87b7-45801d2c9abc\",\n                    \"path\": \"<Keyboard>/v\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"WiringMode\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"306feec0-3793-4bab-921e-17ed57361542\",\n                    \"path\": \"<Keyboard>/t\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ExtendMode\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a4e3acad-111b-4600-99de-51238bfce87a\",\n                    \"path\": \"<Keyboard>/f1\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Speed1\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8ec5d1a6-59a6-45ca-bd3c-5dd8483e96f3\",\n                    \"path\": \"<Keyboard>/f2\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Speed2\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3558abb7-ad13-4bc8-ae9c-f8ca2ddd5964\",\n                    \"path\": \"<Keyboard>/f3\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Speed3\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5f8bec6c-70d1-4985-a71f-23894ab704b3\",\n                    \"path\": \"<Keyboard>/leftShift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"SpeedBoost\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"93dc026e-559e-4817-b347-26ceb0fb5369\",\n                    \"path\": \"<Keyboard>/z\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ZoomTo\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"718483fd-b8c1-4d41-9736-23cd2098a55d\",\n                    \"path\": \"<Keyboard>/h\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"HalfHeightMode\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"19f3ed94-6069-4110-90ce-6c216973ca12\",\n                    \"path\": \"<Mouse>/{Forward}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"QuickMenu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a16e1901-35b7-45d5-90eb-91d6f4d92cbc\",\n                    \"path\": \"<Keyboard>/leftAlt\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"VehicleFreeLook\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"17e4dbf1-8384-4d17-9aaf-e1cdf2b6fff3\",\n                    \"path\": \"<Keyboard>/leftAlt\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"LevelMovement\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"301c21dc-841f-4faa-8f70-47d7f1c7c41d\",\n                    \"path\": \"<Keyboard>/p\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"PartPicker\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"7ea2d1af-77dc-4ff3-a21f-50763ef1accf\",\n                    \"path\": \"<Keyboard>/x\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f74c55e7-fa68-4680-9ceb-d8fef0df86a3\",\n                    \"path\": \"<Mouse>/middleButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"RectangleSelect\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ae99363a-00d6-48b7-ba59-018f6179768b\",\n                    \"path\": \"<Keyboard>/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Symmetry\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"34f87c04-0259-4dbf-b542-1f36c626af06\",\n                    \"path\": \"<Keyboard>/b\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Resource Count\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6f619778-d53a-423e-a010-b9815ed676c3\",\n                    \"path\": \"<Mouse>/scroll/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Scroll\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"80b777b5-dfe9-4b38-b468-f69d9a917d8f\",\n                    \"path\": \"<Mouse>/delta\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MouseLook\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": [\n        {\n            \"name\": \"Keyboard\",\n            \"bindingGroup\": \"Keyboard\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Keyboard>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                },\n                {\n                    \"devicePath\": \"<Mouse>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"Gamepad\",\n            \"bindingGroup\": \"Gamepad\",\n            \"devices\": [\n                {\n                    \"devicePath\": \"<Gamepad>\",\n                    \"isOptional\": false,\n                    \"isOR\": false\n                }\n            ]\n        }\n    ]\n}");
		m_controls = asset.FindActionMap("controls", throwIfNotFound: true);
		m_controls_Left = m_controls.FindAction("Left", throwIfNotFound: true);
		m_controls_Right = m_controls.FindAction("Right", throwIfNotFound: true);
		m_controls_Forward = m_controls.FindAction("Forward", throwIfNotFound: true);
		m_controls_Back = m_controls.FindAction("Back", throwIfNotFound: true);
		m_controls_UpJump = m_controls.FindAction("UpJump", throwIfNotFound: true);
		m_controls_DownCrouch = m_controls.FindAction("DownCrouch", throwIfNotFound: true);
		m_controls_CameraRotate = m_controls.FindAction("CameraRotate", throwIfNotFound: true);
		m_controls_SpeedBoost = m_controls.FindAction("SpeedBoost", throwIfNotFound: true);
		m_controls_Speed1 = m_controls.FindAction("Speed1", throwIfNotFound: true);
		m_controls_Speed2 = m_controls.FindAction("Speed2", throwIfNotFound: true);
		m_controls_Speed3 = m_controls.FindAction("Speed3", throwIfNotFound: true);
		m_controls_ZoomTo = m_controls.FindAction("ZoomTo", throwIfNotFound: true);
		m_controls_LevelMovement = m_controls.FindAction("LevelMovement", throwIfNotFound: true);
		m_controls_VehicleFreeLook = m_controls.FindAction("VehicleFreeLook", throwIfNotFound: true);
		m_controls_Fire = m_controls.FindAction("Fire", throwIfNotFound: true);
		m_controls_WalkMode = m_controls.FindAction("WalkMode", throwIfNotFound: true);
		m_controls_Remove = m_controls.FindAction("Remove", throwIfNotFound: true);
		m_controls_SwapGroupPart = m_controls.FindAction("SwapGroupPart", throwIfNotFound: true);
		m_controls_PartRotateRight = m_controls.FindAction("PartRotateRight", throwIfNotFound: true);
		m_controls_PartRotateLeft = m_controls.FindAction("PartRotateLeft", throwIfNotFound: true);
		m_controls_BuildPlaceModes = m_controls.FindAction("BuildPlaceModes", throwIfNotFound: true);
		m_controls_HalfHeightMode = m_controls.FindAction("HalfHeightMode", throwIfNotFound: true);
		m_controls_HideFloors = m_controls.FindAction("HideFloors", throwIfNotFound: true);
		m_controls_HideFloorsUp = m_controls.FindAction("HideFloorsUp", throwIfNotFound: true);
		m_controls_HideFloorDown = m_controls.FindAction("HideFloorDown", throwIfNotFound: true);
		m_controls_PartPicker = m_controls.FindAction("PartPicker", throwIfNotFound: true);
		m_controls_ExtendMode = m_controls.FindAction("ExtendMode", throwIfNotFound: true);
		m_controls_WiringMode = m_controls.FindAction("WiringMode", throwIfNotFound: true);
		m_controls_EditMode = m_controls.FindAction("EditMode", throwIfNotFound: true);
		m_controls_Menu = m_controls.FindAction("Menu", throwIfNotFound: true);
		m_controls_QuickMenu = m_controls.FindAction("QuickMenu", throwIfNotFound: true);
		m_controls_RectangleSelect = m_controls.FindAction("RectangleSelect", throwIfNotFound: true);
		m_controls_Symmetry = m_controls.FindAction("Symmetry", throwIfNotFound: true);
		m_controls_ResourceCount = m_controls.FindAction("Resource Count", throwIfNotFound: true);
		m_controls_Scroll = m_controls.FindAction("Scroll", throwIfNotFound: true);
		m_controls_MouseLook = m_controls.FindAction("MouseLook", throwIfNotFound: true);
	}

	~Actions()
	{
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return asset.FindBinding(bindingMask, out action);
	}
}
