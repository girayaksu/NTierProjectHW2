using FluentValidation;
using Project.WebApi.Models.RequestModels.Categories;

namespace Project.WebApi.Validators
{
    public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequestModel>
    {
        public UpdateCategoryRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}





