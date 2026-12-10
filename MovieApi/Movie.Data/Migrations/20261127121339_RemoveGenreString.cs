using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Movie.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGenreString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Convert the old genre text and enrich the tutorial movies before dropping the column.
            migrationBuilder.Sql(
                """
                EXEC(N'
                    DECLARE @GuideMovies TABLE (
                        [Title] nvarchar(100) NOT NULL,
                        [Year] int NOT NULL,
                        [Duration] int NOT NULL,
                        [Director] nvarchar(100) NOT NULL,
                        [Country] nvarchar(50) NOT NULL,
                        [PrimaryGenre] nvarchar(50) NOT NULL,
                        [ExtraGenre1] nvarchar(50) NULL,
                        [ExtraGenre2] nvarchar(50) NULL
                    );

                    INSERT INTO @GuideMovies
                    VALUES
                        (N''Forrest Gump'', 1994, 142, N''Robert Zemeckis'', N''USA'', N''Drama'', N''Romance'', NULL),
                        (N''Cast Away'', 2000, 143, N''Robert Zemeckis'', N''USA'', N''Drama'', N''Adventure'', NULL),
                        (N''Saving Private Ryan'', 1998, 169, N''Steven Spielberg'', N''USA'', N''War'', N''Drama'', NULL),
                        (N''The Shawshank Redemption'', 1994, 142, N''Frank Darabont'', N''USA'', N''Drama'', NULL, NULL),
                        (N''Inception'', 2010, 148, N''Christopher Nolan'', N''USA'', N''Sci-Fi'', N''Action'', NULL),
                        (N''Interstellar'', 2014, 169, N''Christopher Nolan'', N''USA'', N''Sci-Fi'', N''Adventure'', N''Drama''),
                        (N''Parasite'', 2019, 132, N''Bong Joon-ho'', N''South Korea'', N''Thriller'', N''Drama'', NULL),
                        (N''The Whale'', 2022, 117, N''Darren Aronofsky'', N''USA'', N''Drama'', NULL, NULL),
                        (N''Top Gun: Maverick'', 2022, 130, N''Joseph Kosinski'', N''USA'', N''Action'', NULL, NULL);

                    DECLARE @ExistingGuideMovies TABLE (
                        [MovieId] int PRIMARY KEY,
                        [Director] nvarchar(100) NOT NULL,
                        [Country] nvarchar(50) NOT NULL,
                        [ExtraGenre1] nvarchar(50) NULL,
                        [ExtraGenre2] nvarchar(50) NULL
                    );

                    INSERT INTO @ExistingGuideMovies
                    SELECT movie.[Id], guide.[Director], guide.[Country], guide.[ExtraGenre1], guide.[ExtraGenre2]
                    FROM [Movies] AS movie
                    INNER JOIN @GuideMovies AS guide ON guide.[Title] = movie.[Title]
                        AND guide.[Year] = movie.[Year]
                        AND guide.[Duration] = movie.[Duration]
                        AND guide.[PrimaryGenre] = movie.[Genre];

                    INSERT INTO [Directors] ([Name])
                    SELECT DISTINCT movie.[Director]
                    FROM @ExistingGuideMovies AS movie
                    WHERE NOT EXISTS (SELECT 1 FROM [Directors] AS director WHERE director.[Name] = movie.[Director]);

                    INSERT INTO [Countries] ([Name])
                    SELECT DISTINCT movie.[Country]
                    FROM @ExistingGuideMovies AS movie
                    WHERE NOT EXISTS (SELECT 1 FROM [Countries] AS country WHERE country.[Name] = movie.[Country]);

                    UPDATE movie
                    SET [DirectorId] = COALESCE(movie.[DirectorId], director.[Id]),
                        [CountryId] = COALESCE(movie.[CountryId], country.[Id])
                    FROM [Movies] AS movie
                    INNER JOIN @ExistingGuideMovies AS guide ON guide.[MovieId] = movie.[Id]
                    CROSS APPLY (SELECT MIN([Id]) AS [Id] FROM [Directors] WHERE [Name] = guide.[Director]) AS director
                    CROSS APPLY (SELECT MIN([Id]) AS [Id] FROM [Countries] WHERE [Name] = guide.[Country]) AS country;

                    DECLARE @MovieGenreNames TABLE ([MovieId] int NOT NULL, [GenreName] nvarchar(max) NOT NULL);

                    INSERT INTO @MovieGenreNames
                    SELECT [Id], [Genre] FROM [Movies] WHERE LEN(LTRIM(RTRIM([Genre]))) > 0
                    UNION
                    SELECT guide.[MovieId], extra.[Name]
                    FROM @ExistingGuideMovies AS guide
                    CROSS APPLY (VALUES (guide.[ExtraGenre1]), (guide.[ExtraGenre2])) AS extra ([Name])
                    WHERE extra.[Name] IS NOT NULL;

                    INSERT INTO [Genres] ([Name])
                    SELECT DISTINCT movie.[GenreName]
                    FROM @MovieGenreNames AS movie
                    WHERE NOT EXISTS (SELECT 1 FROM [Genres] AS genre WHERE genre.[Name] = movie.[GenreName]);

                    INSERT INTO [MovieGenres] ([MovieId], [GenreId])
                    SELECT DISTINCT movie.[MovieId], genre.[Id]
                    FROM @MovieGenreNames AS movie
                    CROSS APPLY (SELECT MIN([Id]) AS [Id] FROM [Genres] WHERE [Name] = movie.[GenreName]) AS genre
                    WHERE NOT EXISTS (
                        SELECT 1 FROM [MovieGenres] AS link
                        WHERE link.[MovieId] = movie.[MovieId] AND link.[GenreId] = genre.[Id]
                    );
                ');
                """);

            migrationBuilder.DropColumn(
                name: "Genre",
                table: "Movies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Genre",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                EXEC(N'
                    UPDATE movie
                    SET [Genre] = COALESCE(firstGenre.[Name], N'''')
                    FROM [Movies] AS movie
                    OUTER APPLY (
                        SELECT TOP (1) genre.[Name]
                        FROM [MovieGenres] AS link
                        INNER JOIN [Genres] AS genre ON genre.[Id] = link.[GenreId]
                        WHERE link.[MovieId] = movie.[Id]
                        ORDER BY link.[GenreId]
                    ) AS firstGenre;
                ');
                """);
        }
    }
}
