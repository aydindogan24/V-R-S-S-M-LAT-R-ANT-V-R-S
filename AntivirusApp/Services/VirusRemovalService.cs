using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AntivirusApp.Models;
using Microsoft.Win32;

namespace AntivirusApp.Services;

public class VirusRemovalService
{
    private const string VIRUS_SIGNATURE = "EDU_VIRUS_SIMULATOR_SIGNATURE_2024";

    public bool RemoveVirusSignature(string filePath, Threat threat)
    {
        try
        {
            if (!File.Exists(filePath))
                return false;

            var content = File.ReadAllText(filePath);
            
            // Virüs imzasını temizle
            if (content.Contains(VIRUS_SIGNATURE))
            {
                // İmzayı kaldır
                content = content.Replace($"<!-- {VIRUS_SIGNATURE} -->", "");
                content = content.Replace(VIRUS_SIGNATURE, "");
                
                // Dosyayı temizlenmiş haliyle kaydet
                File.WriteAllText(filePath, content.Trim());
                return true;
            }

            // Binary dosyalarda imza arama
            var bytes = File.ReadAllBytes(filePath);
            var signatureBytes = Encoding.UTF8.GetBytes(VIRUS_SIGNATURE);
            
            if (ContainsSignature(bytes, signatureBytes))
            {
                // İmzayı kaldır
                var cleanedBytes = RemoveSignature(bytes, signatureBytes);
                File.WriteAllBytes(filePath, cleanedBytes);
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public bool CleanRegistryTraces()
    {
        try
        {
            // Kayıt defterindeki virüs izlerini temizle
            var keyPath = @"Software\VirusSimulator";
            var key = Registry.CurrentUser.OpenSubKey(keyPath, true);
            
            if (key != null)
            {
                // İmza kontrolü
                var signature = key.GetValue("Signature")?.ToString();
                if (signature == VIRUS_SIGNATURE)
                {
                    // Tüm değerleri sil
                    foreach (var valueName in key.GetValueNames())
                    {
                        key.DeleteValue(valueName);
                    }
                    key.Close();
                    
                    // Anahtarı sil
                    Registry.CurrentUser.DeleteSubKey(keyPath);
                    return true;
                }
                key.Close();
            }
            
            return false;
        }
        catch
        {
            return false;
        }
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

    private byte[] RemoveSignature(byte[] data, byte[] signature)
    {
        var result = new List<byte>();
        int i = 0;

        while (i < data.Length)
        {
            bool isSignature = true;
            if (i <= data.Length - signature.Length)
            {
                for (int j = 0; j < signature.Length; j++)
                {
                    if (data[i + j] != signature[j])
                    {
                        isSignature = false;
                        break;
                    }
                }
            }
            else
            {
                isSignature = false;
            }

            if (isSignature)
            {
                // İmzayı atla
                i += signature.Length;
            }
            else
            {
                result.Add(data[i]);
                i++;
            }
        }

        return result.ToArray();
    }
}

