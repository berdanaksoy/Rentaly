using Rentaly.DtoLayer.ProcessDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface IProcessService
    {
        Task<List<ResultProcessDto>> TGetListAsync();
        Task<GetProcessByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateProcessDto dto);
        Task TUpdateAsync(UpdateProcessDto dto);
        Task TDeleteAsync(int id);
    }
}
