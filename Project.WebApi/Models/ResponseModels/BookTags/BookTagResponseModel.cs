using Project.Entities.Enums;

namespace Project.WebApi.Models.ResponseModels.BookTags
{
    public class BookTagResponseModel
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int TagId { get; set; }
        public DataStatus Status { get; set; }
    }
}





