using Photon.Pun;
using UnityEngine;

public class MobItem : Item
{
	protected Mob mob;

	private MobItemPhysicsSyncer syncer;

	public float sleepDistance = 50f;

	public Animator anim;

	public bool useWhenCooked = true;

	protected override void Awake()
	{
		base.Awake();
		mob = ((Component)this).GetComponent<Mob>();
		syncer = ((Component)this).GetComponent<MobItemPhysicsSyncer>();
	}

	protected override void Start()
	{
		base.Start();
		mob.forceNoMovement = itemState != ItemState.Ground || !((MonoBehaviourPun)this).photonView.IsMine;
		if (cooking.timesCookedLocal > 0)
		{
			mob.anim.Play("ScorpionCooked", 0, 1f);
		}
		if (itemState == ItemState.Held && (Object)(object)Character.localCharacter.data.currentItem == (Object)(object)this)
		{
			mob.SetForcedTarget(Character.localCharacter);
		}
	}

	protected override void Update()
	{
		syncer.shouldSync = !mob.sleeping;
		UIData.hasMainInteract = cooking.timesCookedLocal > 0;
		canUseOnFriend = cooking.timesCookedLocal > 0;
		if (cooking.timesCookedLocal > 0)
		{
			mob.mobState = Mob.MobState.Dead;
		}
		else if (!mob.sleeping)
		{
			mob.forceNoMovement = itemState != ItemState.Ground || !((MonoBehaviourPun)this).photonView.IsMine;
			if (((MonoBehaviourPun)this).photonView.IsMine && itemState == ItemState.Ground)
			{
				ForceSyncForFrames();
			}
		}
	}

	public override bool CanUsePrimary()
	{
		if (useWhenCooked)
		{
			return cooking.timesCookedLocal > 0;
		}
		return true;
	}
}
