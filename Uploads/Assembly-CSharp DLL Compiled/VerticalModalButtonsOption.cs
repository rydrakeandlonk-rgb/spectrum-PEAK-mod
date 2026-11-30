using UnityEngine;
using UnityEngine.UI;
using Zorro.UI.Modal;

public class VerticalModalButtonsOption : ModalContentOption
{
	public ModalButtonsField field;

	private Option[] _options;

	public VerticalModalButtonsOption(Option[] options)
	{
		_options = options;
	}

	public override void Setup(Transform parent)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(Resources.Load<GameObject>("VerticalButtonsInputField"), parent);
		field = val.GetComponent<ModalButtonsField>();
		field.Confiqure(_options);
		Button[] componentsInChildren = val.GetComponentsInChildren<Button>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Navigation val2 = default;
			val2.mode = (Mode)4;
			Navigation navigation = val2;
			if (i > 0)
			{
				navigation.selectOnUp = (Selectable)(object)componentsInChildren[i - 1];
			}
			if (i < componentsInChildren.Length - 1)
			{
				navigation.selectOnDown = (Selectable)(object)componentsInChildren[i + 1];
			}
			((Selectable)componentsInChildren[i]).navigation = navigation;
		}
	}
}
