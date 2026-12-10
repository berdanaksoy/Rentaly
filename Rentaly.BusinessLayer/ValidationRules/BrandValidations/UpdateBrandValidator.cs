using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DtoLayer.BrandDtos;

namespace Rentaly.BusinessLayer.ValidationRules.BrandValidations
{
    public class UpdateBrandValidator : AbstractValidator<UpdateBrandDto>
    {
        private readonly IBrandDal _brandDal;
        public UpdateBrandValidator(IBrandDal brandDal)
        {
            _brandDal = brandDal;

            RuleFor(x => x.BrandId)
                .GreaterThan(0).WithMessage("Geçerli bir marka seçilmelidir.");

            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage(ErrorMessages.BrandNameRequired)
                .MinimumLength(2).WithMessage(ErrorMessages.BrandNameLength)
                .MaximumLength(50).WithMessage(ErrorMessages.BrandNameLength)
                .MustAsync(BeUniqueBrandNameAsync).WithMessage(ErrorMessages.BrandNameAlreadyExists);

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.BrandImageUrlRequired)
                .MaximumLength(300).WithMessage(ErrorMessages.BrandImageUrlLength);
        }

        private async Task<bool> BeUniqueBrandNameAsync(UpdateBrandDto brandDto, string brandName, CancellationToken cancellationToken)
        {
            return !await _brandDal.AnyAsync(b => b.BrandName == brandName && b.BrandId != brandDto.BrandId);
        }
    }
}