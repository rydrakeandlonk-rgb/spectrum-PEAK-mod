using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Spectrum.PEAK.Session;

/// <summary>Serializes the stable PEAK snapshot protocol, independent of game APIs.</summary>
internal static class PeakSessionReporter
{
    public static string Serialize(PeakSessionSnapshot snapshot)
    {
        var message = new SessionStateMessage
        {
            Type = "session.state",
            LobbyId = snapshot.LobbyId,
            RunActive = snapshot.RunActive,
            IsHost = snapshot.IsHost,
            LocalActorId = snapshot.LocalActorId,
            GameVersion = snapshot.GameVersion ?? "",
            ModVersion = snapshot.ModVersion ?? "",
            Players = snapshot.Players
        };

        using var stream = new MemoryStream();
        new DataContractJsonSerializer(typeof(SessionStateMessage)).WriteObject(stream, message);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    [DataContract]
    private sealed class SessionStateMessage
    {
        [DataMember(Name = "type", Order = 1)] public string Type { get; set; } = "";
        [DataMember(Name = "lobby_id", Order = 2, EmitDefaultValue = false)] public string? LobbyId { get; set; }
        [DataMember(Name = "run_active", Order = 3)] public bool RunActive { get; set; }
        [DataMember(Name = "is_host", Order = 4)] public bool IsHost { get; set; }
        [DataMember(Name = "local_actor_id", Order = 5)] public int LocalActorId { get; set; }
        [DataMember(Name = "game_version", Order = 6)] public string GameVersion { get; set; } = "";
        [DataMember(Name = "mod_version", Order = 7)] public string ModVersion { get; set; } = "";
        [DataMember(Name = "players", Order = 8)] public System.Collections.Generic.IReadOnlyList<PeakPlayerSnapshot> Players { get; set; } = new PeakPlayerSnapshot[0];
    }
}
