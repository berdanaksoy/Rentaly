using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.AwardDtos;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.BusinessLayer.Concrete
{
    public class AwardManager : BaseManager, IAwardService
    {
        private readonly IAwardDal _awardDal;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateAwardDto> _createValidator;
        private readonly IValidator<UpdateAwardDto> _updateValidator;

        public AwardManager(IUnitOfWork unitOfWork, IAwardDal awardDal, IMapper mapper, IValidator<CreateAwardDto> createValidator, IValidator<UpdateAwardDto> updateValidator) : base(unitOfWork)
        {
            _awardDal = awardDal;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task TDeleteAsync(int id)
        {
            var value = await _awardDal.GetByIdAsync(id);
            if (value is null)
                throw new BusinessRuleException("Ödül bulunamadı.");
            await _awardDal.DeleteAsync(id);
            await SaveAsync("Ödül silinemedi. Lütfen tekrar deneyin.");
        }

        public async Task<GetAwardByIdDto?> TGetByIdAsync(int id)
        {
            var value = await _awardDal.GetByIdAsync(id);
            if (value is null)
                return null;
            return _mapper.Map<GetAwardByIdDto>(value);
        }

        public async Task<List<ResultAwardDto>> TGetListAsync()
        {
            var values = await _awardDal.GetListAsync();
            var dtos = _mapper.Map<List<ResultAwardDto>>(values);
            return dtos.OrderByDescending(x => x.Year).ThenBy(x => x.Title).ToList();
        }

        public async Task TInsertAsync(CreateAwardDto dto)
        {
            await _createValidator.ValidateOrThrowAsync(dto);
            var value = _mapper.Map<Award>(dto);
            await _awardDal.InsertAsync(value);
            await SaveAsync();
        }

        public async Task TUpdateAsync(UpdateAwardDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);
            var value = await _awardDal.GetByIdAsync(dto.AwardId);
            if (value is null)
                throw new BusinessRuleException("Ödül bulunamadı.");
            _mapper.Map(dto, value);
            await SaveAsync();
        }
    }
}
