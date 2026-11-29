using UnityEngine;
using UnityEngine.UI;

public class CustomOptionItemToggle : CustomOptionBase
{
	public Item item;

	public Toggle toggle;

	public LocalizedText text;

	public void Init(Item item)
	{
		this.item = item;
		text.SetIndex("NAME_" + item.UIData.itemName);
		Refresh();
	}

	public void Refresh()
	{
		if (Object.op_Implicit((Object)(object)item))
		{
			toggle.SetIsOnWithoutNotify(RunSettings.GetItemValue(item, forceGetCustomValue: true) == 1);
		}
	}

	private void OnEnable()
	{
		Refresh();
	}

	public override void OnClick()
	{
		base.OnClick();
		RunSettings.IncrementItem(item);
		Refresh();
	}

	public override void RestoreDefault()
	{
		Refresh();
	}
}
