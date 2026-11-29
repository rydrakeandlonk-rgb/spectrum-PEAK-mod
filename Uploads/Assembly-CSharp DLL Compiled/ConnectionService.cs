using Zorro.Core;

public class ConnectionService : GameService
{
	public class ConnectionServiceStateMachine : StateMachine<ConnectionState>
	{
	}

	public ConnectionServiceStateMachine StateMachine;

	public ConnectionService()
	{
		StateMachine = new ConnectionServiceStateMachine();
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new DefaultConnectionState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new JoinSpecificRoomState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new ChangeRoomState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new InRoomState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new HostState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new KickedState());
		((StateMachine<ConnectionState>)StateMachine).RegisterState((ConnectionState)new DisconnectingState());
		((StateMachine<ConnectionState>)StateMachine).SwitchState<DefaultConnectionState>(false);
	}
}
