using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AntivirusApp.Models;

namespace AntivirusApp.Services;

public class ThreatDetectionService
{
    private readonly List<ThreatSignature> _threatSignatures;

    public ThreatDetectionService()
    {
        _threatSignatures = LoadThreatSignatures();
    }

    public async Task<Threat?> ScanFileAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return null;

            var fileInfo = new FileInfo(filePath);
            
            // Dosya boyutu kontrolü
            if (fileInfo.Length == 0)
                return null;

            // Dosya içeriğini oku
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            
            // İmza tabanlı tespit
            var threat = CheckSignatures(fileBytes, filePath);
            if (threat != null)
                return threat;

            // Şüpheli davranış tespiti
            threat = CheckSuspiciousBehavior(fileBytes, filePath);
            if (threat != null)
                return threat;

            return null;
        }
        catch (Exception)
        {
            // Dosya okuma hatası - güvenli tarafta kal
            return null;
        }
    }

    private Threat? CheckSignatures(byte[] fileBytes, string filePath)
    {
        foreach (var signature in _threatSignatures)
        {
            if (ContainsSignature(fileBytes, signature.Pattern))
            {
                return new Threat
                {
                    FilePath = filePath,
                    ThreatName = signature.ThreatName,
                    Status = "İmza Eşleşmesi"
                };
            }
        }
        return null;
    }

    private Threat? CheckSuspiciousBehavior(byte[] fileBytes, string filePath)
    {
        // Şüpheli byte pattern'leri
        var suspiciousPatterns = new[]
        {
            new { Pattern = new byte[] { 0x4D, 0x5A }, Name = "PE Executable" }, // MZ header
            new { Pattern = Encoding.ASCII.GetBytes("eval("), Name = "Şüpheli Script" },
            new { Pattern = Encoding.ASCII.GetBytes("exec("), Name = "Şüpheli Komut" },
            new { Pattern = Encoding.ASCII.GetBytes("powershell"), Name = "PowerShell Script" },
        };

        foreach (var pattern in suspiciousPatterns)
        {
            if (ContainsSignature(fileBytes, pattern.Pattern))
            {
                // PE dosyaları normal olabilir, sadece uyarı ver
                if (pattern.Name == "PE Executable")
                    continue;

                return new Threat
                {
                    FilePath = filePath,
                    ThreatName = $"Şüpheli: {pattern.Name}",
                    Status = "Davranış Analizi"
                };
            }
        }

        return null;
    }

    private bool ContainsSignature(byte[] data, byte[] pattern)
    {
        if (pattern.Length > data.Length)
            return false;

        for (int i = 0; i <= data.Length - pattern.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < pattern.Length; j++)
            {
                if (data[i + j] != pattern[j])
                {
                    match = false;
                    break;
                }
            }
            if (match)
                return true;
        }
        return false;
    }

    private List<ThreatSignature> LoadThreatSignatures()
    {
        // Virüs simülatörü imzası - Bu imzayı tespit edip temizleyeceğiz
        return new List<ThreatSignature>
        {
            new ThreatSignature
            {
                ThreatName = "Edu.VirusSimulator (Eğitim Amaçlı)",
                Pattern = Encoding.UTF8.GetBytes("EDU_VIRUS_SIMULATOR_SIGNATURE_2024")
            },
            new ThreatSignature
            {
                ThreatName = "Edu.VirusSimulator (HTML Comment)",
                Pattern = Encoding.UTF8.GetBytes("<!-- EDU_VIRUS_SIMULATOR_SIGNATURE_2024 -->")
            },
            // Gerçek kullanımda bu imzalar veritabanından yüklenir
        };
    }
}

public class ThreatSignature
{
    public string ThreatName { get; set; } = string.Empty;
    public byte[] Pattern { get; set; } = Array.Empty<byte>();
}

