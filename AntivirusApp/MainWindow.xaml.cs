using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AntivirusApp.Models;
using AntivirusApp.Services;
using Microsoft.Win32;
using Forms = System.Windows.Forms;
using WpfMessageBox = System.Windows.MessageBox;
using System.Text;

namespace AntivirusApp;

public partial class MainWindow : Window
{
    private readonly ScanService _scanService;
    private readonly QuarantineService _quarantineService;
    private readonly RealTimeProtectionService _realTimeProtection;
    private readonly VirusRemovalService _virusRemovalService;
    private readonly ObservableCollection<Threat> _threats;
    private readonly ObservableCollection<QuarantineItem> _quarantineItems;

    public MainWindow()
    {
        InitializeComponent();
        
        _scanService = new ScanService();
        _quarantineService = new QuarantineService();
        _realTimeProtection = new RealTimeProtectionService();
        _virusRemovalService = new VirusRemovalService();
        
        _threats = new ObservableCollection<Threat>();
        _quarantineItems = new ObservableCollection<QuarantineItem>();
        
        ThreatsDataGrid.ItemsSource = _threats;
        QuarantineDataGrid.ItemsSource = _quarantineItems;
        
        _scanService.ThreatDetected += ScanService_ThreatDetected;
        
        LoadQuarantineItems();
    }

