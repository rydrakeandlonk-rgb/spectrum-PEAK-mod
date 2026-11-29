public class Action_Parasol : ItemAction
{
	public Parasol parasol;

	public override void RunAction()
	{
		parasol.ToggleOpen();
	}
}
