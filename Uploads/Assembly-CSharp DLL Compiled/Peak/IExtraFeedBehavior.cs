namespace Peak;

public interface IExtraFeedBehavior
{
	void FeedeeAction(Character fedCharacter, Character feeder);

	void FeederAction(Character feeder, Character fedCharacter);
}
