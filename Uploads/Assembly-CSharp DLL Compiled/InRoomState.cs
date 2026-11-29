using Zorro.Core;
using Zorro.PhotonUtility;

public class InRoomState : ConnectionState
{
	public bool hasLoadedCustomization;

	public string verifiedLobby;

	private static int MAX_PLAYERS = 4;

	public override void Enter()
	{
		((StateMachineState<ConnectionState>)this).Enter();
		verifiedLobby = null;
		hasLoadedCustomization = false;
		CommandListener commandListener = CustomCommands<CustomCommandType>.SpawnCommandListener<CommandListener>();
		((CustomCommandListener<CustomCommandType>)commandListener).RegisterPackage<SyncPersistentPlayerDataPackage>(new SyncPersistentPlayerDataPackage());
		((CustomCommandListener<CustomCommandType>)commandListener).RegisterPackage<SyncMapHandlerDebugCommandPackage>(new SyncMapHandlerDebugCommandPackage());
		((CustomCommandListener<CustomCommandType>)commandListener).RegisterPackage<SyncLavaRisingPackage>(new SyncLavaRisingPackage());
		GameHandler.ClearAllStatuses();
		GameHandler.GetService<RichPresenceService>().Dirty();
	}
}
