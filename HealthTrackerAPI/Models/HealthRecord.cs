public class HealthRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public DateTime Date { get; set; }

    public string BloodPressure { get; set; }
    public string Weight { get; set; }
    public string HeartRate { get; set; }
    public string SugarLevel { get; set; }
}