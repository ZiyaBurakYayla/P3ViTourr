using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Dtos.DestinationDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.DestinationServices
{
    public interface IDestinationService
    {
        Task<List<ResultDestinationDto>> GetAllDestinationsAsync();
        Task<UpdateDestinationDto> GetByIdDestinationAsync(string id);
        Task CreateDestinationAsync(CreateDestinationDto createDestinationDto);
        Task UpdateDestinationAsync(UpdateDestinationDto updateDestinationDto);
        Task DeleteDestinationAsync(string id);
    }
}