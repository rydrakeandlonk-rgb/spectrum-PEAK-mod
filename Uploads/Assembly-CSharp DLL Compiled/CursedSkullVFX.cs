using UnityEngine;

public class CursedSkullVFX : ItemVFX
{
	public ParticleSystem curseParticles;

	public Animator animator;

	public GameObject disableInBackpack;

	protected override void Start()
	{
		base.Start();
		curseParticles.Play();
		((Behaviour)animator).enabled = true;
		if (item.itemState == ItemState.InBackpack)
		{
			disableInBackpack.SetActive(false);
		}
	}
}
