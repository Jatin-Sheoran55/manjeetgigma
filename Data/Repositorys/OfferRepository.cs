

using Domain;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositorys;

public class OfferRepository : IOfferRepository
{
    private readonly ProjectContext _context;

    public OfferRepository(ProjectContext context)
    {
        _context = context;
    }

    public async Task<List<Offer>> GetAllAsync()
        => await _context.Offers.ToListAsync();

    public async Task<Offer?> GetByIdAsync(int id)
        => await _context.Offers.FindAsync(id);


    public async Task AddAsync(Offer offer)
    {
        await _context.Offers.AddAsync(offer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Offer offer)
    {
        _context.Offers.Update(offer);
        await _context.SaveChangesAsync();
    }

   

    public async Task DeleteAsync(int id)
    {
        var offer = await _context.Offers.FindAsync(id);
        if (offer != null)
        {
            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
        }
    }

}
