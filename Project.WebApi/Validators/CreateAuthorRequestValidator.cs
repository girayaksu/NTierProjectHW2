using FluentValidation;
using Project.WebApi.Models.RequestModels.Authors;

namespace Project.WebApi.Validators
{
    public class CreateAuthorRequestValidator : AbstractValidator<CreateAuthorRequestModel>
    {
        public CreateAuthorRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Bio).MaximumLength(1000);
        }
    }
}





