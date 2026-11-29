using System;
using Peak.Network;

namespace Crab.Network;

[Obsolete("Moved to Peak.Network")]
public interface IMatchmakingAPI : Peak.Network.IMatchmakingAPI, IMatchmakingEvents
{
}
