using UnityEngine;

public class BotToCharacterTranslator : MonoBehaviour
{
	private Character character;

	private Bot bot;

	private void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
		bot = ((Component)this).GetComponentInParent<Bot>();
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		character.input.movementInput = bot.MovementInput;
		character.input.sprintIsPressed = bot.IsSprinting;
		character.data.lookValues = Vector2.op_Implicit(HelperFunctions.DirectionToLook(bot.LookDirection));
	}
}
