using UnityEngine;
using UnityEngine.UI;

public class VisualRangeUI : MonoBehaviour
{
	public Dropdown dropdown;

	public void ChangeType()
	{
		int num = dropdown.value - 1;
		for (int i = 0; i < BuilderSystem.inst.bpList.Count; i++)
		{
			BuilderPart builderPart = BuilderSystem.inst.bpList[i];
			if (!builderPart.hidden && (bool)builderPart.deploy && (bool)builderPart.deploy.visRange)
			{
				bool state = builderPart.deploy.visRange.type == (VisualRange.Type)num;
				builderPart.deploy.visualRangeToggle(state);
			}
		}
	}
}
