using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.FaqDtos;

namespace Rentaly.BusinessLayer.ValidationRules.FaqValidations
{
    public class UpdateFaqValidator : AbstractValidator<UpdateFaqDto>
    {
        public UpdateFaqValidator()
        {
            RuleFor(x => x.FaqId)
                .GreaterThan(0).WithMessage(ErrorMessages.FaqIdRequired);

            RuleFor(x => x.Question)
                .NotEmpty().WithMessage(ErrorMessages.FaqQuestionRequired)
                .MinimumLength(10).WithMessage(ErrorMessages.FaqQuestionLength)
                .MaximumLength(200).WithMessage(ErrorMessages.FaqQuestionLength);

            RuleFor(x => x.Answer)
                .NotEmpty().WithMessage(ErrorMessages.FaqAnswerRequired)
                .MinimumLength(10).WithMessage(ErrorMessages.FaqAnswerLength)
                .MaximumLength(1000).WithMessage(ErrorMessages.FaqAnswerLength);

            RuleFor(x => x.DisplayOrder)
                .GreaterThan(0).WithMessage(ErrorMessages.DisplayOrderInvalid);
        }
    }
}