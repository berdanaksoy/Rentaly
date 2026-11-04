using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DtoLayer.TestimonialDtos;

namespace Rentaly.BusinessLayer.ValidationRules.TestimonialValidations
{
    public class UpdateTestimonialValidator : AbstractValidator<UpdateTestimonialDto>
    {
        public UpdateTestimonialValidator()
        {
            RuleFor(x => x.TestimonialId)
                .GreaterThan(0).WithMessage("Geçerli bir yorum seçilmelidir.");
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
