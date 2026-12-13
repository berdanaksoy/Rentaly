namespace Rentaly.DtoLayer.CarModelDtos
{
    public class GetCarModelByIdDto
    {
        public int CarModelId { get; set; }
        public string ModelName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int MinimumLicenseYears { get; set; }
    }
}