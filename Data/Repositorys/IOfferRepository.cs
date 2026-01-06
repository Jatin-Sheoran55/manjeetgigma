

using Domain;

namespace Data.Repositorys;

public interface IOfferRepository
{
    Task<List<Offer>> GetAllAsync();
    Task<Offer> GetByIdAsync(int id);
    Task AddAsync (Offer offer);
    Task UpdateAsync (Offer offer);
    Task DeleteAsync (int id);
}
