using UnityEngine;

public class CharacterMovementZombie : CharacterMovement
{
	private MushroomZombie zombie;

	private void Awake()
	{
		zombie = ((Component)this).GetComponent<MushroomZombie>();
	}

	protected override void EvaluateGroundChecks()
	{
		base.EvaluateGroundChecks();
		if (zombie.currentState == MushroomZombie.State.Lunging)
		{
			zombie.character.data.isGrounded = false;
		}
	}
}
