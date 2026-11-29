using UnityEngine;

public class AnimatedFunctions : MonoBehaviour
{
	private Collider left;

	private Collider right;

	private Character character;

	private void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
	}

	private void Start()
	{
		left = ((Component)((Component)character.GetBodypart(BodypartType.Foot_L)).GetComponentInChildren<RigCreatorCollider>()).GetComponent<Collider>();
		right = ((Component)((Component)character.GetBodypart(BodypartType.Foot_R)).GetComponentInChildren<RigCreatorCollider>()).GetComponent<Collider>();
	}
}
