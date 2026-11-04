namespace Rentaly.DtoLayer.AboutDtos
{
    public class UpdateAboutDto
    {
        public int AboutId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int CompletedOrderCount { get; set; }
        public int HappyCustomerCount { get; set; }
        public int CarCount { get; set; }
        public int YearsOfExperience { get; set; }
    }
}