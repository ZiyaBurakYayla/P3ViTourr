using AutoMapper;
using P3ViTourr.Dtos.BookingDtos;
using P3ViTourr.Dtos.CategoryDto;
using P3ViTourr.Dtos.DestinationDto;
using P3ViTourr.Dtos.ReviewDtos;
using P3ViTourr.Dtos.TourDtos;
using P3ViTourr.Entities;

namespace P3ViTourr.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Tour, ResultTourDto>().ReverseMap();
            CreateMap<Tour, GetByIdTourDto>().ReverseMap();
            CreateMap<Tour, CreateTourDto>().ReverseMap();
            CreateMap<Tour, UpdateTourDto>().ReverseMap();
            CreateMap<TourDate, CreateTourDateDto>().ReverseMap();
            CreateMap<TourDate, ResultTourDateDto>().ReverseMap();
            CreateMap<TourDate, UpdateTourDateDto>().ReverseMap();
            CreateMap<TourDate, GetByIdTourDateDto>().ReverseMap();

            CreateMap<TourPlan, TourPlanDto>().ReverseMap();

            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();

            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewByTourIdDto>().ReverseMap();

            CreateMap<Booking, ResultBookingDto>().ReverseMap();
            CreateMap<Booking, GetByIdBookingDto>().ReverseMap();
            CreateMap<Booking, CreateBookingDto>().ReverseMap();
            CreateMap<Booking, UpdateBookingDto>().ReverseMap();

            CreateMap<Destination, ResultDestinationDto>().ReverseMap();
            CreateMap<Destination, GetByIdDestinationDto>().ReverseMap();
            CreateMap<Destination, CreateDestinationDto>().ReverseMap();
            CreateMap<Destination, UpdateDestinationDto>().ReverseMap();
        }
    }
}