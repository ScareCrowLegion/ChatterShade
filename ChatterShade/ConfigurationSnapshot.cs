using System.Numerics;

namespace ChatterShade;

/// <summary>
/// Captures the undoable configuration settings.
/// Saved speaker profiles and appearance presets are deliberately excluded.
/// </summary>
internal sealed record ConfigurationSnapshot(
    bool Enabled,
    bool IsConfigWindowMovable,
    bool StandardDialogueEnabled,
    bool DarkDialogueEnabled,
    DialogueBackgroundMode StandardBackgroundMode,
    DialogueBackgroundMode DarkBackgroundMode,
    float StandardBackgroundOpacity,
    float DarkBackgroundOpacity,
    Vector4 DialogueTextColor,
    Vector4 DarkDialogueTextColor,
    Vector4 DialogueBackgroundTint,
    Vector4 DarkDialogueBackgroundTint,
    bool NpcNameColorEnabled,
    Vector4 NpcNameColor)
{
    public static ConfigurationSnapshot Capture(Configuration configuration)
    {
        return new ConfigurationSnapshot(
            configuration.Enabled,
            configuration.IsConfigWindowMovable,
            configuration.StandardDialogueEnabled,
            configuration.DarkDialogueEnabled,
            configuration.StandardBackgroundMode,
            configuration.DarkBackgroundMode,
            configuration.StandardBackgroundOpacity,
            configuration.DarkBackgroundOpacity,
            configuration.DialogueTextColor,
            configuration.DarkDialogueTextColor,
            configuration.DialogueBackgroundTint,
            configuration.DarkDialogueBackgroundTint,
            configuration.NpcNameColorEnabled,
            configuration.NpcNameColor);
    }

    public void Restore(Configuration configuration)
    {
        configuration.Enabled = Enabled;
        configuration.IsConfigWindowMovable = IsConfigWindowMovable;

        configuration.StandardDialogueEnabled = StandardDialogueEnabled;
        configuration.DarkDialogueEnabled = DarkDialogueEnabled;

        configuration.StandardBackgroundMode = StandardBackgroundMode;
        configuration.DarkBackgroundMode = DarkBackgroundMode;

        configuration.StandardBackgroundOpacity = StandardBackgroundOpacity;
        configuration.DarkBackgroundOpacity = DarkBackgroundOpacity;

        configuration.DialogueTextColor = DialogueTextColor;
        configuration.DarkDialogueTextColor = DarkDialogueTextColor;

        configuration.DialogueBackgroundTint = DialogueBackgroundTint;
        configuration.DarkDialogueBackgroundTint = DarkDialogueBackgroundTint;

        configuration.NpcNameColorEnabled = NpcNameColorEnabled;
        configuration.NpcNameColor = NpcNameColor;
    }
}
