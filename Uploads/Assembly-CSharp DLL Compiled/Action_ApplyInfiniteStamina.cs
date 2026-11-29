using Peak.Afflictions;

public class Action_ApplyInfiniteStamina : ItemAction
{
	public float buffTime;

	public float drowsyAmount = 0.25f;

	public override void RunAction()
	{
		character.refs.afflictions.AddAffliction(new Affliction_InfiniteStamina(buffTime));
	}
}
