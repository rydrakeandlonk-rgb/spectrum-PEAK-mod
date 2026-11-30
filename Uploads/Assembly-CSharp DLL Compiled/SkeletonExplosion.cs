using UnityEngine;

public class SkeletonExplosion : MonoBehaviour
{
	public Transform explosionOrigin;

	public Rigidbody[] rb;

	public float force;

	public Vector2 randomForceRange;

	public float radius;

	public float upwardsModifier;

	public void Boom(Character character)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.forward = character.GetBodypart(BodypartType.Hip).transform.forward;
		((Component)this).transform.position = character.Center;
		Rigidbody[] array = rb;
		foreach (Rigidbody obj in array)
		{
			obj.AddExplosionForce(force * Random.Range(randomForceRange.x, randomForceRange.y), explosionOrigin.position, radius, upwardsModifier, (ForceMode)1);
			Object.Destroy((Object)(object)((Component)obj).gameObject, 10f + Random.value);
		}
	}
}
