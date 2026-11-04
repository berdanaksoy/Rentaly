using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.AwardDtos;

namespace Rentaly.BusinessLayer.ValidationRules.AwardValidations
{
    public class UpdateAwardValidator : AbstractValidator<UpdateAwardDto>
    {
        public UpdateAwardValidator()
        {
            RuleFor(x => x.AwardId)
                .GreaterThan(0).WithMessage("Geçerli bir ödül seçilmelidir.");
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(ErrorMessages.AwardTitleRequired)
                .MinimumLength(3).WithMessage(ErrorMessages.AwardTitleLength)
                .MaximumLength(150).WithMessage(ErrorMessages.AwardTitleLength);
            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.AwardImageRequired)
                .MaximumLength(300).WithMessage(ErrorMessages.AwardImageLength);
            RuleFor(x => x.Year)
                .InclusiveBetween(1900, DateTime.Now.Year).WithMessage(ErrorMessages.AwardYearInvalid);
        }
    }
}
