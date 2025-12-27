namespace AntivirusApp.Models;

public class QuarantineItem
{
    public bool IsSelected { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ThreatName { get; set; } = string.Empty;
    public DateTime QuarantineDate { get; set; } = DateTime.Now;
    public string OriginalPath { get; set; } = string.Empty;
    public string QuarantinePath { get; set; } = string.Empty;
}

