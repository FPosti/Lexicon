namespace Movie.Core.DTOs;

// Samlar filmfiltren. Page och PageSize kommer från basklassen PagingParameters.
public class MovieQueryParameters : PagingParameters
{
    public string? Genre { get; set; }
    public int? Year { get; set; }
    public string? Actor { get; set; }
}
