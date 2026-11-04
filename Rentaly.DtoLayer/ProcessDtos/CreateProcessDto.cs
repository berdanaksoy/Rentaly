namespace Rentaly.DtoLayer.ProcessDtos
{
    public class CreateProcessDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
