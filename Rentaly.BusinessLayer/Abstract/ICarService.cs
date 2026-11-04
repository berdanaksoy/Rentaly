using Rentaly.DtoLayer.CarDtos;

namespace Rentaly.BusinessLayer.Abstract
{
    public interface ICarService
    {
        Task<List<ResultCarDto>> TGetFilteredListAsync(CarFilterDto filterDto);
        Task<GetCarByIdDto?> TGetByIdAsync(int id);
        Task TInsertAsync(CreateCarDto dto);
        Task TUpdateAsync(UpdateCarDto dto);
        Task TDeleteAsync(int id);
    }
}
