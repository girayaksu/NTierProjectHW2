using Project.Entities.Enums;

namespace Project.WebApi.Models.ResponseModels.Authors
{
    public class AuthorResponseModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Bio { get; set; }
        public DataStatus Status { get; set; }
    }
}





