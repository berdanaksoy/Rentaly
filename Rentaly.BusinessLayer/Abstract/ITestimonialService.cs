using Rentaly.DtoLayer.TestimonialDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface ITestimonialService
    {
        Task<List<ResultTestimonialDto>> TGetListAsync();
        Task<GetTestimonialByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateTestimonialDto dto);
        Task TUpdateAsync(UpdateTestimonialDto dto);
        Task TDeleteAsync(int id);
    }
}
