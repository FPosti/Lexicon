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
                movie.Duration != 100 ||
                !movie.MovieGenres.Any(movieGenre => movieGenre.Genre.Name == "Drama")) ||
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

        var zemeckis = new Director { Name = "Robert Zemeckis" };
        var spielberg = new Director { Name = "Steven Spielberg" };
        var darabont = new Director { Name = "Frank Darabont" };
        var nolan = new Director { Name = "Christopher Nolan" };
        var bong = new Director { Name = "Bong Joon-ho" };
        var aronofsky = new Director { Name = "Darren Aronofsky" };
        var kosinski = new Director { Name = "Joseph Kosinski" };

        var usa = new Country { Name = "USA" };
        var southKorea = new Country { Name = "South Korea" };

        var drama = context.Genres.FirstOrDefault(genre => genre.Name == "Drama")
            ?? new Genre { Name = "Drama" };
        var romance = new Genre { Name = "Romance" };
        var adventure = new Genre { Name = "Adventure" };
        var war = new Genre { Name = "War" };
        var sciFi = new Genre { Name = "Sci-Fi" };
        var action = new Genre { Name = "Action" };
        var thriller = new Genre { Name = "Thriller" };

        var movies = new List<Movie>
        {
            new Movie
            {
                Title = "Forrest Gump",
                Year = 1994,
                Duration = 142,
                Director = zemeckis,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = drama },
                    new MovieGenre { Genre = romance }
                },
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
                MovieActors =
                {
                    new MovieActor { Actor = tomHanks, Role = "Forrest Gump" },
                    new MovieActor { Actor = robinWright, Role = "Jenny Curran" }
                }
            },
            new Movie
            {
                Title = "Cast Away",
                Year = 2000,
                Duration = 143,
                Director = zemeckis,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = drama },
                    new MovieGenre { Genre = adventure }
                },
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A FedEx engineer is stranded alone on a deserted island.",
                    Language = "English", Budget = 90_000_000m
                },
                Reviews = { new Review { ReviewerName = "Sara", Comment = "Wilsoooon!", Rating = 4 } },
                MovieActors =
                {
                    new MovieActor { Actor = tomHanks, Role = "Chuck Noland" },
                    new MovieActor { Actor = helenHunt, Role = "Kelly Frears" }
                }
            },
            new Movie
            {
                Title = "Saving Private Ryan",
                Year = 1998,
                Duration = 169,
                Director = spielberg,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = war },
                    new MovieGenre { Genre = drama }
                },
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
                MovieActors =
                {
                    new MovieActor { Actor = tomHanks, Role = "Captain John H. Miller" },
                    new MovieActor { Actor = mattDamon, Role = "Private James Francis Ryan" }
                }
            },
            new Movie
            {
                Title = "The Shawshank Redemption",
                Year = 1994,
                Duration = 142,
                Director = darabont,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = drama }
                },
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
                MovieActors =
                {
                    new MovieActor { Actor = timRobbins, Role = "Andy Dufresne" },
                    new MovieActor { Actor = morganFreeman, Role = "Ellis \"Red\" Redding" }
                }
            },
            new Movie
            {
                Title = "Inception",
                Year = 2010,
                Duration = 148,
                Director = nolan,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = sciFi },
                    new MovieGenre { Genre = action }
                },
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A thief steals secrets by entering the dreams of other people.",
                    Language = "English", Budget = 160_000_000m
                },
                Reviews = { new Review { ReviewerName = "Erik", Comment = "Needed to watch it twice.", Rating = 4 } },
                MovieActors =
                {
                    new MovieActor { Actor = leonardoDiCaprio, Role = "Dom Cobb" },
                    new MovieActor { Actor = elliotPage, Role = "Ariadne" }
                }
            },
            new Movie
            {
                Title = "Interstellar",
                Year = 2014,
                Duration = 169,
                Director = nolan,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = sciFi },
                    new MovieGenre { Genre = adventure },
                    new MovieGenre { Genre = drama }
                },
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
                MovieActors =
                {
                    new MovieActor { Actor = matthewMcConaughey, Role = "Cooper" },
                    new MovieActor { Actor = anneHathaway, Role = "Amelia Brand" },
                    new MovieActor { Actor = mattDamon, Role = "Dr. Mann" }
                }
            },
            new Movie
            {
                Title = "Parasite",
                Year = 2019,
                Duration = 132,
                Director = bong,
                Country = southKorea,
                MovieGenres =
                {
                    new MovieGenre { Genre = thriller },
                    new MovieGenre { Genre = drama }
                },
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A poor family schemes its way into working for a rich family.",
                    Language = "Korean", Budget = 11_400_000m
                },
                Reviews = { new Review { ReviewerName = "Omar", Comment = "Did not see that coming.", Rating = 5 } },
                MovieActors =
                {
                    new MovieActor { Actor = songKangHo, Role = "Kim Ki-taek" }
                }
            },
            new Movie
            {
                Title = "The Whale",
                Year = 2022,
                Duration = 117,
                Director = aronofsky,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = drama }
                },
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A reclusive teacher tries to reconnect with his teenage daughter.",
                    Language = "English", Budget = 3_000_000m
                },
                Reviews = { new Review { ReviewerName = "Lisa", Comment = "Heartbreaking performance.", Rating = 4 } },
                MovieActors =
                {
                    new MovieActor { Actor = brendanFraser, Role = "Charlie" }
                }
            },
            new Movie
            {
                Title = "Top Gun: Maverick",
                Year = 2022,
                Duration = 130,
                Director = kosinski,
                Country = usa,
                MovieGenres =
                {
                    new MovieGenre { Genre = action }
                },
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A veteran pilot trains a new generation for a dangerous mission.",
                    Language = "English", Budget = 170_000_000m
                },
                Reviews = { new Review { ReviewerName = "Erik", Comment = "Pure adrenaline.", Rating = 5 } },
                MovieActors =
                {
                    new MovieActor { Actor = tomCruise, Role = "Pete \"Maverick\" Mitchell" }
                }
            }
        };

        context.Movies.AddRange(movies);
        context.SaveChanges();
        transaction.Commit();
    }
}
