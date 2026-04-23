using P3ViTourr.Dtos.TourDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.TourServices
{
    public interface ITourService
    {
        Task<List<ResultTourDto>> GetAllToursAsync();
        Task<GetByIdTourDto> GetByIdTourAsync(string id);
        Task CreateTourAsync(CreateTourDto createTourDto);
        Task UpdateTourAsync(UpdateTourDto updateTourDto);
        Task DeleteTourAsync(string id);
    }
}