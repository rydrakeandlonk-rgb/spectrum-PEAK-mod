public class Action_CallScoutmaster : ItemAction
{
	public float forcedChaseTime;

	public override void RunAction()
	{
		if (Scoutmaster.GetPrimaryScoutmaster(out var scoutmaster))
		{
			scoutmaster.SetCurrentTarget(item.holderCharacter, forcedChaseTime);
		}
	}
}
