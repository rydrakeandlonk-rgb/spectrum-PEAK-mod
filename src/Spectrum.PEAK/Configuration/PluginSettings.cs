using BepInEx.Configuration;
using UnityEngine;

namespace Spectrum.PEAK.Configuration;

/// <summary>Local connection and diagnostic settings.</summary>
internal sealed class PluginSettings
{
    private const int CurrentConfigVersion = 1;
    private readonly ConfigFile _config;

    public ConfigEntry<bool> EnableIntegration { get; }
    public ConfigEntry<bool> VerboseLogging { get; }
    public ConfigEntry<KeyCode> ConsoleToggleKey { get; }
    public ConfigEntry<string> HostToken { get; }
    public ConfigEntry<string> BroadcasterUserId { get; }
    public ConfigEntry<string> BlockedItemIds { get; }
    public ConfigEntry<bool> DefaultExclusionsSeeded { get; }
    public ConfigEntry<int> DefaultExclusionsVersion { get; }
    private ConfigEntry<int> ConfigVersion { get; }

    public PluginSettings(ConfigFile config)
    {
        _config = config;
        EnableIntegration = config.Bind(
            "Connection",
            "EnableIntegration",
            true,
            "Enable the Spectrum connection and device-code pairing flow.");

        HostToken = config.Bind(
            "Connection",
            "HostToken",
            "",
            "Private credential issued by Spectrum during pairing. Do not share this value.");

        BroadcasterUserId = config.Bind(
            "Connection",
            "BroadcasterUserId",
            "",
            "Twitch account ID associated with this paired PEAK installation.");

        BlockedItemIds = config.Bind(
            "Item Catalogue",
            "BlockedItemIds",
            "",
            "Semicolon-separated PEAK item database keys excluded from random item rewards.");

        DefaultExclusionsSeeded = config.Bind(
            "Item Catalogue",
            "DefaultExclusionsSeeded",
            false,
            "Legacy internal migration flag for the initial default item exclusions.");

        DefaultExclusionsVersion = config.Bind(
            "Item Catalogue",
            "DefaultExclusionsVersion",
            0,
            "Internal version for applying new default random-spawn exclusions to existing installations.");

        VerboseLogging = config.Bind(
            "Diagnostics",
            "VerboseLogging",
            false,
            "Enable additional diagnostic logging. Credentials are never logged.");

        ConsoleToggleKey = config.Bind(
            "Diagnostics",
            "ConsoleToggleKey",
            KeyCode.F10,
            "Keyboard key used to open or close the in-game Spectrum live log console.");

        ConfigVersion = config.Bind(
            "General",
            "ConfigVersion",
            0,
            "Internal configuration migration version.");

        if (ConfigVersion.Value < CurrentConfigVersion)
        {
            EnableIntegration.Value = true;
            ConfigVersion.Value = CurrentConfigVersion;
            _config.Save();
        }
    }

    public void Save() => _config.Save();
}
