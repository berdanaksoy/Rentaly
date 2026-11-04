using AutoMapper;
using FluentValidation;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DataAccessLayer.Abstract;
using Rentaly.DataAccessLayer.UnitOfWorkDesignPattern;
using Rentaly.DtoLayer.ProcessDtos;
using Rentaly.EntityLayer.Entities;

namespace Rentaly.BusinessLayer.Concrete
{
    public class ProcessManager : BaseManager, IProcessService
    {
        private readonly IProcessDal _processDal;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateProcessDto> _createValidator;
        private readonly IValidator<UpdateProcessDto> _updateValidator;
        public ProcessManager(IProcessDal processDal, IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateProcessDto> createValidator, IValidator<UpdateProcessDto> updateValidator) : base(unitOfWork)
        {
            _processDal = processDal;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        public async Task TDeleteAsync(int id)
        {
            var value = await _processDal.GetByIdAsync(id);

            if (value is null)
                throw new BusinessRuleException("Silinecek işlem bulunamadı");

            await _processDal.DeleteAsync(id);
            await SaveAsync("İşlem silinemedi. Lütfen tekrar deneyin.");
        }

        public async Task<GetProcessByIdDto?> TGetByIdAsync(int id)
        {
            var value = await _processDal.GetByIdAsync(id);

            if (value is null)
                return null;

            return _mapper.Map<GetProcessByIdDto>(value);
        }

        public async Task<List<ResultProcessDto>> TGetListAsync()
        {
            var values = await _processDal.GetListAsync();
            var dtos = _mapper.Map<List<ResultProcessDto>>(values);
            return dtos.OrderBy(x => x.DisplayOrder).ToList();
        }

        public async Task TInsertAsync(CreateProcessDto dto)
        {
            await _createValidator.ValidateOrThrowAsync(dto);
            var value = _mapper.Map<Process>(dto);
            await _processDal.InsertAsync(value);
            await SaveAsync();
        }

        public async Task TUpdateAsync(UpdateProcessDto dto)
        {
            await _updateValidator.ValidateOrThrowAsync(dto);
            var value = await _processDal.GetByIdAsync(dto.ProcessId);
            if (value is null)
                throw new BusinessRuleException("Güncellenecek işlem bulunamadı");
            _mapper.Map(dto, value);
            await SaveAsync();
        }
    }
}
