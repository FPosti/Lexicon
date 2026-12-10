using System.Data;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Entities;
using Movie.Core.Rules;

namespace Movie.Data.Seed;

public static class SeedData
{
    public static async Task InitAsync(MovieApiContext context)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        // Återanvänd genrer som redan finns och lägg till dem som saknas.
        var genres = new Dictionary<string, Genre>();
        foreach (var name in new[] { "Drama", "Romance", "Adventure", "War", "Sci-Fi", "Action", "Thriller", MovieRules.DocumentaryGenre })
        {
            var genre = await context.Genres.FirstOrDefaultAsync(genre => genre.Name == name);
            if (genre is null)
            {
                genre = new Genre { Name = name };
                context.Genres.Add(genre);
            }
            genres.Add(name, genre);
        }
        await context.SaveChangesAsync();

        // Hoppa över exempelmaterialet om katalogen redan innehåller filmer eller skådespelare.
        // Guidens första ”Test Movie” får finnas kvar när övriga exempel läggs till.
        if (await context.Movies.AnyAsync(movie =>
                movie.Title != "Test Movie" || movie.Year != 2020 ||
                movie.Duration != 100 ||
                movie.Genre.Name != "Drama") ||
            await context.Actors.AnyAsync())
        {
            await transaction.CommitAsync();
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

        var lindqvist = new Director { Name = "Anna Lindqvist" };

        var usa = new Country { Name = "USA" };
        var southKorea = new Country { Name = "South Korea" };

        var sweden = new Country { Name = "Sweden" };

        var movies = new List<VideoMovie>
        {
            new VideoMovie
            {
                Title = "Forrest Gump",
                Year = 1994,
                Duration = 142,
                Director = zemeckis,
                Country = usa,
                Genre = genres["Drama"],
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
            new VideoMovie
            {
                Title = "Cast Away",
                Year = 2000,
                Duration = 143,
                Director = zemeckis,
                Country = usa,
                Genre = genres["Drama"],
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
            new VideoMovie
            {
                Title = "Saving Private Ryan",
                Year = 1998,
                Duration = 169,
                Director = spielberg,
                Country = usa,
                Genre = genres["War"],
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
            new VideoMovie
            {
                Title = "The Shawshank Redemption",
                Year = 1994,
                Duration = 142,
                Director = darabont,
                Country = usa,
                Genre = genres["Drama"],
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
            new VideoMovie
            {
                Title = "Inception",
                Year = 2010,
                Duration = 148,
                Director = nolan,
                Country = usa,
                Genre = genres["Sci-Fi"],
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
            new VideoMovie
            {
                Title = "Interstellar",
                Year = 2014,
                Duration = 169,
                Director = nolan,
                Country = usa,
                Genre = genres["Sci-Fi"],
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
            new VideoMovie
            {
                Title = "Parasite",
                Year = 2019,
                Duration = 132,
                Director = bong,
                Country = southKorea,
                Genre = genres["Thriller"],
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
            new VideoMovie
            {
                Title = "The Whale",
                Year = 2022,
                Duration = 117,
                Director = aronofsky,
                Country = usa,
                Genre = genres["Drama"],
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
            new VideoMovie
            {
                Title = "Top Gun: Maverick",
                Year = 2022,
                Duration = 130,
                Director = kosinski,
                Country = usa,
                Genre = genres["Action"],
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
            },
            new VideoMovie
            {
                // En fiktiv film som gör det möjligt att prova dokumentärreglerna.
                Title = "Secrets of the Baltic Sea", Year = 2021, Duration = 58,
                Director = lindqvist, Country = sweden,
                Genre = genres[MovieRules.DocumentaryGenre],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A diver follows life in the Baltic Sea through four seasons.",
                    Language = "Swedish", Budget = 800_000m
                },
                Reviews = { new Review { ReviewerName = "Sara", Comment = "Beautiful and calm.", Rating = 4 } }
            }
        };

        context.Movies.AddRange(movies);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
