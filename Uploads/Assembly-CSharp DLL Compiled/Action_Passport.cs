public class Action_Passport : ItemAction
{
	public override void RunAction()
	{
		PassportManager.instance.ToggleOpen();
	}
}
