using Peak.Afflictions;

public class Action_Numb : ItemAction
{
	public float numbAmount = 60f;

	public override void RunAction()
	{
		Affliction_Numb affliction = new Affliction_Numb
		{
			totalTime = numbAmount
		};
		character.refs.afflictions.AddAffliction(affliction);
	}
}
