namespace Rentaly.DtoLayer.ProcessDtos
{
    public class ResultProcessDto
    {
        public int ProcessId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
