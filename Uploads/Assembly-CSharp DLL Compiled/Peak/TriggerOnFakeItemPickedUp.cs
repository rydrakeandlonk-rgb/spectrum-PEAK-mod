using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class TriggerOnFakeItemPickedUp : MonoBehaviour
{
	public FakeItem fakeItem;

	public List<ParticleSystem> disableParticles;

	private void Start()
	{
		if (!Object.op_Implicit((Object)(object)fakeItem))
		{
			((Behaviour)this).enabled = false;
		}
	}

	private void Update()
	{
		if (fakeItem.pickedUp)
		{
			Trigger();
			((Behaviour)this).enabled = false;
		}
	}

	private void Trigger()
	{
		foreach (ParticleSystem disableParticle in disableParticles)
		{
			disableParticle.Stop(true, (ParticleSystemStopBehavior)1);
		}
	}
}
