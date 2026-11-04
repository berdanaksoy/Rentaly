using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.FaqDtos;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.BusinessLayer.Concrete
{
    public class FaqManager : BaseManager, IFaqService
    {
        private readonly IFaqDal _faqDal;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateFaqDto> _createValidator;
        private readonly IValidator<UpdateFaqDto> _updateValidator;

        public FaqManager(IFaqDal faqDal, IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateFaqDto> createValidator, IValidator<UpdateFaqDto> updateValidator) : base(unitOfWork)
        {
            _faqDal = faqDal;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task<List<ResultFaqDto>> TGetListAsync()
        {
            var values = await _faqDal.GetListAsync();
            var dtos = _mapper.Map<List<ResultFaqDto>>(values);
            return dtos.OrderBy(x => x.DisplayOrder).ToList();
        }

        public async Task<GetFaqByIdDto?> TGetByIdAsync(int id)
        {
            var value = await _faqDal.GetByIdAsync(id);

            if (value is null)
                return null;

            return _mapper.Map<GetFaqByIdDto>(value);
        }

        public async Task TInsertAsync(CreateFaqDto dto)
        {
            await _createValidator.ValidateOrThrowAsync(dto);

            var value = _mapper.Map<Faq>(dto);

            await _faqDal.InsertAsync(value);
            await SaveAsync();
        }

        public async Task TUpdateAsync(UpdateFaqDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);

            var value = await _faqDal.GetByIdAsync(dto.FaqId);

            if (value is null)
                throw new BusinessRuleException("Güncellenecek FAQ bulunamadı.");

            _mapper.Map(dto, value);
            await SaveAsync();
        }

        public async Task TDeleteAsync(int id)
        {
            var value = await _faqDal.GetByIdAsync(id);

            if (value is null)
                throw new BusinessRuleException("Silinecek soru bulunamadı.");

            await _faqDal.DeleteAsync(id);
            await SaveAsync("Soru silinemedi. Lütfen tekrar deneyin.");
        }
    }
}