using AutoMapper;
using MongoDB.Driver;
using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Entities;
using P3ViTourr.Settings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace P3ViTourr.Services.DestinationServices
{
    public class DestinationService : IDestinationService
    {
        private readonly IMongoCollection<Destination> _destinationCollection;
        private readonly IMapper _mapper;

        public DestinationService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);

            _destinationCollection = database.GetCollection<Destination>(databaseSettings.DestinationCollectionName);

            _mapper = mapper;
        }

        public async Task<List<ResultDestinationDto>> GetAllDestinationsAsync()
        {
            var values = await _destinationCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDestinationDto>>(values);
        }

        public async Task<UpdateDestinationDto> GetByIdDestinationAsync(string id)
        {
            var value = await _destinationCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<UpdateDestinationDto>(value);
        }

        public async Task CreateDestinationAsync(CreateDestinationDto createDestinationDto)
        {
            var value = _mapper.Map<Destination>(createDestinationDto);
            await _destinationCollection.InsertOneAsync(value);
        }

        public async Task UpdateDestinationAsync(UpdateDestinationDto updateDestinationDto)
        {
            var value = _mapper.Map<Destination>(updateDestinationDto);
            await _destinationCollection.ReplaceOneAsync(x => x.Id == updateDestinationDto.Id, value);
        }

        public async Task DeleteDestinationAsync(string id)
        {
            await _destinationCollection.DeleteOneAsync(x => x.Id == id);
        }
    }
}