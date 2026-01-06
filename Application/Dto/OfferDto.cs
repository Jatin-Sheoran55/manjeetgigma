
using Microsoft.AspNetCore.Http;

namespace Application.Dto;

public record class OfferDto(IFormFile Image,
        string OfferTitle,
        string Description
);


