using Project.Entities.Enums;

namespace Project.WebApi.Models.ResponseModels.Categories
{
    public class CategoryResponseModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DataStatus Status { get; set; }
    }
}





