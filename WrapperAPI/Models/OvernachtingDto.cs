namespace WrapperAPI.Models
{
    public class OvernachtingDto
    {
        public string? Naam { get; set; }       // ? maakt het nullable
        public string? Email { get; set; }      // ? maakt het nullable
        public DateTime StartDatum { get; set; }
        public DateTime EindDatum { get; set; }
        public string? Type { get; set; }       // ? maakt het nullable
    }
}