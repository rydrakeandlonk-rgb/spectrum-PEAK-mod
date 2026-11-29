using System;
using System.Collections.Generic;

namespace Spectrum.PEAK.Session;

/// <summary>
/// Game-neutral snapshot shape accepted by the Spectrum PEAK session endpoint.
/// Values are copied into the buffer so networking never reads Unity objects.
/// </summary>
internal sealed class PeakSessionSnapshot
{
    public string? LobbyId { get; set; }
    public bool RunActive { get; set; }
    public bool IsHost { get; set; }
    public int LocalActorId { get; set; }
    public string? GameVersion { get; set; }
    public string? ModVersion { get; set; }
    public IReadOnlyList<PeakPlayerSnapshot> Players { get; set; } = Array.Empty<PeakPlayerSnapshot>();
}

internal sealed class PeakPlayerSnapshot
{
    public int ActorId { get; set; }
    public string? Name { get; set; }
}
