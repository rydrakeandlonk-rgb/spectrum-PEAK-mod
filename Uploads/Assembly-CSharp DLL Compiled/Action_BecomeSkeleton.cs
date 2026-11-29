public class Action_BecomeSkeleton : ItemAction
{
	public override void RunAction()
	{
		if (character.IsLocal)
		{
			character.data.SetSkeleton(!character.data.isSkeleton);
		}
	}
}
