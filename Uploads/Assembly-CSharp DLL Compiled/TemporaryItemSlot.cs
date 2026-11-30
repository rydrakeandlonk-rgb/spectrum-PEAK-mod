public class TemporaryItemSlot : ItemSlot
{
	public const byte SLOT_INDEX = 250;

	public TemporaryItemSlot(byte slotID)
		: base(slotID)
	{
	}

	public TemporaryItemSlot(byte slotID, Player player)
		: base(slotID, player)
	{
	}
}
