using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.TestimonialDtos;

namespace Rentaly.BusinessLayer.ValidationRules.TestimonialValidations
{
    public class CreateTestimonialValidator : AbstractValidator<CreateTestimonialDto>
    {
        public CreateTestimonialValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(ErrorMessages.TestimonialNameRequired)
                .MinimumLength(2).WithMessage(ErrorMessages.TestimonialNameLength)
                .MaximumLength(100).WithMessage(ErrorMessages.TestimonialNameLength);
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(ErrorMessages.TestimonialTitleRequired)
                .MinimumLength(2).WithMessage(ErrorMessages.TestimonialTitleLength)
                .MaximumLength(100).WithMessage(ErrorMessages.TestimonialTitleLength);
            RuleFor(x => x.Comment)
                .NotEmpty().WithMessage(ErrorMessages.TestimonialCommentRequired)
                .MinimumLength(20).WithMessage(ErrorMessages.TestimonialCommentLength)
                .MaximumLength(1000).WithMessage(ErrorMessages.TestimonialCommentLength);
            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.TestimonialImageRequired)
                .MaximumLength(300).WithMessage(ErrorMessages.TestimonialImageLength);
        }
    }
}
