using System;
using System.Collections;
using System.Reflection;
using System.Text;
using Spectrum.PEAK.Session;

namespace Spectrum.PEAK;

/// <summary>
/// Reads PEAK's existing session APIs on Unity's main thread. Reflection keeps
/// the CI build independent of a locally installed PEAK game directory.
/// </summary>
internal sealed class PeakSessionObserver
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private readonly PeakSessionStateBuffer _buffer;
    private string? _lastSignature;
    private bool _loggedUnavailable;
    private bool _loggedConnected;

    public PeakSessionObserver(PeakSessionStateBuffer buffer) => _buffer = buffer;

    public void Poll()
    {
        try
        {
            if (!TryReadSnapshot(out var snapshot) || snapshot == null)
            {
                if (!_loggedUnavailable)
                {
                    Plugin.Log.LogInfo("PEAK session APIs are not ready yet; session observation will retry.");
                    _loggedUnavailable = true;
                }
                return;
            }

            _loggedUnavailable = false;
            var signature = BuildSignature(snapshot);
            if (String.Equals(signature, _lastSignature, StringComparison.Ordinal))
                return;

            _buffer.Publish(snapshot);
            _lastSignature = signature;

            if (!_loggedConnected)
            {
                Plugin.Log.LogInfo("PEAK session observer is active; lobby and player state will be reported when it changes.");
                _loggedConnected = true;
            }

            Plugin.Log.LogDebug($"PEAK session changed: in-lobby={!String.IsNullOrWhiteSpace(snapshot.LobbyId)}, players={snapshot.Players.Count}, host={snapshot.IsHost}, run={snapshot.RunActive}.");
        }
        catch (Exception exception)
        {
            if (!_loggedUnavailable)
            {
                Plugin.Log.LogWarning("PEAK session observation failed and will retry: " + exception.GetBaseException().Message);
                _loggedUnavailable = true;
            }
        }
    }

    private static bool TryReadSnapshot(out PeakSessionSnapshot? snapshot)
    {
        snapshot = null;

        var netCode = ResolveType("Peak.Network.NetCode");
        if (netCode == null)
            return false;

        var session = ReadStaticProperty(netCode, "Session");
        var matchmaking = ReadStaticProperty(netCode, "Matchmaking");
        if (session == null || matchmaking == null)
            return false;

        // PEAK's session wrapper can lag behind Photon while joining the Airport/hub.
        // Photon is the authoritative fallback for room membership and room identity.
        var inRoom = ReadBool(session, "InRoom") || ReadPhotonBool("InRoom");
        var lobbyId = ReadString(matchmaking, "LobbyId");
        if (String.IsNullOrWhiteSpace(lobbyId) || lobbyId == "Disabled")
            lobbyId = ReadString(session, "RoomName");
        if (String.IsNullOrWhiteSpace(lobbyId) || lobbyId == "Disabled")
            lobbyId = ReadPhotonRoomName();

        var players = inRoom ? ReadPhotonPlayers() : Array.Empty<PeakPlayerSnapshot>();
        if (players == null)
            return false;

        snapshot = new PeakSessionSnapshot
        {
            LobbyId = String.IsNullOrWhiteSpace(lobbyId) ? null : lobbyId,
            RunActive = inRoom && ReadRunActive(),
            IsHost = inRoom && (ReadBool(session, "IsHost") || ReadPhotonBool("IsMasterClient")),
            LocalActorId = inRoom ? ReadLocalPhotonActorId() : 0,
            GameVersion = UnityEngine.Application.version,
            ModVersion = Plugin.PluginVersion,
            Players = players
        };

        return true;
    }

    private static PeakPlayerSnapshot[]? ReadPhotonPlayers()
    {
        var photonNetwork = ResolveType("Photon.Pun.PhotonNetwork");
        if (photonNetwork == null)
            return null;

        var playerList = photonNetwork.GetProperty("PlayerList", StaticFlags)?.GetValue(null) as IEnumerable;
        if (playerList == null)
            return null;

        var players = new System.Collections.Generic.List<PeakPlayerSnapshot>();
        foreach (var player in playerList)
        {
            if (player == null)
                continue;

            var actorId = ReadInt(player, "ActorNumber");
            if (actorId <= 0)
                continue;

            var name = ReadString(player, "NickName");
            players.Add(new PeakPlayerSnapshot
            {
                ActorId = actorId,
                Name = String.IsNullOrWhiteSpace(name) ? "Player " + actorId : name
            });
        }

        players.Sort((left, right) => left.ActorId.CompareTo(right.ActorId));
        return players.ToArray();
    }

    private static int ReadLocalPhotonActorId()
    {
        var photonNetwork = ResolveType("Photon.Pun.PhotonNetwork");
        if (photonNetwork == null) return 0;
        var localPlayer = photonNetwork.GetProperty("LocalPlayer", StaticFlags)?.GetValue(null);
        return localPlayer == null ? 0 : ReadInt(localPlayer, "ActorNumber");
    }

    private static bool ReadPhotonBool(string propertyName)
    {
        var photonNetwork = ResolveType("Photon.Pun.PhotonNetwork");
        return photonNetwork?.GetProperty(propertyName, StaticFlags)?.GetValue(null) is bool value && value;
    }

    private static string ReadPhotonRoomName()
    {
        var photonNetwork = ResolveType("Photon.Pun.PhotonNetwork");
        var room = photonNetwork?.GetProperty("CurrentRoom", StaticFlags)?.GetValue(null);
        return room == null ? String.Empty : ReadString(room, "Name");
    }

    private static bool ReadRunActive()
    {
        var runManagerType = ResolveType("RunManager");
        if (runManagerType == null)
            return false;

        var instance = ReadStaticProperty(runManagerType, "Instance");
        if (instance == null)
            return false;

        var startedField = runManagerType.GetField("runStarted", InstanceFlags);
        var timerField = runManagerType.GetField("timerActive", InstanceFlags);
        var started = startedField != null && startedField.GetValue(instance) is bool hasStarted && hasStarted;
        var timerActive = timerField != null && timerField.GetValue(instance) is bool isTimerActive && isTimerActive;
        return started && timerActive;
    }

    private static Type? ResolveType(string fullName)
    {
        var type = Type.GetType(fullName + ", Assembly-CSharp", throwOnError: false);
        if (type != null)
            return type;

        type = Type.GetType(fullName + ", PhotonUnityNetworking", throwOnError: false);
        if (type != null)
            return type;

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            type = assembly.GetType(fullName, throwOnError: false);
            if (type != null)
                return type;
        }

        return null;
    }

    private static object? ReadStaticProperty(Type type, string propertyName) =>
        type.GetProperty(propertyName, StaticFlags)?.GetValue(null);

    private static int ReadInt(object instance, string propertyName)
    {
        var value = instance.GetType().GetProperty(propertyName, InstanceFlags)?.GetValue(instance);
        return value == null ? 0 : Convert.ToInt32(value);
    }

    private static bool ReadBool(object instance, string propertyName)
    {
        var value = instance.GetType().GetProperty(propertyName, InstanceFlags)?.GetValue(instance);
        return value is bool result && result;
    }

    private static string ReadString(object instance, string propertyName)
    {
        var value = instance.GetType().GetProperty(propertyName, InstanceFlags)?.GetValue(instance);
        return value as string ?? String.Empty;
    }

    private static string BuildSignature(PeakSessionSnapshot snapshot)
    {
        var builder = new StringBuilder();
        builder.Append(snapshot.LobbyId).Append('|')
            .Append(snapshot.RunActive).Append('|')
            .Append(snapshot.IsHost).Append('|')
            .Append(snapshot.LocalActorId).Append('|')
            .Append(snapshot.GameVersion).Append('|')
            .Append(snapshot.ModVersion);

        foreach (var player in snapshot.Players)
            builder.Append('|').Append(player.ActorId).Append(':').Append(player.Name);

        return builder.ToString();
    }
}
