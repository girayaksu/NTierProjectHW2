using FluentValidation;
using Project.WebApi.Models.RequestModels.Authors;

namespace Project.WebApi.Validators
{
    public class UpdateAuthorRequestValidator : AbstractValidator<UpdateAuthorRequestModel>
    {
        public UpdateAuthorRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Bio).MaximumLength(1000);
        }
    }
}





