using Rentaly.DtoLayer.OurFeatureDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface IOurFeatureService
    {
        Task<List<ResultOurFeatureDto>> TGetListAsync();
        Task<GetOurFeatureByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateOurFeatureDto dto);
        Task TUpdateAsync(UpdateOurFeatureDto dto);
        Task TDeleteAsync(int id);
    }
}
