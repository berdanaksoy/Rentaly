using Rentaly.DtoLayer.AwardDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface IAwardService
    {
        Task<List<ResultAwardDto>> TGetListAsync();
        Task<GetAwardByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateAwardDto dto);
        Task TUpdateAsync(UpdateAwardDto dto);
        Task TDeleteAsync(int id);
    }
}
