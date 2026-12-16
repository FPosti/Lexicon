namespace Movie.Core.Rules;

// Samlar gränser som används av flera tjänster.
public static class MovieRules
{
    public const int MaxReviewsPerMovie = 10;
    public const int MaxReviewsForOldMovie = 5;
    public const int OldMovieAgeInYears = 20;
    public const string DocumentaryGenre = "Documentary";
    public const int MaxActorsInDocumentary = 10;
    public const decimal MaxDocumentaryBudget = 1_000_000m;

    public static bool IsOld(int movieYear)
    {
        // Exakt 20 år ger fortfarande den vanliga recensionsgränsen.
        return DateTime.UtcNow.Year - movieYear > OldMovieAgeInYears;
    }

    public static int MaxReviewsFor(int movieYear)
    {
        return IsOld(movieYear) ? MaxReviewsForOldMovie : MaxReviewsPerMovie;
    }

    public static bool IsDocumentary(string genreName)
    {
        return string.Equals(genreName, DocumentaryGenre, StringComparison.OrdinalIgnoreCase);
    }
}
