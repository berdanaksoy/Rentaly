using Rentaly.DtoLayer.AboutDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface IAboutService
    {
        Task<ResultAboutDto?> TGetAsync();
        Task TUpdateAsync(UpdateAboutDto dto);
    }
}