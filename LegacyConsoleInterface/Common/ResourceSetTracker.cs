using System;

namespace LegacyConsoleInterface.Common;

/// <summary>
/// Tracks the health style that was active before the mod selected the legacy console style,
/// so turning the option off restores that style instead of forcing the default one.
/// Pure decision logic, kept free of Terraria types for tests.
/// </summary>
public sealed class ResourceSetTracker
{
    public const string FallbackKey = "New";

    public string PreviousKey { get; private set; } = string.Empty;

    /// <summary>
    /// Returns the style key to switch to, or an empty string when the active style already fits.
    /// </summary>
    public string NextKey(string activeKey, bool wantLegacy, string legacyKey)
    {
        if (string.IsNullOrEmpty(legacyKey))
            return string.Empty;

        bool onLegacy = string.Equals(activeKey, legacyKey, StringComparison.Ordinal);
        if (wantLegacy)
        {
            if (onLegacy)
                return string.Empty;
            if (!string.IsNullOrEmpty(activeKey))
                PreviousKey = activeKey;
            return legacyKey;
        }

        if (!onLegacy)
            return string.Empty;
        string restore = string.IsNullOrEmpty(PreviousKey) || string.Equals(PreviousKey, legacyKey, StringComparison.Ordinal)
            ? FallbackKey
            : PreviousKey;
        PreviousKey = string.Empty;
        return restore;
    }

    public void Reset()
    {
        PreviousKey = string.Empty;
    }
}
