internal interface IRichPresence
{
	RichPresenceState State { get; }

	void SetState(RichPresenceState state);
}
