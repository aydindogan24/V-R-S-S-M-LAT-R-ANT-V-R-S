using System;
using System.IO;
using System.Threading.Tasks;
using AntivirusApp.Models;

namespace AntivirusApp.Services;

public class RealTimeProtectionService
{
    private readonly ThreatDetectionService _threatDetection;
    private FileSystemWatcher? _watcher;
    private bool _isRunning = false;

    public event EventHandler<Threat>? ThreatDetected;

    public RealTimeProtectionService()
    {
        _threatDetection = new ThreatDetectionService();
    }

    public void Start()
    {
        if (_isRunning)
            return;

        try
        {
            _watcher = new FileSystemWatcher
            {
                Path = "C:\\",
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime,
                IncludeSubdirectories = true,
                EnableRaisingEvents = true
            };

            _watcher.Created += Watcher_Created;
            _watcher.Changed += Watcher_Changed;
            _watcher.Renamed += Watcher_Renamed;

            _isRunning = true;
        }
        catch (Exception)
        {
            // İzleme başlatılamadı
        }
    }

    public void Stop()
    {
        if (!_isRunning)
            return;

        _watcher?.Dispose();
        _watcher = null;
        _isRunning = false;
    }

    private async void Watcher_Created(object sender, FileSystemEventArgs e)
    {
        await CheckFileAsync(e.FullPath);
    }

    private async void Watcher_Changed(object sender, FileSystemEventArgs e)
    {
        await CheckFileAsync(e.FullPath);
    }

    private async void Watcher_Renamed(object sender, RenamedEventArgs e)
    {
        await CheckFileAsync(e.FullPath);
    }

    private async Task CheckFileAsync(string filePath)
    {
        try
        {
            // Sadece şüpheli uzantıları kontrol et
            var ext = Path.GetExtension(filePath).ToLower();
            var suspiciousExtensions = new[] { ".exe", ".dll", ".bat", ".cmd", ".scr", ".vbs", ".js", ".jar" };
            
            if (!suspiciousExtensions.Contains(ext))
                return;

            // Dosya kullanımda olabilir, biraz bekle
            await Task.Delay(1000);

            var threat = await _threatDetection.ScanFileAsync(filePath);
            if (threat != null)
            {
                ThreatDetected?.Invoke(this, threat);
            }
        }
        catch
        {
            // Dosya erişilemiyor - görmezden gel
        }
    }
}

