namespace Rentaly.DtoLayer.FaqDtos
{
    public class UpdateFaqDto
    {
        public int FaqId { get; set; }
        public string Question { get; set; } = null!;
        public string Answer { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
