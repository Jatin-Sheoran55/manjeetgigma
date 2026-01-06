
using Application.Dto;
using Domain;

namespace Application;

public interface IOfferService
{
    Task<List<Offer>> GetAllAsync();
    Task <Offer?> GetByIdAsync (int id);
    Task<Offer> CreateAsync(OfferDto dto);
    Task<Offer?> UpdateAsync(int id, OfferDto dto);
    Task<bool> DeleteAsync(int id);
}
