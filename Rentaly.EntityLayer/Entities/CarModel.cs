namespace Rentaly.EntityLayer.Entities
{
    public class CarModel
    {
        public int CarModelId { get; set; }
        public string ModelName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        public ICollection<Car> Cars { get; set; } = new List<Car>();
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int MinimumLicenseYears { get; set; }
    }
}