public class Action_GiveExtraStamina : ItemAction
{
	public float amount;

	public override void RunAction()
	{
		character.AddExtraStamina(amount);
	}
}
