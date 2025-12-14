using AutoMapper;
using Project.Bll.Dtos;
using Project.WebApi.Models.RequestModels.Authors;
using Project.WebApi.Models.ResponseModels.Authors;
using Project.WebApi.Models.RequestModels.Books;
using Project.WebApi.Models.ResponseModels.Books;
using Project.WebApi.Models.RequestModels.Categories;
using Project.WebApi.Models.ResponseModels.Categories;
using Project.WebApi.Models.RequestModels.Tags;
using Project.WebApi.Models.ResponseModels.Tags;
using Project.WebApi.Models.RequestModels.BookTags;
using Project.WebApi.Models.ResponseModels.BookTags;

namespace Project.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateAuthorRequestModel, AuthorDto>();
            CreateMap<UpdateAuthorRequestModel, AuthorDto>();
            CreateMap<AuthorDto, AuthorResponseModel>();

            CreateMap<CreateBookRequestModel, BookDto>();
            CreateMap<UpdateBookRequestModel, BookDto>();
            CreateMap<BookDto, BookResponseModel>();

            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel, CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();

            CreateMap<CreateTagRequestModel, TagDto>();
            CreateMap<UpdateTagRequestModel, TagDto>();
            CreateMap<TagDto, TagResponseModel>();

            CreateMap<CreateBookTagRequestModel, BookTagDto>();
            CreateMap<UpdateBookTagRequestModel, BookTagDto>();
            CreateMap<BookTagDto, BookTagResponseModel>();
        }
    }
}





