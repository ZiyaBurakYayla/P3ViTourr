using AutoMapper;
using MongoDB.Driver;
using P3ViTourr.Dtos.ReviewDtos;
using P3ViTourr.Entities;
using P3ViTourr.Services.OpenAIServices;
using P3ViTourr.Settings;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.ReviewServices
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        private readonly IOpenAIToxicityService _openAIToxicityService;

        public ReviewService(IMapper mapper, IDatabaseSettings databaseSettings, IOpenAIToxicityService openAIToxicityService)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reviewCollection = database.GetCollection<Review>(databaseSettings.ReviewCollectionName);
            _mapper = mapper;
            _openAIToxicityService = openAIToxicityService;
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).SortByDescending(x => x.CreatedDate).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<GetByIdReviewDto> GetReviewByIdAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var review = _mapper.Map<Review>(createReviewDto);
            review.CreatedDate = DateTime.Now;

            bool isToxic = await _openAIToxicityService.IsTextToxicAsync(review.Comment);

            review.IsToxic = isToxic;
            review.IsApproved = !isToxic;

            await _reviewCollection.InsertOneAsync(review);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var existingReview = await _reviewCollection.Find(x => x.Id == updateReviewDto.Id).FirstOrDefaultAsync();

            if (existingReview != null)
            {
                existingReview.IsApproved = updateReviewDto.IsApproved;
                await _reviewCollection.ReplaceOneAsync(x => x.Id == updateReviewDto.Id, existingReview);
            }
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<List<ResultReviewByTourIdDto>> GetReviewsByTourIdAsync(string tourId)
        {
            var values = await _reviewCollection.Find(x => x.TourId == tourId && x.IsApproved).ToListAsync();
            return _mapper.Map<List<ResultReviewByTourIdDto>>(values);
        }
    }
}