namespace Rentaly.DtoLayer.FaqDtos
{
    public class GetFaqByIdDto
    {
        public int FaqId { get; set; }
        public string Question { get; set; } = null!;
        public string Answer { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
