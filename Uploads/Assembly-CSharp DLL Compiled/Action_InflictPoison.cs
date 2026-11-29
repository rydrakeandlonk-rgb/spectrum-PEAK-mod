using Peak.Afflictions;

public class Action_InflictPoison : ItemAction
{
	public float inflictionTime;

	public float poisonPerSecond;

	public float delay;

	public override void RunAction()
	{
		character.refs.afflictions.AddAffliction(new Affliction_PoisonOverTime(inflictionTime, delay, poisonPerSecond));
	}
}
