using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BepInEx.Configuration;
using Spectrum.PEAK.Session;

namespace Spectrum.PEAK.Connection;

internal sealed class PeakGameCommand
{
    public string CommandId { get; }
    public string Name { get; }
    public string TargetBroadcasterUserId { get; }
    public int TargetActorId { get; }

    public PeakGameCommand(string commandId, string name, string targetBroadcasterUserId, int targetActorId)
    {
        CommandId = commandId;
        Name = name;
        TargetBroadcasterUserId = targetBroadcasterUserId;
        TargetActorId = targetActorId;
    }
}

/// <summary>
/// Handles device pairing and the authenticated host connection.
/// The background task only reads immutable snapshots from the thread-safe
/// buffer; it never calls Unity, Photon, or PEAK APIs.
/// </summary>
internal sealed class PeakConnectionClient : IDisposable
{
    private const string ServiceBaseUrl = "https://spectrum-game-mods.rydrakeandlonk.workers.dev";
    private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<string> _hostToken;
    private readonly ConfigEntry<string> _broadcasterId;
    private readonly PeakSessionStateBuffer _sessionState;
    private readonly ConcurrentQueue<PeakGameCommand> _incomingCommands = new ConcurrentQueue<PeakGameCommand>();
    private readonly ConcurrentQueue<string> _outgoingMessages = new ConcurrentQueue<string>();
    private readonly ConcurrentDictionary<string, string> _completedCommandAcks = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, byte> _seenCommandIds = new ConcurrentDictionary<string, byte>(StringComparer.Ordinal);
    private readonly ConcurrentQueue<string> _commandHistory = new ConcurrentQueue<string>();
    private readonly CancellationTokenSource _shutdown = new CancellationTokenSource();
    private Task? _runner;
    private volatile string? _pairingCode;
    private volatile string? _verificationUri;
    private volatile string _pairingMessage = "Starting Spectrum connection…";

    public string PairingCode => _pairingCode ?? string.Empty;
    public string VerificationUri => _verificationUri ?? string.Empty;
    public string PairingMessage => _pairingMessage;

    public PeakConnectionClient(
        ConfigEntry<bool> enabled,
        ConfigEntry<string> hostToken,
        ConfigEntry<string> broadcasterId,
        PeakSessionStateBuffer sessionState)
    {
        _enabled = enabled;
        _hostToken = hostToken;
        _broadcasterId = broadcasterId;
        _sessionState = sessionState;
    }

