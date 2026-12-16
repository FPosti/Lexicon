using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Movie.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeGenreToOneToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GenreId",
                table: "Movies",
                type: "int",
                nullable: true);

            // Behåll genren med lägst id när filmen tidigare hade flera.
            // En film utan tidigare genre får den nya kategorin Uncategorized.
            migrationBuilder.Sql("""
                UPDATE movie
                SET GenreId = existing.GenreId
                FROM dbo.Movies AS movie
                INNER JOIN (
                    SELECT MovieId, MIN(GenreId) AS GenreId
                    FROM dbo.MovieGenres
                    GROUP BY MovieId
                ) AS existing ON movie.Id = existing.MovieId;

                IF EXISTS (SELECT 1 FROM dbo.Movies WHERE GenreId IS NULL)
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM dbo.Genres WHERE Name = N'Uncategorized')
                        INSERT INTO dbo.Genres (Name) VALUES (N'Uncategorized');

                    UPDATE dbo.Movies
                    SET GenreId = (SELECT MIN(Id) FROM dbo.Genres WHERE Name = N'Uncategorized')
                    WHERE GenreId IS NULL;
                END;
                """);

            // Gör genren obligatorisk först när alla befintliga filmer har fått ett genre-id.
            migrationBuilder.AlterColumn<int>(
                name: "GenreId",
                table: "Movies",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropTable(name: "MovieGenres");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_GenreId",
                table: "Movies");

            migrationBuilder.CreateTable(
                name: "MovieGenres",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieGenres", x => new { x.MovieId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_MovieGenres_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieGenres_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO dbo.MovieGenres (MovieId, GenreId)
                SELECT Id, GenreId FROM dbo.Movies;
                """);

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "Movies");

            migrationBuilder.CreateIndex(
                name: "IX_MovieGenres_GenreId",
                table: "MovieGenres",
                column: "GenreId");
        }
    }
}
