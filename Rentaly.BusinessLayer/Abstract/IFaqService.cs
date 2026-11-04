using Rentaly.DtoLayer.FaqDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface IFaqService
    {
        Task<List<ResultFaqDto>> TGetListAsync();
        Task<GetFaqByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateFaqDto dto);
        Task TUpdateAsync(UpdateFaqDto dto);
        Task TDeleteAsync(int id);
    }
}
