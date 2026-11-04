namespace Rentaly.DtoLayer.AwardDtos
{
    public class CreateAwardDto
    {
        public string Title { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int Year { get; set; }
    }
}
