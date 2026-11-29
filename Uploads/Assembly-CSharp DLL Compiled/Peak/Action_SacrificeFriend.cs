namespace Peak;

public class Action_SacrificeFriend : ItemAction
{
	public override void RunAction()
	{
		character.refs.afflictions.DieToRitualDagger();
	}
}
