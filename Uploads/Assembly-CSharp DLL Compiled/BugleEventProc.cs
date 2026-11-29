using System;
using UnityEngine;

public class BugleEventProc : MonoBehaviour
{
	private Item item;

	private void Awake()
	{
		this.item = ((Component)this).GetComponent<Item>();
		Item item = this.item;
		item.OnPrimaryStarted = (Action)Delegate.Combine(item.OnPrimaryStarted, new Action(ThrowBugleEvent));
	}

	private void OnDestroy()
	{
		Item item = this.item;
		item.OnPrimaryStarted = (Action)Delegate.Remove(item.OnPrimaryStarted, new Action(ThrowBugleEvent));
	}

	private void ThrowBugleEvent()
	{
		GlobalEvents.TriggerBugleTooted(item);
	}
}
