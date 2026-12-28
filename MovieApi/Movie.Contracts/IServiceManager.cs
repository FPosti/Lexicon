namespace Movie.Contracts;

// Controllers hämtar filmtjänsten, skådespelartjänsten och övriga tjänster här.
public interface IServiceManager
{
    IMovieService Movies { get; }
    IActorService Actors { get; }
    IReviewService Reviews { get; }
    IReportService Reports { get; }
    IMobileMovieService MobileMovies { get; }
    IAuthService Auth { get; }
}
