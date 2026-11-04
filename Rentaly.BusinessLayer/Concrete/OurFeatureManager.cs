using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.OurFeatureDtos;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.BusinessLayer.Concrete
{
    public class OurFeatureManager : BaseManager, IOurFeatureService
    {
        private readonly IOurFeatureDal _ourFeatureDal;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateOurFeatureDto> _createValidator;
        private readonly IValidator<UpdateOurFeatureDto> _updateValidator;
        public OurFeatureManager(IUnitOfWork unitOfWork, IOurFeatureDal ourFeatureDal, IMapper mapper, IValidator<CreateOurFeatureDto> createValidator, IValidator<UpdateOurFeatureDto> updateValidator) : base(unitOfWork)
        {
            _ourFeatureDal = ourFeatureDal;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task TDeleteAsync(int id)
        {
            var value = await _ourFeatureDal.GetByIdAsync(id);

            if (value is null)
                throw new BusinessRuleException("Silinecek özellik bulunamadı.");

            await _ourFeatureDal.DeleteAsync(id);
            await SaveAsync("Özellik silinemedi. Lütfen tekrar deneyin.");
        }

        public async Task<GetOurFeatureByIdDto?> TGetByIdAsync(int id)
        {
            var value = await _ourFeatureDal.GetByIdAsync(id);

            if (value is null)
                return null;

            return _mapper.Map<GetOurFeatureByIdDto>(value);
        }

        public async Task<List<ResultOurFeatureDto>> TGetListAsync()
        {
            var values = await _ourFeatureDal.GetListAsync();
            var dtos = _mapper.Map<List<ResultOurFeatureDto>>(values);
            return dtos;
        }

        public async Task TInsertAsync(CreateOurFeatureDto dto)
        {
            await _createValidator.ValidateOrThrowAsync(dto);

            var value = _mapper.Map<OurFeature>(dto);

            await _ourFeatureDal.InsertAsync(value);
            await SaveAsync();
        }

        public async Task TUpdateAsync(UpdateOurFeatureDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);
            
            var value = await _ourFeatureDal.GetByIdAsync(dto.OurFeatureId);

            if (value is null)
                throw new BusinessRuleException("Güncellenecek özellik bulunamadı.");

            _mapper.Map(dto, value);
            await SaveAsync();
        }
    }
}
