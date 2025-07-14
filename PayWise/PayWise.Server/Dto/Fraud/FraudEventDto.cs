
namespace PayWise.Server.Dtos.FraudEvent
{
    public class FraudEventDto
    {
        public int UserId { get; set; }
        public string Action { get; set; } = "";
        public string Location { get; set; } = "";
        public List<string> KnownLocations { get; set; } = new();
        public double Amount { get; set; } = 0;
    }
}