    public void Start()
    {
        if (!_enabled.Value)
        {
            _pairingMessage = "Spectrum connection is disabled in the plugin configuration.";
            Plugin.Log.LogInfo(_pairingMessage);
            return;
        }
        if (_runner != null) return;
        _pairingMessage = "Connecting to Spectrum…";
        _runner = Task.Run(() => RunAsync(_shutdown.Token));
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_hostToken.Value) || string.IsNullOrWhiteSpace(_broadcasterId.Value))
                    await PairDeviceAsync(cancellationToken);

                await ConnectAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _pairingMessage = "Connection issue: " + exception.Message;
                Plugin.Log.LogWarning("Spectrum connection interrupted: " + exception.Message);
            }

            if (!cancellationToken.IsCancellationRequested)
                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
        }
    }

    private async Task PairDeviceAsync(CancellationToken cancellationToken)
    {
        using var response = await Http.PostAsync(
            ServiceBaseUrl + "/connect/peak/pairing/start",
            new StringContent("{}", Encoding.UTF8, "application/json"),
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var start = Deserialize<PairingStartResponse>(await response.Content.ReadAsStringAsync());
        var userCode = start.UserCode ?? throw new InvalidOperationException("Pairing code was missing.");
        var deviceCode = start.DeviceCode ?? throw new InvalidOperationException("Device code was missing.");
        var verificationUri = start.VerificationUri ?? ServiceBaseUrl;
        _pairingCode = userCode;
        _verificationUri = verificationUri;
        _pairingMessage = "Pairing required. Open Control Center to approve this game.";

        Plugin.Log.LogInfo("Spectrum pairing required. Open " + verificationUri + " and enter code " + userCode + ".");
        var pollUri = ServiceBaseUrl + "/connect/peak/pairing/poll";

        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            var body = Serialize(new PairingPollRequest { UserCode = userCode, DeviceCode = deviceCode });
            using var pollResponse = await Http.PostAsync(
                pollUri,
                new StringContent(body, Encoding.UTF8, "application/json"),
                cancellationToken);
            pollResponse.EnsureSuccessStatusCode();

            var poll = Deserialize<PairingPollResponse>(await pollResponse.Content.ReadAsStringAsync());
            if (poll.Status == "pending") continue;
            if (poll.Status == "expired")
                throw new InvalidOperationException("Spectrum pairing code expired. Restart the plugin to request a new code.");
            if (poll.Status != "authorized")
                throw new InvalidOperationException("Unexpected Spectrum pairing status: " + poll.Status);

            if (string.IsNullOrWhiteSpace(poll.HostToken) || string.IsNullOrWhiteSpace(poll.BroadcasterUserId))
                throw new InvalidOperationException("Spectrum pairing returned incomplete credentials.");

            _hostToken.Value = poll.HostToken;
            _broadcasterId.Value = poll.BroadcasterUserId;
            Plugin.Settings.Save();
            _pairingCode = null;
            _verificationUri = null;
            _pairingMessage = "Paired to @" + (poll.BroadcasterLogin ?? "your Twitch account") + ". Connecting…";
            Plugin.Log.LogInfo("Spectrum pairing approved for Twitch account " + (poll.BroadcasterLogin ?? "connected account") + ".");
            return;
        }
    }

    private async Task ConnectAsync(CancellationToken cancellationToken)
    {
        var broadcasterId = _broadcasterId.Value.Trim();
        if (string.IsNullOrWhiteSpace(broadcasterId) || string.IsNullOrWhiteSpace(_hostToken.Value))
            throw new InvalidOperationException("No saved PEAK pairing credentials are available.");

        var sessionId = Guid.NewGuid().ToString("N");
        var builder = new UriBuilder(ServiceBaseUrl)
        {
            Scheme = "wss",
            Path = "/connect/peak/" + Uri.EscapeDataString(broadcasterId),
            Query = "session_id=" + sessionId
        };

        using var socket = new ClientWebSocket();
        socket.Options.SetRequestHeader("Authorization", "Bearer " + _hostToken.Value);
        await socket.ConnectAsync(builder.Uri, cancellationToken);

        var ready = await ReceiveTextAsync(socket, TimeSpan.FromSeconds(10), cancellationToken);
        if (!ready.Contains("\"session.ready\""))
            throw new InvalidOperationException("Spectrum did not confirm the PEAK session handshake.");

        _pairingMessage = "Connected to Spectrum. PEAK session reporting and dashboard tests are active.";
        Plugin.Log.LogInfo("Connected to Spectrum Game Mods. PEAK session reporting and test commands are active.");
        string? lastReportedSnapshot = null;
        var nextPingAt = DateTime.UtcNow;
        var receiveTask = ReceiveTextAsync(socket, TimeSpan.FromSeconds(45), cancellationToken);

        // Keep one receive outstanding while the main loop sends snapshots,
        // heartbeats and Unity-thread execution acknowledgements.
        while (socket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            if (_sessionState.TryGetLatest(out var snapshot) && snapshot != null)
            {
                var payload = PeakSessionReporter.Serialize(snapshot);
                if (!String.Equals(payload, lastReportedSnapshot, StringComparison.Ordinal))
                {
                    await SendTextAsync(socket, payload, cancellationToken);
                    lastReportedSnapshot = payload;
                }
            }

            while (_outgoingMessages.TryDequeue(out var outgoing))
                await SendTextAsync(socket, outgoing, cancellationToken);

            if (DateTime.UtcNow >= nextPingAt)
            {
                await SendTextAsync(socket, "{\"type\":\"session.ping\"}", cancellationToken);
                nextPingAt = DateTime.UtcNow.AddSeconds(15);
            }

            if (receiveTask.IsCompleted)
            {
                var incoming = await receiveTask;
                HandleServerMessage(incoming);
                receiveTask = ReceiveTextAsync(socket, TimeSpan.FromSeconds(45), cancellationToken);
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
        }
    }

    private void HandleServerMessage(string json)
    {
        ServerMessage? message;
        try { message = Deserialize<ServerMessage>(json); }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning("Ignored an unreadable PEAK server message: " + exception.GetBaseException().Message);
            return;
        }

        if (message?.Type == "session.pong" || message?.Type == "session.state.ack" ||
            message?.Type == "command.ack.received") return;

        if (message?.Type != "game.command") return;
        var commandId = message.CommandId ?? "";
        var name = message.Name ?? "";
        var targetBroadcasterId = message.TargetBroadcasterUserId ?? "";
        var targetActorId = message.TargetActorId;
        if (!System.Text.RegularExpressions.Regex.IsMatch(commandId, "^[a-f0-9-]{16,64}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase) ||
            name.Length == 0 || name.Length > 80 ||
            !String.Equals(targetBroadcasterId, _broadcasterId.Value, StringComparison.Ordinal) ||
            targetActorId <= 0)
        {
            Plugin.Log.LogWarning("Rejected PEAK command with missing or mismatched Twitch-channel/player target identity.");
            return;
        }

        if (_completedCommandAcks.TryGetValue(commandId, out var previousAck))
        {
            _outgoingMessages.Enqueue(previousAck);
            return;
        }

        if (_seenCommandIds.TryAdd(commandId, 0))
            _incomingCommands.Enqueue(new PeakGameCommand(commandId, name, targetBroadcasterId, targetActorId));
    }

    public bool TryDequeueCommand(out PeakGameCommand? command)
    {
        return _incomingCommands.TryDequeue(out command);
    }

    /// <summary>Queues an execution result to be sent by the WebSocket thread.</summary>
    public void QueueCommandResult(string commandId, bool success, string message)
    {
        if (string.IsNullOrWhiteSpace(commandId)) return;
        var safeMessage = (message ?? "").Replace("\r", " ").Replace("\n", " ");
        if (safeMessage.Length > 300) safeMessage = safeMessage.Substring(0, 300);
        var ack = Serialize(new CommandAckMessage
        {
            Type = "command.ack",
            CommandId = commandId,
            Success = success,
            Message = safeMessage
        });
        _completedCommandAcks[commandId] = ack;
        _outgoingMessages.Enqueue(ack);
        _commandHistory.Enqueue(commandId);
        while (_commandHistory.Count > 100 && _commandHistory.TryDequeue(out var oldId))
        {
            if (!String.Equals(oldId, commandId, StringComparison.Ordinal))
            {
                _completedCommandAcks.TryRemove(oldId, out _);
                _seenCommandIds.TryRemove(oldId, out _);
            }
        }
    }

    private static async Task SendTextAsync(ClientWebSocket socket, string text, CancellationToken cancellationToken)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, cancellationToken);
    }

    private static async Task<string> ReceiveTextAsync(ClientWebSocket socket, TimeSpan timeout, CancellationToken cancellationToken)
    {
        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(timeout);
        using var stream = new MemoryStream();
        var buffer = new byte[2048];

        while (true)
        {
            var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), timeoutSource.Token);
            if (result.MessageType == WebSocketMessageType.Close)
                throw new WebSocketException("Spectrum closed the PEAK session connection.");
            if (result.MessageType != WebSocketMessageType.Text)
                throw new WebSocketException("Spectrum returned an unsupported WebSocket message type.");

            stream.Write(buffer, 0, result.Count);
            if (stream.Length > 16 * 1024)
                throw new WebSocketException("Spectrum session message exceeded the allowed size.");
            if (result.EndOfMessage) break;
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static T Deserialize<T>(string json)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return (T)new DataContractJsonSerializer(typeof(T)).ReadObject(stream)!;
    }

    private static string Serialize<T>(T value)
    {
        using var stream = new MemoryStream();
        new DataContractJsonSerializer(typeof(T)).WriteObject(stream, value);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    [DataContract]
    private sealed class ServerMessage
    {
        [DataMember(Name = "type")] public string? Type { get; set; }
        [DataMember(Name = "command_id")] public string? CommandId { get; set; }
        [DataMember(Name = "name")] public string? Name { get; set; }
        [DataMember(Name = "target_broadcaster_user_id")] public string? TargetBroadcasterUserId { get; set; }
        [DataMember(Name = "target_actor_id")] public int TargetActorId { get; set; }
    }

    [DataContract]
    private sealed class CommandAckMessage
    {
        [DataMember(Name = "type")] public string? Type { get; set; }
        [DataMember(Name = "command_id")] public string? CommandId { get; set; }
        [DataMember(Name = "success")] public bool Success { get; set; }
        [DataMember(Name = "message")] public string? Message { get; set; }
    }

    [DataContract]
    private sealed class PairingStartResponse
    {
        [DataMember(Name = "user_code")] public string? UserCode { get; set; }
        [DataMember(Name = "device_code")] public string? DeviceCode { get; set; }
        [DataMember(Name = "verification_uri")] public string? VerificationUri { get; set; }
    }

    [DataContract]
    private sealed class PairingPollRequest
    {
        [DataMember(Name = "user_code")] public string? UserCode { get; set; }
        [DataMember(Name = "device_code")] public string? DeviceCode { get; set; }
    }

    [DataContract]
    private sealed class PairingPollResponse
    {
        [DataMember(Name = "status")] public string? Status { get; set; }
        [DataMember(Name = "host_token")] public string? HostToken { get; set; }
        [DataMember(Name = "broadcaster_user_id")] public string? BroadcasterUserId { get; set; }
        [DataMember(Name = "broadcaster_login")] public string? BroadcasterLogin { get; set; }
    }

    public void Dispose()
    {
        _shutdown.Cancel();
        try { _runner?.Wait(TimeSpan.FromSeconds(2)); } catch { }
        _shutdown.Dispose();
    }
}
