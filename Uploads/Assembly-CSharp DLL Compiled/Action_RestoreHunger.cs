public class Action_RestoreHunger : ItemAction
{
	public float restorationAmount;

	public override void RunAction()
	{
		character.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Hunger, restorationAmount);
	}
}
