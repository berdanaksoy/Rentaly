using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.AboutDtos;

namespace Rentaly.BusinessLayer.Concrete
{
    public class AboutManager : BaseManager, IAboutService
    {
        private readonly IAboutDal _aboutDal;
        private readonly IMapper _mapper;
        private readonly IValidator<UpdateAboutDto> _updateValidator;

        public AboutManager(
            IAboutDal aboutDal,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<UpdateAboutDto> updateValidator) : base(unitOfWork)
        {
            _aboutDal = aboutDal;
            _mapper = mapper;
            _updateValidator = updateValidator;
        }

        public async Task<ResultAboutDto?> TGetAsync()
        {
            var values = await _aboutDal.GetListAsync();
            var value = values.FirstOrDefault();

            if (value is null)
                return null;

            return _mapper.Map<ResultAboutDto>(value);
        }

        public async Task TUpdateAsync(UpdateAboutDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);

            var value = await _aboutDal.GetByIdAsync(dto.AboutId);

            if (value is null)
                throw new BusinessRuleException("Güncellenecek kayıt bulunamadı.");

            _mapper.Map(dto, value);
            await SaveAsync();
        }
    }
}