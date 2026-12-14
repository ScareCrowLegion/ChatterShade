using System;
using System.Collections.Generic;

namespace ChatterShade;

internal sealed class ConfigurationHistory
{
    private const int MaxHistoryEntries = 20;

    private readonly List<UndoEntry> undoEntries = new();

    public bool CanUndo => undoEntries.Count > 0;

    public int Count => undoEntries.Count;

    public string? NextUndoDescription => CanUndo ? undoEntries[^1].Description : null;


    public void Record(
        ConfigurationSnapshot previousState,
        Configuration currentConfiguration,
        string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "An undo description is required.",
                nameof(description));

        if (previousState == ConfigurationSnapshot.Capture(currentConfiguration))
            return;

        undoEntries.Add(new UndoEntry(previousState, description));

        if (undoEntries.Count > MaxHistoryEntries)
            undoEntries.RemoveAt(0);
    }

    public bool TryUndo(
        Configuration configuration,
        out string description)
    {
        description = string.Empty;

        if (!CanUndo)
            return false;

        var entry = undoEntries[^1];
        undoEntries.RemoveAt(undoEntries.Count - 1);

        entry.Snapshot.Restore(configuration);
        configuration.Save();

        description = entry.Description;
        return true;
    }

    public void Clear()
    {
        undoEntries.Clear();
    }

    private sealed record UndoEntry(
        ConfigurationSnapshot Snapshot,
        string Description);
}
