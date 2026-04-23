using Microsoft.AspNetCore.Mvc;
using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Services.DestinationServices;
using System.Threading.Tasks;

namespace P3ViTourr.Controllers
{
    public class AdminDestinationController : Controller
    {
        private readonly IDestinationService _destinationService;

        public AdminDestinationController(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _destinationService.GetAllDestinationsAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateDestination()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateDestination(CreateDestinationDto createDestinationDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createDestinationDto);
            }

            await _destinationService.CreateDestinationAsync(createDestinationDto);
            return RedirectToAction("Index", "AdminDestination");
        }

        public async Task<IActionResult> DeleteDestination(string id)
        {
            await _destinationService.DeleteDestinationAsync(id);
            return RedirectToAction("Index", "AdminDestination");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDestination(string id)
        {
            var value = await _destinationService.GetByIdDestinationAsync(id);

            if (value == null)
            {
                return RedirectToAction("Index");
            }

            var updateDto = new UpdateDestinationDto
            {
                Id = value.Id,
                City = value.City,
                Country = value.Country,
                MapLocationImageUrl = value.MapLocationImageUrl
            };

            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDestination(UpdateDestinationDto updateDestinationDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateDestinationDto);
            }

            await _destinationService.UpdateDestinationAsync(updateDestinationDto);
            return RedirectToAction("Index", "AdminDestination");
        }
    }
}