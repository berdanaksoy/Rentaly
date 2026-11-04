using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.ProcessDtos;

namespace Rentaly.BusinessLayer.ValidationRules.ProcessValidations
{
    public class UpdateProcessValidator : AbstractValidator<UpdateProcessDto>
    {
        public UpdateProcessValidator()
        {
            RuleFor(x => x.ProcessId)
                .GreaterThan(0).WithMessage(ErrorMessages.ProcessIdRequired);
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(ErrorMessages.ProcessTitleRequired)
                .MinimumLength(3).WithMessage(ErrorMessages.ProcessTitleLength)
                .MaximumLength(100).WithMessage(ErrorMessages.ProcessTitleLength);
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage(ErrorMessages.ProcessDescriptionRequired)
                .MinimumLength(10).WithMessage(ErrorMessages.ProcessDescriptionLength)
                .MaximumLength(500).WithMessage(ErrorMessages.ProcessDescriptionLength);
            RuleFor(x => x.DisplayOrder)
                .GreaterThan(0).WithMessage(ErrorMessages.ProcessDisplayOrderInvalid);
        }
    }
}
