using UnityEngine;

public class AnimatorValues : MonoBehaviour
{
	private Animator anim;

	private Character character;

	private void Start()
	{
		anim = ((Component)this).GetComponent<Animator>();
		character = ((Component)this).GetComponentInParent<Character>();
	}

	private void Update()
	{
		anim.SetFloat("Input X", character.input.movementInput.x);
		anim.SetFloat("Input Y", character.input.movementInput.y);
		anim.SetBool("Is Grounded", character.data.isGrounded);
		if (character.refs.movement.sprintAnimationDisabled)
		{
			anim.SetFloat("Sprint", 0f);
		}
		else if (character.data.isSprinting)
		{
			anim.SetFloat("Sprint", 1f, 0.125f, Time.deltaTime);
		}
		else
		{
			anim.SetFloat("Sprint", 0f, 0.125f, Time.deltaTime);
		}
		anim.SetFloat("Velocity Y", character.data.avarageVelocity.y);
		if (character.data.isGrounded)
		{
			character.refs.movement.sprintAnimationDisabled = false;
		}
	}
}
