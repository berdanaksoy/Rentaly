using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.OurFeatureDtos;

namespace Rentaly.BusinessLayer.ValidationRules.OurFeatureValidations
{
    public class UpdateOurFeatureValidator : AbstractValidator<UpdateOurFeatureDto>
    {
        public UpdateOurFeatureValidator()
        {
            RuleFor(x => x.OurFeatureId).GreaterThan(0).WithMessage("Id 0'dan büyük olmalıdır.");
            RuleFor(x => x.Title).NotEmpty().WithMessage(ErrorMessages.OurFeatureTitleRequired)
                .MinimumLength(3).WithMessage(ErrorMessages.OurFeatureTitleLength)
                .MaximumLength(100).WithMessage(ErrorMessages.OurFeatureTitleLength);
            RuleFor(x => x.Description).NotEmpty().WithMessage(ErrorMessages.OurFeatureDescriptionRequired)
                .MinimumLength(10).WithMessage(ErrorMessages.OurFeatureDescriptionLength)
                .MaximumLength(500).WithMessage(ErrorMessages.OurFeatureDescriptionLength);
            RuleFor(x => x.IconClass).NotEmpty().WithMessage(ErrorMessages.OurFeatureIconClassRequired)
                .MaximumLength(50).WithMessage(ErrorMessages.OurFeatureIconClassMaxLength);
        }
    }
}
