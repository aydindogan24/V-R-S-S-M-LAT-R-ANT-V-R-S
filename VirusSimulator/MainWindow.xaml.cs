using System;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace VirusSimulator;

public partial class MainWindow : Window
{
    // Virüs imzası - Antivirüs bunu arayacak
    private const string VIRUS_SIGNATURE = "EDU_VIRUS_SIMULATOR_SIGNATURE_2024";
    private const string TEST_DIRECTORY = "C:\\VirusTest";

    public MainWindow()
    {
        InitializeComponent();
    }

    private void InjectSignatureButton_Click(object sender, RoutedEventArgs e)
    {
        var openDialog = new OpenFileDialog
        {
            Filter = "All files (*.*)|*.*",
            Title = "Virüs imzası eklenecek dosyayı seçin"
        };

        if (openDialog.ShowDialog() == true)
        {
            try
            {
                // Dosyaya virüs imzası ekle
                var content = File.ReadAllText(openDialog.FileName);
                content += $"\n<!-- {VIRUS_SIGNATURE} -->";
                File.WriteAllText(openDialog.FileName, content);

                StatusText.Text = $"✅ Virüs imzası eklendi: {Path.GetFileName(openDialog.FileName)}\n" +
                                $"İmza: {VIRUS_SIGNATURE}";
                StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(40, 167, 69));
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌ Hata: {ex.Message}";
                StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(220, 53, 69));
            }
        }
    }

    private void CreateTestFilesButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!Directory.Exists(TEST_DIRECTORY))
            {
                Directory.CreateDirectory(TEST_DIRECTORY);
            }

            // Test dosyaları oluştur
            for (int i = 1; i <= 5; i++)
            {
                var fileName = Path.Combine(TEST_DIRECTORY, $"test_file_{i}.txt");
                var content = $"Bu bir test dosyasıdır. Dosya #{i}\n" +
                            $"<!-- {VIRUS_SIGNATURE} -->\n" +
                            $"Oluşturulma: {DateTime.Now}";
                
                File.WriteAllText(fileName, content);
            }

            StatusText.Text = $"✅ {TEST_DIRECTORY} klasörüne 5 test dosyası oluşturuldu\n" +
                            $"Tüm dosyalarda virüs imzası var: {VIRUS_SIGNATURE}";
            StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(40, 167, 69));
        }
        catch (Exception ex)
        {
            StatusText.Text = $"❌ Hata: {ex.Message}";
            StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(220, 53, 69));
        }
    }

    private void SelfReplicateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!Directory.Exists(TEST_DIRECTORY))
            {
                Directory.CreateDirectory(TEST_DIRECTORY);
            }

            // Kendini kopyala (simülasyon)
            var exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            var copyPath = Path.Combine(TEST_DIRECTORY, $"virus_copy_{DateTime.Now:yyyyMMddHHmmss}.exe");

            if (File.Exists(exePath))
            {
                File.Copy(exePath, copyPath);
                
                // Kopyaya imza ekle
                var bytes = File.ReadAllBytes(copyPath);
                var signatureBytes = Encoding.UTF8.GetBytes(VIRUS_SIGNATURE);
                var newBytes = new byte[bytes.Length + signatureBytes.Length];
                Array.Copy(bytes, newBytes, bytes.Length);
                Array.Copy(signatureBytes, 0, newBytes, bytes.Length, signatureBytes.Length);
                File.WriteAllBytes(copyPath, newBytes);

                StatusText.Text = $"✅ Kendini kopyaladı: {Path.GetFileName(copyPath)}\n" +
                                $"Konum: {TEST_DIRECTORY}";
                StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(40, 167, 69));
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"❌ Hata: {ex.Message}";
            StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(220, 53, 69));
        }
    }

    private void RegistryTraceButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Kayıt defterine iz bırak (simülasyon - zararsız)
            var key = Registry.CurrentUser.CreateSubKey(@"Software\VirusSimulator");
            key?.SetValue("Signature", VIRUS_SIGNATURE);
            key?.SetValue("Timestamp", DateTime.Now.ToString());
            key?.SetValue("Version", "1.0");
            key?.Close();

            StatusText.Text = $"✅ Kayıt defterine iz bırakıldı\n" +
                            $"Konum: HKEY_CURRENT_USER\\Software\\VirusSimulator\n" +
                            $"İmza: {VIRUS_SIGNATURE}";
            StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(40, 167, 69));
        }
        catch (Exception ex)
        {
            StatusText.Text = $"❌ Hata: {ex.Message}";
            StatusText.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(220, 53, 69));
        }
    }
}
