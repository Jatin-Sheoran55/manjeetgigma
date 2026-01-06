

using Application.Dto;
using Data.Repositorys;
using Domain;
using Microsoft.AspNetCore.Hosting;

namespace Application;

public class OfferService : IOfferService
{
    private readonly IOfferRepository _repo;
    private readonly IWebHostEnvironment _env;


    public OfferService(IOfferRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    public async Task<List<Offer>> GetAllAsync()
        =>await _repo.GetAllAsync();

    public async Task<Offer> GetByIdAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<Offer> CreateAsync(OfferDto dto)
    {
        var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);

        var imagesPath = Path.Combine(
            _env.ContentRootPath,
            "wwwroot",
            "images"
        );

        if (!Directory.Exists(imagesPath))
        {
            Directory.CreateDirectory(imagesPath);
        }

        var filePath = Path.Combine(imagesPath, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await dto.Image.CopyToAsync(stream);

        var offer = new Offer
        {
            ImageUrl = "/images/" + fileName,
            OfferTitle = dto.OfferTitle,
            Description = dto.Description,
        };

        await _repo.AddAsync(offer);
        return offer;
    }

    public async Task<Offer?> UpdateAsync(int id, OfferDto dto)
    {
        var offer = await _repo.GetByIdAsync(id);
        if(offer == null) return null;

        if(dto.Image != null)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
            var imagesPath = Path.Combine(
     _env.ContentRootPath,
     "wwwroot",
     "images"
 );

            if (!Directory.Exists(imagesPath))
            {
                Directory.CreateDirectory(imagesPath);
            }

            var filePath = Path.Combine(imagesPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.Image.CopyToAsync(stream);


            offer.ImageUrl = "/images/" + fileName;
        }

        offer.OfferTitle = dto.OfferTitle;
        offer.Description = dto.Description;

        await _repo.UpdateAsync(offer);
        return offer;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var offer = await _repo.GetByIdAsync(id);
        if(offer == null) return false;

        await _repo.DeleteAsync(id);
        return true;
    }

    
}
