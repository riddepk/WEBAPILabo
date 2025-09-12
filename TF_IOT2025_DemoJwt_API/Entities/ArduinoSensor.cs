namespace TF_IOT2025_DemoJwt_API.Entities
{
    public class ArduinoSensor
    {
        public int Id { get; set; }
        public string? DefinitionOfEvent { get; set; } = null;
        public Double? DigitalValue { get; set; } = 0;
        public Boolean AnanlogicValue { get; set; } = false;
        public DateTime? LastUpdated { get; set; } = null!;
        public string? Category { get; set; }

        public House HouseOwner { get; set; }

    }
}
