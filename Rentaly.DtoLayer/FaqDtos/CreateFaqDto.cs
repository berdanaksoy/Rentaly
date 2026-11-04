namespace Rentaly.DtoLayer.FaqDtos
{
    public class CreateFaqDto
    {
        public string Question { get; set; } = null!;
        public string Answer { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
