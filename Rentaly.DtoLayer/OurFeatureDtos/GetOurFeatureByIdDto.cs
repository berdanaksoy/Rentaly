namespace Rentaly.DtoLayer.OurFeatureDtos
{
    public class GetOurFeatureByIdDto
    {
        public int OurFeatureId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string IconClass { get; set; } = null!;
    }
}
