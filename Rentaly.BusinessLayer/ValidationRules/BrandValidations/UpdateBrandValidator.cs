using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.BrandDtos;

namespace Rentaly.BusinessLayer.ValidationRules.BrandValidations
{
    public class UpdateBrandValidator : AbstractValidator<UpdateBrandDto>
    {
        public UpdateBrandValidator()
        {
            RuleFor(x => x.BrandId)
                .GreaterThan(0).WithMessage("Geçerli bir marka seçilmelidir");

            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage(ErrorMessages.BrandNameRequired)
                .MinimumLength(2).WithMessage(ErrorMessages.BrandNameLength)
                .MaximumLength(50).WithMessage(ErrorMessages.BrandNameLength);

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.BrandImageUrlRequired);
        }
    }
}