namespace Peak.Network;

public class PlayerSessionData
{
	public string Id { get; }

	public int ActorNumber { get; internal set; }

	public bool IsBanned { get; internal set; }

	public PlayerSessionData(string id, int actorNumber)
	{
		Id = id;
		ActorNumber = actorNumber;
	}
}
