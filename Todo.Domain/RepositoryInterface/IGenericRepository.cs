namespace Todo.Domain.RepositoryInterface
{
    public interface IGenericRepository<TDomain>  where TDomain : class
    {
        Task<IEnumerable<TDomain>> GetAllAsync();

        Task<TDomain> GetByIdAsync(object id);

        Task AddAsync(TDomain domain);

        Task<int> CommitAsync();
    }
}
