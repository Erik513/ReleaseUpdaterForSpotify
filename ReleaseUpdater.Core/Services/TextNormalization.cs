using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static ErikwnkCore.TextSimilarity;

namespace ReleaseUpdater.Core.Services;

/// <summary>Text comparison for titles and artists: normalizing (case, accents, extras), word splitting and similarity.</summary>
internal static class TextNormalization
{
    // How close (0-1, from the Levenshtein-based ratio in SimilarityRatio)
    // a title/artist needs to be to count as a match at all. Picked as a
    // moderate middle ground: tolerates the odd typo or missing word
    // without also matching songs that are actually just different.
    internal const double SimilarityThreshold = 0.8;

    /// <summary>
    /// How alike two titles are. Compares the whole titles, and also the
    /// titles without their "extras" (a bracketed part, "- Remastered 2011",
    /// "feat. X"), because Spotify's title often carries an extra that a
    /// hand-typed one lacks, or the other way round - and takes the better
    /// of the two. A match that is only close because of the second
    /// comparison is never an exact title (see ScoreCandidate), so it is
    /// still reported as "Similar", for a manual glance.
    /// </summary>
    internal static double TitleSimilarity(string trackedTitle, string candidateTitle)
    {
        double whole = SimilarityRatio(Normalize(trackedTitle), Normalize(candidateTitle), normalize: false);

        string trackedCore = Normalize(StripExtras(trackedTitle));
        string candidateCore = Normalize(StripExtras(candidateTitle));

        if (trackedCore.Length == 0 || candidateCore.Length == 0)
        {
            return whole;
        }

        return Math.Max(whole, SimilarityRatio(trackedCore, candidateCore, normalize: false));
    }

    // Removes (...) and [...] parts, a note after "->", a " - ..." suffix and a "feat./ft./featuring ..." tail.
    // ("with" is deliberately not one of them: "Dancing with Myself" is a title, not a credit.)
    internal static string StripExtras(string title)
    {
        string result = BracketedPart.Replace(title, " ");

        // A note of the user behind the title ("-> 10:43", a time of a set): not part of the song.
        int arrow = result.IndexOf("->", StringComparison.Ordinal);

        if (arrow >= 0)
        {
            result = result[..arrow];
        }

        int dash = result.IndexOf(" - ", StringComparison.Ordinal);

        if (dash >= 0)
        {
            result = result[..dash];
        }

        Match credit = FeatureCredit.Match(result);

        if (credit.Success)
        {
            result = result[..credit.Index];
        }

        return result;
    }

    internal static readonly Regex BracketedPart =
        new(@"\([^)]*\)|\[[^\]]*\]", RegexOptions.Compiled);

    internal static readonly Regex FeatureCredit =
        new(@"\s(feat|ft|featuring)\b\.?", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // A shorter artist name only counts as "contained" in a longer one from this many
    // letters on; a one- or two-letter credit ("A", "Ke") would match far too much.
    internal const int MinContainedNameLength = 3;

    /// <summary>
    /// Whether <paramref name="shorter"/> appears as a run of whole words
    /// inside <paramref name="longer"/> ("weeknd" in "the weeknd"). Equal
    /// word lists count, too short a name does not (see MinContainedNameLength)
    /// unless the lists are equal.
    /// </summary>
    internal static bool ContainsWords(string[] longer, string[] shorter)
    {
        if (shorter.Length == 0 || shorter.Length > longer.Length)
        {
            return false;
        }

        if (shorter.Length == longer.Length)
        {
            return shorter.SequenceEqual(longer, StringComparer.Ordinal);
        }

        if (string.Concat(shorter).Length < MinContainedNameLength)
        {
            return false;
        }

        for (int start = 0; start + shorter.Length <= longer.Length; start++)
        {
            bool all = true;

            for (int offset = 0; offset < shorter.Length && all; offset++)
            {
                all = string.Equals(longer[start + offset], shorter[offset], StringComparison.Ordinal);
            }

            if (all)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// The lowercased words of a name (runs of letters/digits). A name with
    /// no letters or digits at all ("!!!") is one word, as it is.
    /// </summary>
    internal static string[] Words(string value)
    {
        List<string> words = new();
        StringBuilder current = new();

        foreach (char character in FoldDiacritics(value.ToLower(CultureInfo.InvariantCulture)))
        {
            if (char.IsLetterOrDigit(character))
            {
                current.Append(character);
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            words.Add(current.ToString());
        }

        if (words.Count == 0)
        {
            string fallback = Normalize(value);

            if (fallback.Length > 0)
            {
                words.Add(fallback);
            }
        }

        return words.ToArray();
    }
}
