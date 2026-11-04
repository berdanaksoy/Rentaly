namespace Rentaly.DtoLayer.ProcessDtos
{
    public class GetProcessByIdDto
    {
        public int ProcessId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
}
