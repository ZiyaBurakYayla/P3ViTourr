using AutoMapper;
using MongoDB.Driver;
using P3ViTourr.Dtos.TourDtos;
using P3ViTourr.Entities;
using P3ViTourr.Settings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.TourServices
{
    public class TourService : ITourService
    {
        private readonly IMongoCollection<Tour> _tourCollection;
        private readonly IMapper _mapper;

        public TourService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            _mapper = mapper;
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _tourCollection = database.GetCollection<Tour>(databaseSettings.TourCollectionName);
        }

        public async Task<List<ResultTourDto>> GetAllToursAsync()
        {
            var values = await _tourCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public async Task<GetByIdTourDto> GetByIdTourAsync(string id)
        {
            var value = await _tourCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdTourDto>(value);
        }

        public async Task CreateTourAsync(CreateTourDto createTourDto)
        {
            var value = _mapper.Map<Tour>(createTourDto);
            await _tourCollection.InsertOneAsync(value);
        }

        public async Task UpdateTourAsync(UpdateTourDto updateTourDto)
        {
            var value = _mapper.Map<Tour>(updateTourDto);
            await _tourCollection.ReplaceOneAsync(x => x.Id == updateTourDto.Id, value);
        }

        public async Task DeleteTourAsync(string id) =>
            await _tourCollection.DeleteOneAsync(x => x.Id == id);
    }
}