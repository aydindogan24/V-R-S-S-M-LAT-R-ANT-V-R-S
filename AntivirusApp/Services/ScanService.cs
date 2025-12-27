using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AntivirusApp.Models;

namespace AntivirusApp.Services;

public class ScanService
{
    private readonly ThreatDetectionService _threatDetection;
    private CancellationTokenSource? _cancellationTokenSource;
    private int _scannedFiles = 0;
    private int _threatsFound = 0;

    public ScanService()
    {
        _threatDetection = new ThreatDetectionService();
    }

    public event EventHandler<ScanProgressEventArgs>? ScanProgress;
    public event EventHandler<ThreatDetectedEventArgs>? ThreatDetected;

    public int ScannedFiles => _scannedFiles;
    public int ThreatsFound => _threatsFound;

    public async Task ScanDirectoryAsync(string directoryPath, IProgress<ScanProgressInfo> progress)
    {
        _cancellationTokenSource = new CancellationTokenSource();
        _scannedFiles = 0;
        _threatsFound = 0;

        try
        {
            var files = GetAllFiles(directoryPath);
            int totalFiles = files.Count;
            int currentFile = 0;

            foreach (var file in files)
            {
                if (_cancellationTokenSource.Token.IsCancellationRequested)
                    break;

                try
                {
                    currentFile++;
                    _scannedFiles++;

                    var threat = await _threatDetection.ScanFileAsync(file);
                    
                    if (threat != null)
                    {
                        _threatsFound++;
                        ThreatDetected?.Invoke(this, new ThreatDetectedEventArgs { Threat = threat });
                    }

                    progress?.Report(new ScanProgressInfo
                    {
                        CurrentFile = currentFile,
                        TotalFiles = totalFiles,
                        CurrentFilePath = file,
                        ThreatsFound = _threatsFound
                    });
                }
                catch (Exception ex)
                {
                    // Dosya erişim hatası - devam et
                    System.Diagnostics.Debug.WriteLine($"Dosya taranamadı: {file} - {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Tarama hatası: {ex.Message}");
        }
    }

    public void StopScan()
    {
        _cancellationTokenSource?.Cancel();
    }

    private List<string> GetAllFiles(string directoryPath)
    {
        var files = new List<string>();
        
        try
        {
            // Sadece belirli uzantıları tara (güvenlik için)
            var extensions = new[] { ".exe", ".dll", ".bat", ".cmd", ".scr", ".vbs", ".js", ".jar", ".com", ".pif" };
            
            foreach (var file in Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories))
            {
                var ext = Path.GetExtension(file).ToLower();
                if (extensions.Contains(ext))
                {
                    files.Add(file);
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Erişim reddedildi - devam et
        }
        catch (Exception)
        {
            // Diğer hatalar - devam et
        }

        return files;
    }
}

public class ScanProgressInfo
{
    public int CurrentFile { get; set; }
    public int TotalFiles { get; set; }
    public string CurrentFilePath { get; set; } = string.Empty;
    public int ThreatsFound { get; set; }
}

public class ScanProgressEventArgs : EventArgs
{
    public ScanProgressInfo ProgressInfo { get; set; } = new();
}

public class ThreatDetectedEventArgs : EventArgs
{
    public Threat Threat { get; set; } = new();
}

