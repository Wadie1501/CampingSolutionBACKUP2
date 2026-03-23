namespace WrapperAPI.Models
{
    public class CampingReserveringDto
    {
        public int Id { get; set; }
        public int CampingPlaatsId { get; set; }
        public string Naam { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime AankomstDatum { get; set; }
        public DateTime VertrekDatum { get; set; }
    }
}
