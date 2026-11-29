using System;
using UnityEngine;

[RequireComponent(typeof(Constructable))]
public class Actions_DefaultConstructActions : ItemActionBase
{
	public Constructable constructable;

	private void Awake()
	{
		constructable = ((Component)this).GetComponent<Constructable>();
	}

	protected override void Subscribe()
	{
		Item item = base.item;
		item.OnPrimaryStarted = (Action)Delegate.Combine(item.OnPrimaryStarted, new Action(StartConstruction));
		Item item2 = base.item;
		item2.OnPrimaryFinishedCast = (Action)Delegate.Combine(item2.OnPrimaryFinishedCast, new Action(RunAction));
		Item item3 = base.item;
		item3.OnPrimaryCancelled = (Action)Delegate.Combine(item3.OnPrimaryCancelled, new Action(CancelConstruction));
	}

	protected override void Unsubscribe()
	{
		Item item = base.item;
		item.OnPrimaryStarted = (Action)Delegate.Remove(item.OnPrimaryStarted, new Action(StartConstruction));
		Item item2 = base.item;
		item2.OnPrimaryFinishedCast = (Action)Delegate.Remove(item2.OnPrimaryFinishedCast, new Action(RunAction));
		Item item3 = base.item;
		item3.OnPrimaryCancelled = (Action)Delegate.Remove(item3.OnPrimaryCancelled, new Action(CancelConstruction));
	}

	public virtual void StartConstruction()
	{
		constructable.StartConstruction();
	}

	public virtual void CancelConstruction()
	{
		constructable.DestroyPreview();
	}

	public override void RunAction()
	{
		constructable.FinishConstruction();
	}
}
