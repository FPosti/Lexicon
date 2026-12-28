using Movie.Contracts;
using Movie.Core.DomainContracts;

namespace Movie.Services;

public class ServiceManager : IServiceManager
{
    // Lazy skapar varje tjänst första gången den används under anropet.
    private readonly Lazy<IMovieService> _movies;
    private readonly Lazy<IActorService> _actors;
    private readonly Lazy<IReviewService> _reviews;
    private readonly Lazy<IReportService> _reports;
    private readonly Lazy<IMobileMovieService> _mobileMovies;
    private readonly Lazy<IAuthService> _auth;

    public ServiceManager(IUnitOfWork uow, IUserAccountRepository users, ITokenService tokens)
    {
        _movies = new Lazy<IMovieService>(() => new MovieService(uow));
        _actors = new Lazy<IActorService>(() => new ActorService(uow));
        _reviews = new Lazy<IReviewService>(() => new ReviewService(uow));
        _reports = new Lazy<IReportService>(() => new ReportService(uow));
        _mobileMovies = new Lazy<IMobileMovieService>(() => new MobileMovieService(uow));
        _auth = new Lazy<IAuthService>(() => new AuthService(users, tokens));
    }

    public IMovieService Movies => _movies.Value;
    public IActorService Actors => _actors.Value;
    public IReviewService Reviews => _reviews.Value;
    public IReportService Reports => _reports.Value;
    public IMobileMovieService MobileMovies => _mobileMovies.Value;
    public IAuthService Auth => _auth.Value;
}
