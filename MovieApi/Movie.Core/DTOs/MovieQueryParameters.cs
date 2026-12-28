namespace Movie.Core.DTOs;

/// <summary>
/// Filters for the movie list. All of them are optional.
/// </summary>
// Samlar filmfiltren. Page och PageSize kommer från basklassen PagingParameters.
public class MovieQueryParameters : PagingParameters
{
    /// <summary>Only movies in this genre, for example Drama.</summary>
    public string? Genre { get; set; }

    /// <summary>Only movies from this year, for example 2020.</summary>
    public int? Year { get; set; }

    /// <summary>Only movies with this actor, for example Tom Hanks.</summary>
    public string? Actor { get; set; }
}
