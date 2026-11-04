namespace Rentaly.DtoLayer.AwardDtos
{
    public class GetAwardByIdDto
    {
        public int AwardId { get; set; }
        public string Title { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int Year { get; set; }
    }
}
