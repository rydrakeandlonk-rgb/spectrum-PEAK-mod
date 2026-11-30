internal class NoRichPresence : IRichPresence
{
	public RichPresenceState State => RichPresenceState.Status_MainMenu;

	public void SetState(RichPresenceState state)
	{
	}
}
