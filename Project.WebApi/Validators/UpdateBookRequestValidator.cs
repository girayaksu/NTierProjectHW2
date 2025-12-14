using FluentValidation;
using Project.WebApi.Models.RequestModels.Books;

namespace Project.WebApi.Validators
{
    public class UpdateBookRequestValidator : AbstractValidator<UpdateBookRequestModel>
    {
        public UpdateBookRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ISBN).NotEmpty().MaximumLength(20);
            RuleFor(x => x.PublishedYear).GreaterThan(1000).LessThanOrEqualTo(DateTime.Now.Year);
            RuleFor(x => x.AuthorId).GreaterThan(0);
            RuleFor(x => x.CategoryId).GreaterThan(0);
        }
    }
}





