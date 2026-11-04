using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.TestimonialDtos;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.BusinessLayer.Concrete
{
    public class TestimonialManager : BaseManager, ITestimonialService
    {
        private readonly ITestimonialDal _testimonialDal;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateTestimonialDto> _createValidator;
        private readonly IValidator<UpdateTestimonialDto> _updateValidator;

        public TestimonialManager(IUnitOfWork unitOfWork, ITestimonialDal testimonialDal, IMapper mapper, IValidator<CreateTestimonialDto> createValidator, IValidator<UpdateTestimonialDto> updateValidator) : base(unitOfWork)
        {
            _testimonialDal = testimonialDal;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task TDeleteAsync(int id)
        {
            var value = await _testimonialDal.GetByIdAsync(id);
            if (value is null)
                throw new BusinessRuleException("Yorum bulunamadı.");
            await _testimonialDal.DeleteAsync(id);
            await SaveAsync("Yorum silinemedi. Lütfen tekrar deneyin.");
        }

        public async Task<GetTestimonialByIdDto?> TGetByIdAsync(int id)
        {
            var value = await _testimonialDal.GetByIdAsync(id);
            if (value is null)
                return null;
            return _mapper.Map<GetTestimonialByIdDto>(value);
        }

        public async Task<List<ResultTestimonialDto>> TGetListAsync()
        {
            var values = await _testimonialDal.GetListAsync();
            var dtos = _mapper.Map<List<ResultTestimonialDto>>(values);
            return dtos;
        }

        public async Task TInsertAsync(CreateTestimonialDto dto)
        {
            await _createValidator.ValidateOrThrowAsync(dto);
            var value = _mapper.Map<Testimonial>(dto);
            await _testimonialDal.InsertAsync(value);
            await SaveAsync();
        }

        public async Task TUpdateAsync(UpdateTestimonialDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);
            var value = await _testimonialDal.GetByIdAsync(dto.TestimonialId);
            if (value is null)
                throw new BusinessRuleException("Güncellenecek yorum bulunamadı.");
            _mapper.Map(dto, value);
            await SaveAsync("Yorum güncellenemedi. Lütfen tekrar deneyin.");
        }
    }
}
