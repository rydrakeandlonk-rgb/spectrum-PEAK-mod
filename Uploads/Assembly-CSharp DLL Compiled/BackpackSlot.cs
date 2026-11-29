using System;

[Serializable]
public class BackpackSlot : ItemSlot
{
	public enum BackpackType
	{
		None,
		Backpack,
		Fannypack,
		Jetpack,
		Rocketpack
	}

	public BackpackType backpackType;

	public BackpackSlot(byte slotID)
		: base(slotID)
	{
		data = new ItemInstanceData(Guid.Empty);
	}

	public override void EmptyOut()
	{
		backpackType = BackpackType.None;
		base.EmptyOut();
	}

	public override bool IsEmpty()
	{
		return backpackType == BackpackType.None;
	}

	public override string GetPrefabName()
	{
		if (backpackType == BackpackType.Fannypack)
		{
			return "Fannypack";
		}
		if (backpackType == BackpackType.Jetpack)
		{
			return "Jetpack";
		}
		if (backpackType == BackpackType.Rocketpack)
		{
			return "Rocketpack";
		}
		return "Backpack";
	}
}
