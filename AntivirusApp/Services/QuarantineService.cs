using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AntivirusApp.Models;
using Newtonsoft.Json;

namespace AntivirusApp.Services;

public class QuarantineService
{
    private readonly string _quarantineDirectory;
    private readonly string _quarantineIndexFile;

    public QuarantineService()
    {
        _quarantineDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AntivirusApp",
            "Quarantine");
        
        _quarantineIndexFile = Path.Combine(_quarantineDirectory, "index.json");

        // Karantina dizinini oluştur
        if (!Directory.Exists(_quarantineDirectory))
        {
            Directory.CreateDirectory(_quarantineDirectory);
        }
    }

    public void QuarantineFile(string filePath, string threatName)
    {
        try
        {
            if (!File.Exists(filePath))
                return;

            var fileName = Path.GetFileName(filePath);
            var quarantinePath = Path.Combine(_quarantineDirectory, $"{Guid.NewGuid()}_{fileName}");

            // Dosyayı karantinaya taşı
            File.Move(filePath, quarantinePath);

            // Karantina kaydı ekle
            var items = LoadQuarantineItems();
            items.Add(new QuarantineItem
            {
                FileName = fileName,
                ThreatName = threatName,
                QuarantineDate = DateTime.Now,
                OriginalPath = filePath,
                QuarantinePath = quarantinePath
            });

            SaveQuarantineItems(items);
        }
        catch (Exception ex)
        {
            throw new Exception($"Karantina hatası: {ex.Message}");
        }
    }

    public List<QuarantineItem> GetQuarantineItems()
    {
        return LoadQuarantineItems();
    }

    public void DeleteQuarantineItems(List<QuarantineItem> items)
    {
        var allItems = LoadQuarantineItems();
        
        foreach (var item in items)
        {
            try
            {
                if (File.Exists(item.QuarantinePath))
                {
                    File.Delete(item.QuarantinePath);
                }
            }
            catch { }

            allItems.RemoveAll(x => x.QuarantinePath == item.QuarantinePath);
        }

        SaveQuarantineItems(allItems);
    }

    public void RestoreQuarantineItems(List<QuarantineItem> items)
    {
        var allItems = LoadQuarantineItems();

        foreach (var item in items)
        {
            try
            {
                if (File.Exists(item.QuarantinePath))
                {
                    // Orijinal dizin yoksa oluştur
                    var directory = Path.GetDirectoryName(item.OriginalPath);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    File.Move(item.QuarantinePath, item.OriginalPath);
                }
            }
            catch { }

            allItems.RemoveAll(x => x.QuarantinePath == item.QuarantinePath);
        }

        SaveQuarantineItems(allItems);
    }

    private List<QuarantineItem> LoadQuarantineItems()
    {
        if (!File.Exists(_quarantineIndexFile))
            return new List<QuarantineItem>();

        try
        {
            var json = File.ReadAllText(_quarantineIndexFile);
            return JsonConvert.DeserializeObject<List<QuarantineItem>>(json) ?? new List<QuarantineItem>();
        }
        catch
        {
            return new List<QuarantineItem>();
        }
    }

    private void SaveQuarantineItems(List<QuarantineItem> items)
    {
        try
        {
            var json = JsonConvert.SerializeObject(items, Formatting.Indented);
            File.WriteAllText(_quarantineIndexFile, json);
        }
        catch { }
    }
}

