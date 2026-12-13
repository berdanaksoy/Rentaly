using FluentValidation;
using Rentaly.BusinessLayer.Constants;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DtoLayer.CarModelDtos;

namespace Rentaly.BusinessLayer.ValidationRules.CarModelValidations
{
    public class UpdateCarModelValidator : AbstractValidator<UpdateCarModelDto>
    {
        private readonly ICarModelDal _carModelDal;
        public UpdateCarModelValidator(ICarModelDal carModelDal)
        {
            _carModelDal = carModelDal;

            RuleFor(x => x.CarModelId)
                .GreaterThan(0).WithMessage("Geçerli bir model seçilmelidir.");

            RuleFor(x => x.ModelName)
                .NotEmpty().WithMessage(ErrorMessages.CarModelNameRequired)
                .MinimumLength(2).WithMessage(ErrorMessages.CarModelNameLength)
                .MaximumLength(60).WithMessage(ErrorMessages.CarModelNameLength);

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage(ErrorMessages.CarModelImageUrlRequired)
                .MaximumLength(300).WithMessage(ErrorMessages.CarModelImageUrlLength);

            RuleFor(x => x.IsFeatured)
                .MustAsync(BeWithinFeaturedLimitAsync)
                .WithMessage(string.Format(ErrorMessages.CarModelFeaturedLimit, BusinessLimits.CarModelMaxFeaturedCount))
                .When(x => x.IsFeatured);

            RuleFor(x => x.DisplayOrder)
                .GreaterThan(0).WithMessage(ErrorMessages.CarModelDisplayOrderRequired)
                .When(x => x.IsFeatured);

            RuleFor(x => x.BrandId)
                .GreaterThan(0).WithMessage(ErrorMessages.CarModelBrandRequired);

            RuleFor(x => x.MinimumLicenseYears)
                .InclusiveBetween(0, 10)
                .WithMessage(ErrorMessages.MinimumLicenseYearFormat);
        }

        private async Task<bool> BeWithinFeaturedLimitAsync(UpdateCarModelDto carModelDto, bool isFeatured, CancellationToken cancellationToken)
        {
            var featuredCount = await _carModelDal.CountAsync(cm => cm.IsFeatured && cm.CarModelId != carModelDto.CarModelId);
            return featuredCount < BusinessLimits.CarModelMaxFeaturedCount;
        }
    }
}