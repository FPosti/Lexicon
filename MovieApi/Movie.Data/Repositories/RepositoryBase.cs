namespace Movie.Data.Repositories;

public abstract class RepositoryBase<T> where T : class
{
    protected readonly MovieApiContext Context;

    protected RepositoryBase(MovieApiContext context)
    {
        Context = context;
    }

    public void Add(T entity) => Context.Set<T>().Add(entity);

    public void Update(T entity) => Context.Set<T>().Update(entity);

    public void Remove(T entity) => Context.Set<T>().Remove(entity);
}
