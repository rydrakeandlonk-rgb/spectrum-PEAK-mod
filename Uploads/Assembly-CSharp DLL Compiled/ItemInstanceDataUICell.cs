using System.Collections.Generic;
using UnityEngine.UIElements;

public class ItemInstanceDataUICell : VisualElement
{
	private ItemInstanceData data;

	private Label label;

	public ItemInstanceDataUICell(ItemInstanceData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		this.data = data;
		label = new Label();
		((VisualElement)label).AddToClassList("info");
		((VisualElement)this).Add((VisualElement)(object)label);
		((TextElement)label).text = data.guid.ToString();
	}

	public void Update()
	{
		string text = data.guid.ToString();
		text += $" - enteries: {data.data.Count}";
		foreach (KeyValuePair<DataEntryKey, DataEntryValue> datum in data.data)
		{
			text += $"\n{datum.Key} : {datum.Value.GetType().Name}";
			text += "\n---";
			text = text + "\n" + datum.Value.ToString();
			text += "\n---";
		}
		((TextElement)label).text = text;
	}
}
