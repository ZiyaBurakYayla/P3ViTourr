using P3ViTourr.Dtos.ReviewDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.ReviewServices
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<List<ResultReviewByTourIdDto>> GetReviewsByTourIdAsync(string tourId);
        Task<GetByIdReviewDto> GetReviewByIdAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
    }
}