namespace DigitalWallet.Application.Contracts
{
    public interface IQuery<TIn, Tout> 
        where TIn: class 
        where Tout: class
    {
        Task<IReadOnlyList<Tout>> GetAllAsync(BaseSpecification<TIn, Tout> spec);

        //Task<Tout?> GetById(BaseSpecification<TIn, Tout> spec);

    }
}
