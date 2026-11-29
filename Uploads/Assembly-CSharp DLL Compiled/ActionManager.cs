using UnityEngine;

public class ActionManager : MonoBehaviour
{
	public float actionTimer;

	public float edgeCaseTimer;

	public Animator anim;

	public bool fallCancel = true;

	public bool jumpCancel = true;

	public bool attackCancel = true;

	public bool dashCancel = true;

	public bool crouchCancel = true;

	public bool continuable;

	public bool specialState;

	private void Start()
	{
		if (Object.op_Implicit((Object)(object)((Component)this).GetComponent<Animator>()))
		{
			anim = ((Component)this).GetComponent<Animator>();
		}
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)anim))
		{
			anim.SetBool("Jump Cancel", jumpCancel);
			anim.SetBool("Attack Cancel", attackCancel);
			anim.SetBool("Continuable", continuable);
			anim.SetBool("Fall Cancel", fallCancel);
			anim.SetBool("Dash Cancel", dashCancel);
			anim.SetBool("Crouch Cancel", crouchCancel);
			anim.SetBool("Special State", specialState);
			if (actionTimer <= 0f)
			{
				anim.SetBool("Action", false);
			}
			if (actionTimer > 0f)
			{
				anim.SetBool("Action", true);
			}
			if (edgeCaseTimer <= 0f)
			{
				anim.SetBool("Edge Case", false);
			}
			if (edgeCaseTimer > 0f)
			{
				anim.SetBool("Edge Case", true);
			}
		}
		actionTimer -= Time.deltaTime;
		edgeCaseTimer -= Time.deltaTime;
		if (actionTimer <= 0f)
		{
			actionTimer = 0f;
		}
		if (edgeCaseTimer <= 0f)
		{
			edgeCaseTimer = 0f;
		}
	}
}
