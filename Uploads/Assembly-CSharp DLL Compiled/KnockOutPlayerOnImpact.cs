using UnityEngine;

public class KnockOutPlayerOnImpact : ItemComponent
{
	public float knockoutVelocity;

	public float damage;

	public float forceMult;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public override void OnInstanceDataSet()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
