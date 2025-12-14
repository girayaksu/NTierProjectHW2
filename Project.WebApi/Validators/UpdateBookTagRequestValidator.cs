using FluentValidation;
using Project.WebApi.Models.RequestModels.BookTags;

namespace Project.WebApi.Validators
{
    public class UpdateBookTagRequestValidator : AbstractValidator<UpdateBookTagRequestModel>
    {
        public UpdateBookTagRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.TagId).GreaterThan(0);
        }
    }
}





