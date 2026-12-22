using ErikwnkCore;

namespace ReleaseUpdater.Core.Services;

/// <summary>
/// The link of a tracked song (where the user found the unreleased song: a video, a set, a post). It is free text that the user typed or
/// pasted, so before it is opened or put into a report as a link it is checked: only http and https, with a host.
/// </summary>
public static class TrackedSongLinks
{
    /// <summary>
    /// The address to open for what the user wrote: "https://..." as it is, "www.example.com/x" and "example.com/x" with https in front;
    /// null for anything else (empty, other schemes such as file: or javascript:, text with spaces, no host).
    /// </summary>
    public static string? Normalize(string? text)
    {
        // (A control character is no part of an address; the library refuses a space only. And a song is never on "localhost" or
        // on an address of a host without a dot, which the library accepts.)
        if (text is null || text.Any(char.IsControl) || !WebAddress.TryNormalize(text, out string address))
        {
            return null;
        }

        return new Uri(address).Host.Contains('.', StringComparison.Ordinal) ? address : null;
    }

    /// <summary>Whether a cell of a table looks like a link (begins with http://, https:// or www.): used to find the column of the links.</summary>
    public static bool LooksLikeLink(string? text)
    {
        string trimmed = text?.Trim() ?? string.Empty;

        return trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("www.", StringComparison.OrdinalIgnoreCase);
    }
}
