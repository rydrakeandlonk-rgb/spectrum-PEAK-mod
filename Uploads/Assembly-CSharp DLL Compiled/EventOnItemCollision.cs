using UnityEngine;
using UnityEngine.Events;

public class EventOnItemCollision : ItemComponent
{
	public bool onlyWhenImKinematic;

	public UnityEvent eventOnCollided;

	private Rigidbody rb;

	public float minCollisionVelocity;

	public bool onlyOnce;

	public SFX_Instance bonkSFX;

	private bool triggered;

	private new void Awake()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
	}

	public override void OnInstanceDataSet()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if ((onlyOnce && triggered) || (onlyWhenImKinematic && (Object)(object)rb != (Object)null && !rb.isKinematic))
		{
			return;
		}
		Item componentInParent = collision.gameObject.GetComponentInParent<Item>();
		if (!((Object)(object)componentInParent == (Object)null) && componentInParent.itemState == ItemState.Ground)
		{
			Vector3 relativeVelocity = collision.relativeVelocity;
			if (relativeVelocity.magnitude > minCollisionVelocity)
			{
				TriggerEvent();
			}
		}
	}

	internal void TriggerEvent()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!onlyOnce || !triggered)
		{
			triggered = true;
			UnityEvent val = eventOnCollided;
			if (val != null)
			{
				val.Invoke();
			}
			if ((Object)(object)bonkSFX != (Object)null)
			{
				SFX_Player.instance.PlaySFX(bonkSFX, ((Component)this).transform.position);
			}
		}
	}
}
