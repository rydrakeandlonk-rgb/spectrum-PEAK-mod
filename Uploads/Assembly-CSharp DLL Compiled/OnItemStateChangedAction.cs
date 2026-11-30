using System;

public class OnItemStateChangedAction : ItemActionBase
{
	protected override void Subscribe()
	{
		Item item = base.item;
		item.OnStateChange = (Action<ItemState>)Delegate.Combine(item.OnStateChange, new Action<ItemState>(RunAction));
	}

	protected override void Unsubscribe()
	{
		Item item = base.item;
		item.OnStateChange = (Action<ItemState>)Delegate.Remove(item.OnStateChange, new Action<ItemState>(RunAction));
	}

	public virtual void RunAction(ItemState state)
	{
	}
}
