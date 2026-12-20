using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebindUI : MonoBehaviour
{
	[SerializeField]
	private InputActionReference inputActionReference;

	[SerializeField]
	private bool excludeMouse = true;

	[Range(0f, 10f)]
	[SerializeField]
	private int selectedBinding;

	[SerializeField]
	private InputBinding.DisplayStringOptions displayStringOptions;

	[Header("Binding Info - DO NOT EDIT")]
	[SerializeField]
	private InputBinding inputBinding;

	private int bindingIndex;

	private string actionName;

	public Text description;

	public RectTransform rt;

	private float rtHeight;

	private static Regex regex;

	[Header("UI Fields")]
	private Text actionText;

	[SerializeField]
	private Button rebindButton;

	[SerializeField]
	private Text rebindText;

	[SerializeField]
	private Button resetButton;

	public RebindUI()
	{
		regex = new Regex("(?!^)(?=[A-Z])");
	}

	private void OnEnable()
	{
		rtHeight = rt.sizeDelta.y;
		rebindButton.onClick.AddListener(() =>
		{
			DoRebind();
		});
		resetButton.onClick.AddListener(() =>
		{
			ResetBinding();
		});
		if (inputActionReference != null)
		{
			GetBindingInfo();
			UpdateUI();
		}
		Inputs.rebindComplete += UpdateUI;
		Inputs.rebindCanceled += UpdateUI;
	}

	private void OnDisable()
	{
		MouseExit();
		Inputs.rebindComplete -= UpdateUI;
		Inputs.rebindCanceled -= UpdateUI;
	}

	private void OnValidate()
	{
		if (!(inputActionReference == null))
		{
			GetBindingInfo();
			UpdateUI();
		}
	}

	private void GetBindingInfo()
	{
		if (inputActionReference.action != null)
		{
			actionName = inputActionReference.action.name;
		}
		if (inputActionReference.action.bindings.Count > selectedBinding)
		{
			inputBinding = inputActionReference.action.bindings[selectedBinding];
			bindingIndex = selectedBinding;
		}
	}

	private void UpdateUI()
	{
		if ((bool)rebindText)
		{
			if (Application.isPlaying)
			{
				rebindText.text = Inputs.GetBindingName(actionName, bindingIndex);
			}
			else
			{
				rebindText.text = inputActionReference.action.GetBindingDisplayString(bindingIndex);
			}
		}
	}

	private void DoRebind()
	{
		Inputs.StartRebind(actionName, bindingIndex, rebindText, excludeMouse);
	}

	private void ResetBinding()
	{
		Inputs.ResetBinding(actionName, bindingIndex);
		UpdateUI();
	}

	public void MouseEnter()
	{
		resetButton.gameObject.SetActive(value: true);
		if (description.text.Length != 0)
		{
			description.gameObject.SetActive(value: true);
		}
	}

	public void MouseExit()
	{
		resetButton.gameObject.SetActive(value: false);
		if (description.text.Length != 0)
		{
			description.gameObject.SetActive(value: false);
		}
	}
}
