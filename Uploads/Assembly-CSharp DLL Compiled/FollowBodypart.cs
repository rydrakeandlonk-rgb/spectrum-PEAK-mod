using UnityEngine;

public class FollowBodypart : MonoBehaviour
{
	public BodypartType followPart;

	private Transform target;

	private void Start()
	{
		target = ((Component)this).GetComponentInParent<Character>().GetBodypart(followPart).transform;
	}

	private void LateUpdate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = target.position;
	}
}