    private void ScanService_ThreatDetected(object? sender, ThreatDetectedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            _threats.Add(e.Threat);
            ThreatsFoundText.Text = _threats.Count.ToString();
        });
    }

    private async void ScanFolderButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Forms.FolderBrowserDialog();
        var result = dialog.ShowDialog();
        if (result == Forms.DialogResult.OK && !string.IsNullOrEmpty(dialog.SelectedPath))
        {
            await StartScan(dialog.SelectedPath);
        }
    }

    private async void FullScanButton_Click(object sender, RoutedEventArgs e)
    {
        var result = WpfMessageBox.Show(
            "Tam sistem taraması uzun sürebilir. Devam etmek istiyor musunuz?",
            "Onay",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            await StartScan("C:\\");
        }
    }

    private async Task StartScan(string path)
    {
        _threats.Clear();
        ThreatsFoundText.Text = "0";
        ScannedFilesText.Text = "0";
        ScanProgressBar.Value = 0;
        StopScanButton.IsEnabled = true;

        var progress = new Progress<ScanProgressInfo>(info =>
        {
            ScanProgressBar.Maximum = info.TotalFiles;
            ScanProgressBar.Value = info.CurrentFile;
            ScanStatusText.Text = $"Taranıyor: {Path.GetFileName(info.CurrentFilePath)} ({info.CurrentFile}/{info.TotalFiles})";
            ScannedFilesText.Text = info.CurrentFile.ToString();
            ThreatsFoundText.Text = info.ThreatsFound.ToString();
        });

        try
        {
            await _scanService.ScanDirectoryAsync(path, progress);
            ScanStatusText.Text = "Tarama tamamlandı!";
        }
        catch (Exception ex)
        {
            WpfMessageBox.Show($"Tarama hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            StopScanButton.IsEnabled = false;
        }
    }

    private void StopScanButton_Click(object sender, RoutedEventArgs e)
    {
        _scanService.StopScan();
        ScanStatusText.Text = "Tarama durduruldu";
        StopScanButton.IsEnabled = false;
    }

    private void DeleteQuarantineButton_Click(object sender, RoutedEventArgs e)
    {
        var selected = _quarantineItems.Where(x => x.IsSelected).ToList();
        if (selected.Count == 0)
        {
            WpfMessageBox.Show("Lütfen silmek için dosya seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = WpfMessageBox.Show(
            $"{selected.Count} dosya kalıcı olarak silinecek. Emin misiniz?",
            "Onay",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            _quarantineService.DeleteQuarantineItems(selected);
            LoadQuarantineItems();
        }
    }

    private void RestoreQuarantineButton_Click(object sender, RoutedEventArgs e)
    {
        var selected = _quarantineItems.Where(x => x.IsSelected).ToList();
        if (selected.Count == 0)
        {
            WpfMessageBox.Show("Lütfen geri yüklemek için dosya seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = WpfMessageBox.Show(
            $"{selected.Count} dosya geri yüklenecek. Emin misiniz?",
            "Onay",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                _quarantineService.RestoreQuarantineItems(selected);
                LoadQuarantineItems();
                WpfMessageBox.Show("Dosyalar başarıyla geri yüklendi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                WpfMessageBox.Show($"Geri yükleme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void RefreshQuarantineButton_Click(object sender, RoutedEventArgs e)
    {
        LoadQuarantineItems();
    }

    private void LoadQuarantineItems()
    {
        _quarantineItems.Clear();
        var items = _quarantineService.GetQuarantineItems();
        foreach (var item in items)
        {
            _quarantineItems.Add(item);
        }
    }

    private void RealTimeProtectionCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        _realTimeProtection.Start();
        StatusIndicator.Foreground = new SolidColorBrush(Colors.Green);
        StatusText.Text = "Korumalı (Gerçek Zamanlı Aktif)";
        
        _realTimeProtection.ThreatDetected += (s, threat) =>
        {
            Dispatcher.Invoke(() =>
            {
                ProtectionLogListBox.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] Tehdit tespit edildi: {threat.FilePath}");
                
                // Otomatik karantina
                _quarantineService.QuarantineFile(threat.FilePath, threat.ThreatName);
                LoadQuarantineItems();
            });
        };
    }

    private void RealTimeProtectionCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        _realTimeProtection.Stop();
        StatusIndicator.Foreground = new SolidColorBrush(Colors.Orange);
        StatusText.Text = "Korumalı (Pasif)";
    }

    private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
    {
        var report = $"🛡️ ANTİVİRÜS TARAMA RAPORU\n";
        report += $"═══════════════════════════════════════\n\n";
        report += $"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n\n";
        
        report += $"📊 İSTATİSTİKLER\n";
        report += $"─────────────────────────────────────\n";
        report += $"Taranan Dosyalar: {_scanService.ScannedFiles}\n";
        report += $"Tespit Edilen Tehditler: {_threats.Count}\n";
        report += $"Karantinadaki Dosyalar: {_quarantineItems.Count}\n\n";
        
        report += $"⚠️ TESPİT EDİLEN TEHDİTLER\n";
        report += $"─────────────────────────────────────\n";
        foreach (var threat in _threats)
        {
            report += $"• {Path.GetFileName(threat.FilePath)}\n";
            report += $"  Tehdit: {threat.ThreatName}\n";
            report += $"  Konum: {threat.FilePath}\n";
            report += $"  Tarih: {threat.DetectedDate:dd.MM.yyyy HH:mm:ss}\n\n";
        }
        
        report += $"🔒 KARANTİNA\n";
        report += $"─────────────────────────────────────\n";
        foreach (var item in _quarantineItems)
        {
            report += $"• {item.FileName}\n";
            report += $"  Tehdit: {item.ThreatName}\n";
            report += $"  Tarih: {item.QuarantineDate:dd.MM.yyyy HH:mm:ss}\n\n";
        }
        
        ReportTextBox.Text = report;
    }

    private void SaveReportButton_Click(object sender, RoutedEventArgs e)
    {
        var saveDialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = $"Antivirus_Rapor_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (saveDialog.ShowDialog() == true)
        {
            try
            {
                File.WriteAllText(saveDialog.FileName, ReportTextBox.Text);
                WpfMessageBox.Show("Rapor başarıyla kaydedildi.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                WpfMessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void CleanThreatsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_threats.Count == 0)
        {
            WpfMessageBox.Show("Temizlenecek tehdit bulunamadı.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = WpfMessageBox.Show(
            $"{_threats.Count} tehdit temizlenecek. Devam etmek istiyor musunuz?",
            "Onay",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            int cleaned = 0;
            int failed = 0;

            foreach (var threat in _threats.ToList())
            {
                try
                {
                    if (_virusRemovalService.RemoveVirusSignature(threat.FilePath, threat))
                    {
                        cleaned++;
                        threat.Status = "Temizlendi";
                    }
                    else
                    {
                        failed++;
                        threat.Status = "Temizlenemedi";
                    }
                }
                catch
                {
                    failed++;
                    threat.Status = "Hata";
                }
            }

            // Kayıt defterini temizle
            _virusRemovalService.CleanRegistryTraces();

            // Temizlenen tehditleri listeden kaldır
            var cleanedThreats = _threats.Where(t => t.Status == "Temizlendi").ToList();
            foreach (var threat in cleanedThreats)
            {
                _threats.Remove(threat);
            }

            ThreatsFoundText.Text = _threats.Count.ToString();

            WpfMessageBox.Show(
                $"Temizleme tamamlandı!\n\nTemizlenen: {cleaned}\nBaşarısız: {failed}",
                "Temizleme Sonucu",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
