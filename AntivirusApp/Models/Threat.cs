namespace AntivirusApp.Models;

public class Threat
{
    public string FilePath { get; set; } = string.Empty;
    public string ThreatName { get; set; } = string.Empty;
    public string Status { get; set; } = "Tespit Edildi";
    public DateTime DetectedDate { get; set; } = DateTime.Now;
}

