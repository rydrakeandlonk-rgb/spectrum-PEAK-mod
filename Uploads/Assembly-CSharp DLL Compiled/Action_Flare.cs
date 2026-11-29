public class Action_Flare : ItemAction
{
	public Flare flare;

	public override void RunAction()
	{
		flare.LightFlare();
	}
}
