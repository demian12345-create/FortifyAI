using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inputs : MonoBehaviour
{
	public static Inputs inst;

	public static Actions actions;

	public static Actions.ControlsActions map;

	public static event Action rebindComplete;

	public static event Action rebindCanceled;

	public static event Action<InputAction, int> rebindStarted;

	private void Awake()
	{
		if ((bool)inst)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		inst = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		if (actions == null)
		{
			actions = new Actions();
			map = actions.controls;
		}
		LoadAllBindingOverrides();
		actions.controls.Enable();
	}

	public static void StartRebind(string actionName, int bindingIndex, Text statusText, bool excludeMouse)
	{
		InputAction inputAction = actions.asset.FindAction(actionName);
		if (inputAction == null || inputAction.bindings.Count <= bindingIndex)
		{
			Debug.Log("Couldn't find action or binding");
		}
		else if (inputAction.bindings[bindingIndex].isComposite)
		{
			int num = bindingIndex + 1;
			if (num < inputAction.bindings.Count && inputAction.bindings[num].isComposite)
			{
				DoRebind(inputAction, bindingIndex, statusText, allCompositeParts: true, excludeMouse);
			}
		}
		else
		{
			DoRebind(inputAction, bindingIndex, statusText, allCompositeParts: false, excludeMouse);
		}
	}

	private static void DoRebind(InputAction actionToRebind, int bindingIndex, Text statusText, bool allCompositeParts, bool excludeMouse)
	{
		if (actionToRebind == null || bindingIndex < 0)
		{
			return;
		}
		statusText.text = "Press a " + actionToRebind.expectedControlType;
		actionToRebind.Disable();
		InputActionRebindingExtensions.RebindingOperation rebindingOperation = actionToRebind.PerformInteractiveRebinding(bindingIndex);
		rebindingOperation.OnComplete((InputActionRebindingExtensions.RebindingOperation operation) =>
		{
			actionToRebind.Enable();
			operation.Dispose();
			if (allCompositeParts)
			{
				int num = bindingIndex + 1;
				if (num < actionToRebind.bindings.Count && actionToRebind.bindings[num].isComposite)
				{
					DoRebind(actionToRebind, num, statusText, allCompositeParts, excludeMouse);
				}
			}
			SaveBindingOverride(actionToRebind);
			rebindComplete?.Invoke();
		});
		rebindingOperation.OnCancel((InputActionRebindingExtensions.RebindingOperation operation) =>
		{
			actionToRebind.Enable();
			operation.Dispose();
			rebindCanceled?.Invoke();
		});
		rebindingOperation.WithCancelingThrough("<Pointer>/{PrimaryAction}");
		rebindingOperation.OnPotentialMatch(CancelOnEscape);
		if (excludeMouse)
		{
			rebindingOperation.WithControlsExcluding("Mouse");
		}
		rebindStarted?.Invoke(actionToRebind, bindingIndex);
		rebindingOperation.Start();
	}

	public static string GetBindingName(string actionName, int bindingIndex)
	{
		if (actions == null)
		{
			actions = new Actions();
			map = actions.controls;
		}
		return actions.asset.FindAction(actionName).GetBindingDisplayString(bindingIndex);
	}

	private static void SaveBindingOverride(InputAction action)
	{
		for (int i = 0; i < action.bindings.Count; i++)
		{
			PlayerPrefs.SetString(action.actionMap?.ToString() + action.name + i, action.bindings[i].overridePath);
		}
	}

	public static void LoadBindingOverride(string actionName)
	{
		if (actions == null)
		{
			actions = new Actions();
			map = actions.controls;
		}
		InputAction inputAction = actions.asset.FindAction(actionName);
		for (int i = 0; i < inputAction.bindings.Count; i++)
		{
			string text = PlayerPrefs.GetString(inputAction.actionMap?.ToString() + inputAction.name + i);
			if (!string.IsNullOrEmpty(text))
			{
				inputAction.ApplyBindingOverride(i, text);
			}
		}
	}

	public static void LoadAllBindingOverrides()
	{
		if (actions == null)
		{
			actions = new Actions();
			map = actions.controls;
		}
		foreach (InputAction item in actions.asset)
		{
			for (int i = 0; i < item.bindings.Count; i++)
			{
				string text = PlayerPrefs.GetString(item.actionMap?.ToString() + item.name + i);
				if (!string.IsNullOrEmpty(text))
				{
					item.ApplyBindingOverride(i, text);
				}
			}
		}
	}

	public static void ResetBinding(string actionName, int bindingIndex)
	{
		InputAction inputAction = actions.asset.FindAction(actionName);
		if (inputAction == null || inputAction.bindings.Count <= bindingIndex)
		{
			Debug.Log("Could not find action or binding");
			return;
		}
		if (inputAction.bindings[bindingIndex].isComposite)
		{
			for (int i = bindingIndex; i < inputAction.bindings.Count && inputAction.bindings[i].isComposite; i++)
			{
				inputAction.RemoveBindingOverride(i);
			}
		}
		else
		{
			inputAction.RemoveBindingOverride(bindingIndex);
		}
		SaveBindingOverride(inputAction);
	}

	private static void DuplicateCheck(InputAction actionToRebind)
	{
		InputBinding inputBinding = actionToRebind.bindings[0];
		foreach (InputAction action in actions)
		{
			if (action == actionToRebind)
			{
				continue;
			}
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (action.bindings[i] == inputBinding)
				{
					popUp.inst.message("binding already used by " + action.name);
					return;
				}
			}
		}
	}

	private static void CancelOnEscape(InputActionRebindingExtensions.RebindingOperation operation)
	{
		if (operation.selectedControl.path == "/Keyboard/escape")
		{
			operation.Cancel();
		}
	}

	private static void WithCancelingThroughMany(InputActionRebindingExtensions.RebindingOperation bindOp, string[] bindings)
	{
		foreach (string text in bindings)
		{
			if (bindOp.selectedControl.path == text)
			{
				bindOp.Cancel();
				break;
			}
		}
	}
}
