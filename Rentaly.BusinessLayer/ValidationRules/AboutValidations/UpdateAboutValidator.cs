using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.AboutDtos;

namespace Rentaly.BusinessLayer.ValidationRules.AboutValidations
{
    public class UpdateAboutValidator : AbstractValidator<UpdateAboutDto>
    {
        public UpdateAboutValidator()
        {
            RuleFor(x => x.AboutId)
                .GreaterThan(0).WithMessage(ErrorMessages.AboutIdRequired);

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(ErrorMessages.AboutTitleRequired)
                .MinimumLength(10).WithMessage(ErrorMessages.AboutTitleLength)
                .MaximumLength(200).WithMessage(ErrorMessages.AboutTitleLength);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage(ErrorMessages.AboutDescriptionRequired)
                .MinimumLength(50).WithMessage(ErrorMessages.AboutDescriptionLength)
                .MaximumLength(2000).WithMessage(ErrorMessages.AboutDescriptionLength);

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.AboutImageRequired)
                .MaximumLength(300).WithMessage(ErrorMessages.AboutImageLength);

            RuleFor(x => x.CompletedOrderCount)
                .GreaterThanOrEqualTo(0).WithMessage(ErrorMessages.AboutCountInvalid);

            RuleFor(x => x.HappyCustomerCount)
                .GreaterThanOrEqualTo(0).WithMessage(ErrorMessages.AboutCountInvalid);

            RuleFor(x => x.CarCount)
                .GreaterThanOrEqualTo(0).WithMessage(ErrorMessages.AboutCountInvalid);

            RuleFor(x => x.YearsOfExperience)
                .InclusiveBetween(0, 100).WithMessage(ErrorMessages.AboutYearsInvalid);
        }
    }
}