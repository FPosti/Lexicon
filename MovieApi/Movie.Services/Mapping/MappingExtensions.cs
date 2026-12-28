using Movie.Core.DTOs;
using Movie.Core.DTOs.Mobile;
using Movie.Core.Entities;

namespace Movie.Services.Mapping;

// Här väljer vi vilka fält som kopieras mellan databasens modeller och API:ts DTO:er.
public static class MappingExtensions
{
    // Svaret visar genrens namn. När klienten skapar en film skickar den genrens id.
    public static MovieDto ToMovieDto(this VideoMovie movie)
    {
        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre.Name,
            Director = movie.Director?.Name,
            Country = movie.Country?.Name
        };
    }

    public static MovieDetailDto ToMovieDetailDto(this VideoMovie movie)
    {
        return new MovieDetailDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre.Name,
            Director = movie.Director?.Name,
            Country = movie.Country?.Name,
            Synopsis = movie.MovieDetails?.Synopsis ?? string.Empty,
            Language = movie.MovieDetails?.Language ?? string.Empty,
            Budget = movie.MovieDetails?.Budget ?? 0,
            Reviews = movie.Reviews.Select(r => r.ToReviewDto()).ToList(),
            Actors = movie.MovieActors.Select(ma => ma.Actor.ToActorDto()).ToList()
        };
    }

    public static MobileMovieCardDto ToMobileMovieCardDto(this VideoMovie movie, double? averageRating, int reviewCount)
    {
        return new MobileMovieCardDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            AverageRating = averageRating,
            ReviewCount = reviewCount
        };
    }

    public static MobileMovieDto ToMobileMovieDto(this VideoMovie movie, double? averageRating, IEnumerable<Review> latestReviews)
    {
        return new MobileMovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre.Name,
            Director = movie.Director?.Name,
            Country = movie.Country?.Name,
            Synopsis = movie.MovieDetails?.Synopsis ?? string.Empty,
            Language = movie.MovieDetails?.Language ?? string.Empty,
            Budget = movie.MovieDetails?.Budget ?? 0,
            AverageRating = averageRating,
            ReviewCount = movie.Reviews.Count,
            LatestReviews = latestReviews.Select(r => r.ToReviewDto()).ToList(),
            Actors = movie.MovieActors.Select(ma => ma.Actor.ToActorDto()).ToList()
        };
    }

    public static ReviewDto ToReviewDto(this Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };
    }

    public static ActorDto ToActorDto(this Actor actor)
    {
        return new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };
    }
    public static VideoMovie ToEntity(this MovieCreateDto dto)
    {
        return new VideoMovie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            GenreId = dto.GenreId,
            DirectorId = dto.DirectorId,
            CountryId = dto.CountryId,
            MovieDetails = new MovieDetails
            {
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            }
        };
    }

    public static Review ToEntity(this ReviewCreateDto dto, int movieId)
    {
        return new Review
        {
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating,
            MovieId = movieId
        };
    }

    public static Actor ToEntity(this ActorCreateDto dto)
    {
        return new Actor { Name = dto.Name, BirthYear = dto.BirthYear };
    }

    public static MoviePatchDto ToPatchDto(this VideoMovie movie)
    {
        return new MoviePatchDto
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            GenreId = movie.GenreId,
            DirectorId = movie.DirectorId,
            CountryId = movie.CountryId,
            Details = movie.MovieDetails is { } details ? new MovieDetailsPatchDto
            {
                Synopsis = details.Synopsis,
                Language = details.Language,
                Budget = details.Budget
            } : null
        };
    }
}
