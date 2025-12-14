using FluentValidation;
using Project.WebApi.Models.RequestModels.Tags;

namespace Project.WebApi.Validators
{
    public class UpdateTagRequestValidator : AbstractValidator<UpdateTagRequestModel>
    {
        public UpdateTagRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        }
    }
}





