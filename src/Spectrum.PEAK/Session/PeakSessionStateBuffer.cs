using System;
using System.Linq;

namespace Spectrum.PEAK.Session;

/// <summary>
/// Thread-safe handoff from the future Unity-main-thread adapter to the
/// background WebSocket client. This class never calls game APIs.
/// </summary>
internal sealed class PeakSessionStateBuffer
{
    private readonly object _gate = new object();
    private PeakSessionSnapshot? _latest;

    public void Publish(PeakSessionSnapshot snapshot)
    {
        if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));

        var copy = new PeakSessionSnapshot
        {
            LobbyId = snapshot.LobbyId,
            RunActive = snapshot.RunActive,
            IsHost = snapshot.IsHost,
            LocalActorId = snapshot.LocalActorId,
            GameVersion = snapshot.GameVersion,
            ModVersion = snapshot.ModVersion,
            Players = snapshot.Players
                .Where(player => player != null)
                .Select(player => new PeakPlayerSnapshot
                {
                    ActorId = player.ActorId,
                    Name = player.Name
                })
                .ToArray()
        };

        lock (_gate) _latest = copy;
    }

    public bool TryGetLatest(out PeakSessionSnapshot? snapshot)
    {
        lock (_gate)
        {
            snapshot = _latest;
            return snapshot != null;
        }
    }
}
