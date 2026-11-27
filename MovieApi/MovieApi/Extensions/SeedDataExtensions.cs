using System.Data;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Extensions;

public static class SeedDataExtensions
{
    public static void SeedData(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieApiContext>();
        using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);

        // The sample POST from section 2.5 may already have added this movie.
        if (context.Movies.Any(movie =>
                movie.Title != "Test Movie" || movie.Year != 2020 ||
                movie.Genre != "Drama" || movie.Duration != 100) ||
            context.Actors.Any())
        {
            return;
        }

        var tomHanks = new Actor { Name = "Tom Hanks", BirthYear = 1956 };
        var robinWright = new Actor { Name = "Robin Wright", BirthYear = 1966 };
        var helenHunt = new Actor { Name = "Helen Hunt", BirthYear = 1963 };
        var mattDamon = new Actor { Name = "Matt Damon", BirthYear = 1970 };
        var timRobbins = new Actor { Name = "Tim Robbins", BirthYear = 1958 };
        var morganFreeman = new Actor { Name = "Morgan Freeman", BirthYear = 1937 };
        var leonardoDiCaprio = new Actor { Name = "Leonardo DiCaprio", BirthYear = 1974 };
        var elliotPage = new Actor { Name = "Elliot Page", BirthYear = 1987 };
        var matthewMcConaughey = new Actor { Name = "Matthew McConaughey", BirthYear = 1969 };
        var anneHathaway = new Actor { Name = "Anne Hathaway", BirthYear = 1982 };
        var songKangHo = new Actor { Name = "Song Kang-ho", BirthYear = 1967 };
        var brendanFraser = new Actor { Name = "Brendan Fraser", BirthYear = 1968 };
        var tomCruise = new Actor { Name = "Tom Cruise", BirthYear = 1962 };

        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Forrest Gump", Year = 1994, Genre = "Drama", Duration = 142,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A kind man from Alabama witnesses decades of American history.",
                    Language = "English", Budget = 55_000_000m
                },
                Reviews =
                {
                    new Review { ReviewerName = "Anna", Comment = "Made me cry twice.", Rating = 5 },
                    new Review { ReviewerName = "Erik", Comment = "A bit long, but lovely.", Rating = 4 }
                },
                Actors = { tomHanks, robinWright }
            },
            new Movie
            {
                Title = "Cast Away", Year = 2000, Genre = "Drama", Duration = 143,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A FedEx engineer is stranded alone on a deserted island.",
                    Language = "English", Budget = 90_000_000m
                },
                Reviews = { new Review { ReviewerName = "Sara", Comment = "Wilsoooon!", Rating = 4 } },
                Actors = { tomHanks, helenHunt }
            },
            new Movie
            {
                Title = "Saving Private Ryan", Year = 1998, Genre = "War", Duration = 169,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A squad of soldiers searches for a paratrooper behind enemy lines.",
                    Language = "English", Budget = 70_000_000m
                },
                Reviews =
                {
                    new Review { ReviewerName = "Johan", Comment = "The opening is unforgettable.", Rating = 5 },
                    new Review { ReviewerName = "Lisa", Comment = "Too brutal for me.", Rating = 3 }
                },
                Actors = { tomHanks, mattDamon }
            },
            new Movie
            {
                Title = "The Shawshank Redemption", Year = 1994, Genre = "Drama", Duration = 142,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A banker sentenced to life in prison finds hope and friendship.",
                    Language = "English", Budget = 25_000_000m
                },
                Reviews =
                {
                    new Review { ReviewerName = "Anna", Comment = "Best movie ever made.", Rating = 5 },
                    new Review { ReviewerName = "Omar", Comment = "Hope is a good thing.", Rating = 5 }
                },
                Actors = { timRobbins, morganFreeman }
            },
            new Movie
            {
                Title = "Inception", Year = 2010, Genre = "Sci-Fi", Duration = 148,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A thief steals secrets by entering the dreams of other people.",
                    Language = "English", Budget = 160_000_000m
                },
                Reviews = { new Review { ReviewerName = "Erik", Comment = "Needed to watch it twice.", Rating = 4 } },
                Actors = { leonardoDiCaprio, elliotPage }
            },
            new Movie
            {
                Title = "Interstellar", Year = 2014, Genre = "Sci-Fi", Duration = 169,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Astronauts travel through a wormhole to find humanity a new home.",
                    Language = "English", Budget = 165_000_000m
                },
                Reviews =
                {
                    new Review { ReviewerName = "Sara", Comment = "That soundtrack!", Rating = 5 },
                    new Review { ReviewerName = "Johan", Comment = "Confusing ending.", Rating = 3 }
                },
                Actors = { matthewMcConaughey, anneHathaway, mattDamon }
            },
            new Movie
            {
                Title = "Parasite", Year = 2019, Genre = "Thriller", Duration = 132,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A poor family schemes its way into working for a rich family.",
                    Language = "Korean", Budget = 11_400_000m
                },
                Reviews = { new Review { ReviewerName = "Omar", Comment = "Did not see that coming.", Rating = 5 } },
                Actors = { songKangHo }
            },
            new Movie
            {
                Title = "The Whale", Year = 2022, Genre = "Drama", Duration = 117,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A reclusive teacher tries to reconnect with his teenage daughter.",
                    Language = "English", Budget = 3_000_000m
                },
                Reviews = { new Review { ReviewerName = "Lisa", Comment = "Heartbreaking performance.", Rating = 4 } },
                Actors = { brendanFraser }
            },
            new Movie
            {
                Title = "Top Gun: Maverick", Year = 2022, Genre = "Action", Duration = 130,
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A veteran pilot trains a new generation for a dangerous mission.",
                    Language = "English", Budget = 170_000_000m
                },
                Reviews = { new Review { ReviewerName = "Erik", Comment = "Pure adrenaline.", Rating = 5 } },
                Actors = { tomCruise }
            }
        };

        context.Movies.AddRange(movies);
        context.SaveChanges();
        transaction.Commit();
    }
}
