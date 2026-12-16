using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Movie.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieActorWithRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieActors",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    ActorId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieActors", x => new { x.MovieId, x.ActorId });
                    table.ForeignKey(
                        name: "FK_MovieActors_Actors_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Actors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieActors_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieActors_ActorId",
                table: "MovieActors",
                column: "ActorId");

            // Copy existing links before removing the implicit join table.
            migrationBuilder.Sql(
                """
                EXEC(N'
                    INSERT INTO [MovieActors] ([MovieId], [ActorId], [Role])
                    SELECT oldLink.[MoviesId], oldLink.[ActorsId], COALESCE(guide.[Role], N''Unknown'')
                    FROM [ActorMovie] AS oldLink
                    INNER JOIN [Movies] AS movie ON movie.[Id] = oldLink.[MoviesId]
                    INNER JOIN [Actors] AS actor ON actor.[Id] = oldLink.[ActorsId]
                    LEFT JOIN (VALUES
                        (N''Forrest Gump'', 1994, N''Tom Hanks'', N''Forrest Gump''),
                        (N''Forrest Gump'', 1994, N''Robin Wright'', N''Jenny Curran''),
                        (N''Cast Away'', 2000, N''Tom Hanks'', N''Chuck Noland''),
                        (N''Cast Away'', 2000, N''Helen Hunt'', N''Kelly Frears''),
                        (N''Saving Private Ryan'', 1998, N''Tom Hanks'', N''Captain John H. Miller''),
                        (N''Saving Private Ryan'', 1998, N''Matt Damon'', N''Private James Francis Ryan''),
                        (N''The Shawshank Redemption'', 1994, N''Tim Robbins'', N''Andy Dufresne''),
                        (N''The Shawshank Redemption'', 1994, N''Morgan Freeman'', N''Ellis "Red" Redding''),
                        (N''Inception'', 2010, N''Leonardo DiCaprio'', N''Dom Cobb''),
                        (N''Inception'', 2010, N''Elliot Page'', N''Ariadne''),
                        (N''Interstellar'', 2014, N''Matthew McConaughey'', N''Cooper''),
                        (N''Interstellar'', 2014, N''Anne Hathaway'', N''Amelia Brand''),
                        (N''Interstellar'', 2014, N''Matt Damon'', N''Dr. Mann''),
                        (N''Parasite'', 2019, N''Song Kang-ho'', N''Kim Ki-taek''),
                        (N''The Whale'', 2022, N''Brendan Fraser'', N''Charlie''),
                        (N''Top Gun: Maverick'', 2022, N''Tom Cruise'', N''Pete "Maverick" Mitchell'')
                    ) AS guide ([Title], [Year], [Actor], [Role])
                        ON guide.[Title] = movie.[Title]
                        AND guide.[Year] = movie.[Year]
                        AND guide.[Actor] = actor.[Name];
                ');
                """);

            migrationBuilder.DropTable(
                name: "ActorMovie");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActorMovie",
                columns: table => new
                {
                    ActorsId = table.Column<int>(type: "int", nullable: false),
                    MoviesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActorMovie", x => new { x.ActorsId, x.MoviesId });
                    table.ForeignKey(
                        name: "FK_ActorMovie_Actors_ActorsId",
                        column: x => x.ActorsId,
                        principalTable: "Actors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActorMovie_Movies_MoviesId",
                        column: x => x.MoviesId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActorMovie_MoviesId",
                table: "ActorMovie",
                column: "MoviesId");

            migrationBuilder.Sql(
                """
                EXEC(N'
                    INSERT INTO [ActorMovie] ([ActorsId], [MoviesId])
                    SELECT [ActorId], [MovieId]
                    FROM [MovieActors];
                ');
                """);

            migrationBuilder.DropTable(
                name: "MovieActors");
        }
    }
}
