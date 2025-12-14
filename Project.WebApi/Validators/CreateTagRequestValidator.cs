using FluentValidation;
using Project.WebApi.Models.RequestModels.Tags;

namespace Project.WebApi.Validators
{
    public class CreateTagRequestValidator : AbstractValidator<CreateTagRequestModel>
    {
        public CreateTagRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        }
    }
}





