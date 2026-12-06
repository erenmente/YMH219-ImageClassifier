using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier.Forms;

/// <summary>
/// Uygulamanın ana penceresi: görüntü seçme, tahmin, model eğitme/yükleme ve toplu tahmin.
/// Asıl iş mantığı Services klasöründeki sınıflardadır; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    // Uygulama klasöründeki varsayılan dosyalar (csproj ile derleme çıktısına kopyalanır)
    private static readonly string AssetsFolder = Path.Combine(AppContext.BaseDirectory, "Assets");
    private static readonly string DefaultModelPath = Path.Combine(AssetsFolder, "model.zip");
    private static readonly string OnnxModelPath = Path.Combine(AssetsFolder, "mobilenetv2-7.onnx");

    // Güven skoru bu değerin altındaysa kullanıcı "emin değil" uyarısı görür
    private const float LowConfidenceThreshold = 0.60f;

    private readonly ImageClassifierService _classifier = new ImageClassifierService();
    private readonly List<PredictionResult> _results = new List<PredictionResult>();

    public MainForm()
    {
        InitializeComponent();
    }

    // ------------------------------------------------------------------ Form olayları

    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Uygulama açılırken hazır eğitilmiş modeli yüklemeyi dene
        if (File.Exists(DefaultModelPath))
        {
            TryLoadModel(DefaultModelPath);
        }
        else
        {
            lblModelStatus.Text = "Model bulunamadı. \"Modeli Eğit\" veya \"Model Yükle\" ile başlayın.";
            lblModelStatus.ForeColor = Color.DarkRed;
        }
        UpdateButtons();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        picImage.Image?.Dispose();
    }

    // ------------------------------------------------------------------ Model

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "ML.NET model dosyasını seçin",
            Filter = "ML.NET modeli (*.zip)|*.zip|Tüm dosyalar (*.*)|*.*",
            InitialDirectory = AssetsFolder
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            TryLoadModel(dialog.FileName);
            UpdateButtons();
        }
    }

    private async void btnTrain_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Veri seti klasörünü seçin (her alt klasör bir kategori olmalı)",
            UseDescriptionForTitle = true
        };
        string? defaultDataset = FindDefaultDatasetFolder();
        if (defaultDataset != null)
        {
            dialog.SelectedPath = defaultDataset;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        SetBusy(true, "Eğitim başlıyor...");
        try
        {
            var trainer = new ModelTrainer(OnnxModelPath);
            // Progress<T> mesajları arayüz iş parçacığına (UI thread) geri taşır
            var progress = new Progress<string>(message => lblStatus.Text = message);

            // Eğitim uzun sürebilir; arayüz donmasın diye arka planda çalıştırılır
            TrainingReport report = await Task.Run(() => trainer.Train(dialog.SelectedPath, DefaultModelPath, progress));

            TryLoadModel(report.ModelPath);
            SetStatus("Eğitim tamamlandı.");
            MessageBox.Show(this, report.ToString(), "Eğitim Tamamlandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SetStatus("Eğitim başarısız.");
            ShowError("Model eğitilemedi", ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ------------------------------------------------------------------ Tek görüntü tahmini

    private async void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = "Görüntüler (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*"
        };
        string? samples = FindRepoFolder("samples");
        if (samples != null)
        {
            dialog.InitialDirectory = samples;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await PredictSingleAsync(dialog.FileName);
        }
    }

    private void picImage_DragEnter(object? sender, DragEventArgs e)
    {
        bool hasFile = e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop);
        e.Effect = hasFile && btnSelectImage.Enabled ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void picImage_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            await PredictSingleAsync(files[0]);
        }
    }

    private async Task PredictSingleAsync(string imagePath)
    {
        if (!_classifier.IsModelLoaded)
        {
            MessageBox.Show(this, "Önce bir model yükleyin veya eğitin.", "Model Yok",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Görüntüyü göster; geçersizse tahmine hiç geçme
        if (!ShowImage(imagePath))
        {
            return;
        }

        SetBusy(true, "Tahmin yapılıyor...");
        try
        {
            PredictionResult result = await Task.Run(() => _classifier.Predict(imagePath));
            ShowPrediction(result);
            AddResult(result);
            SetStatus($"Tahmin: {result.PredictedLabel} ({result.Confidence:P1})");
        }
        catch (Exception ex)
        {
            ClearPrediction();
            SetStatus("Tahmin yapılamadı.");
            ShowError("Tahmin yapılamadı", ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ------------------------------------------------------------------ Toplu tahmin ve kaydetme

    private async void btnPredictFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "İçindeki tüm görüntüler tahmin edilecek klasörü seçin",
            UseDescriptionForTitle = true
        };
        string? samples = FindRepoFolder("samples");
        if (samples != null)
        {
            dialog.SelectedPath = samples;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        List<string> files;
        try
        {
            files = DatasetLoader.GetImageFiles(dialog.SelectedPath);
        }
        catch (Exception ex)
        {
            ShowError("Klasör okunamadı", ex);
            return;
        }

        if (files.Count == 0)
        {
            MessageBox.Show(this, "Seçilen klasörde görüntü dosyası (jpg, png, bmp) yok.", "Görüntü Yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SetBusy(true, "Toplu tahmin başlıyor...");
        _results.Clear();
        lstResults.Items.Clear();
        var failedFiles = new List<string>();

        try
        {
            for (int i = 0; i < files.Count; i++)
            {
                string file = files[i];
                SetStatus($"Tahmin ediliyor: {i + 1}/{files.Count} - {Path.GetFileName(file)}");
                try
                {
                    PredictionResult result = await Task.Run(() => _classifier.Predict(file));
                    AddResult(result);
                }
                catch (Exception)
                {
                    // Bozuk bir dosya yüzünden tüm işlem durmasın; atlanan dosyalar sonda bildirilir
                    failedFiles.Add(Path.GetFileName(file));
                }
            }

            lblBatchInfo.Text = $"{_results.Count} görüntü tahmin edildi" +
                                (failedFiles.Count > 0 ? $", {failedFiles.Count} dosya atlandı." : ".") +
                                $"  Dağılım: {GetDistributionText()}";
            SetStatus("Toplu tahmin tamamlandı.");

            if (failedFiles.Count > 0)
            {
                MessageBox.Show(this, "Şu dosyalar okunamadığı için atlandı:\n\n" + string.Join("\n", failedFiles),
                    "Atlanan Dosyalar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // İlk sonucu seç ki görüntüsü ve skorları gösterilsin
            if (lstResults.Items.Count > 0)
            {
                lstResults.Items[0].Selected = true;
            }
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void btnSaveResults_Click(object? sender, EventArgs e)
    {
        if (_results.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek tahmin sonucu yok.", "Sonuç Yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = $"tahmin_sonuclari_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            ResultExporter.SaveToCsv(_results, dialog.FileName);
            SetStatus($"{_results.Count} sonuç kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex)
        {
            ShowError("Sonuçlar kaydedilemedi", ex);
        }
    }

    private void lstResults_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstResults.SelectedItems.Count == 0)
        {
            return;
        }

        if (lstResults.SelectedItems[0].Tag is PredictionResult result)
        {
            ShowImage(result.ImagePath);
            ShowPrediction(result);
        }
    }

    // ------------------------------------------------------------------ Yardımcı metotlar

    private void TryLoadModel(string modelPath)
    {
        try
        {
            _classifier.LoadModel(modelPath);
            lblModelStatus.Text = $"Model yüklendi: {Path.GetFileName(modelPath)}  ·  " +
                                  $"{_classifier.Labels.Count} kategori: {string.Join(", ", _classifier.Labels)}";
            lblModelStatus.ForeColor = Color.DarkGreen;
            SetStatus("Model hazır. Bir görüntü seçin.");
        }
        catch (Exception ex)
        {
            ShowError("Model yüklenemedi", ex);
            if (!_classifier.IsModelLoaded)
            {
                lblModelStatus.Text = "Model yüklenemedi.";
                lblModelStatus.ForeColor = Color.DarkRed;
            }
        }
    }

    /// <summary>
    /// Görüntüyü PictureBox'ta gösterir. Dosya kilitli kalmasın diye görüntünün bir kopyası alınır.
    /// </summary>
    private bool ShowImage(string imagePath)
    {
        try
        {
            if (!File.Exists(imagePath))
            {
                throw new FileNotFoundException($"Görüntü dosyası bulunamadı:\n{imagePath}");
            }

            Bitmap copy;
            using (var stream = File.OpenRead(imagePath))
            using (var image = Image.FromStream(stream))
            {
                copy = new Bitmap(image);
            }

            Image? old = picImage.Image;
            picImage.Image = copy;
            old?.Dispose();
            lblFileName.Text = imagePath;
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is IOException)
        {
            // Image.FromStream geçersiz görüntüde ArgumentException fırlatır
            ShowError("Görüntü açılamadı",
                new InvalidDataException($"Dosya geçerli bir görüntü değil:\n{Path.GetFileName(imagePath)}", ex));
            return false;
        }
        catch (Exception ex)
        {
            ShowError("Görüntü açılamadı", ex);
            return false;
        }
    }

    private void ShowPrediction(PredictionResult result)
    {
        bool lowConfidence = result.Confidence < LowConfidenceThreshold;

        lblPrediction.Text = lowConfidence ? $"{result.PredictedLabel} (emin değil)" : result.PredictedLabel;
        lblPrediction.ForeColor = lowConfidence ? Color.DarkOrange : Color.DarkGreen;
        lblConfidence.Text = $"Güven skoru: {result.AllScores[0].ScoreText}";
        prgConfidence.Value = (int)Math.Round(result.Confidence * 100);

        lstScores.Items.Clear();
        foreach (ClassScore score in result.AllScores)
        {
            var item = new ListViewItem(score.Label);
            item.SubItems.Add(score.ScoreText);
            lstScores.Items.Add(item);
        }
    }

    private void ClearPrediction()
    {
        lblPrediction.Text = "-";
        lblPrediction.ForeColor = SystemColors.ControlText;
        lblConfidence.Text = "Güven skoru: -";
        prgConfidence.Value = 0;
        lstScores.Items.Clear();
    }

    private void AddResult(PredictionResult result)
    {
        _results.Add(result);

        var item = new ListViewItem(result.FileName) { Tag = result };
        item.SubItems.Add(result.PredictedLabel);
        item.SubItems.Add(result.AllScores[0].ScoreText);
        item.SubItems.Add(result.AllScores.Count > 1
            ? $"{result.AllScores[1].Label} ({result.AllScores[1].ScoreText})"
            : "-");
        if (result.Confidence < LowConfidenceThreshold)
        {
            item.ForeColor = Color.DarkOrange;
        }
        lstResults.Items.Add(item);
        lblBatchInfo.Text = $"{_results.Count} sonuç listede.";
    }

    private string GetDistributionText()
    {
        return string.Join(", ", _results.GroupBy(r => r.PredictedLabel)
                                         .OrderByDescending(g => g.Count())
                                         .Select(g => $"{g.Key}: {g.Count()}"));
    }

    private void SetBusy(bool busy, string? status = null)
    {
        UseWaitCursor = busy;
        btnTrain.Enabled = !busy;
        btnLoadModel.Enabled = !busy;
        if (busy)
        {
            btnSelectImage.Enabled = false;
            btnPredictFolder.Enabled = false;
            btnSaveResults.Enabled = false;
        }
        else
        {
            UpdateButtons();
        }

        if (status != null)
        {
            SetStatus(status);
        }
    }

    private void UpdateButtons()
    {
        btnSelectImage.Enabled = _classifier.IsModelLoaded;
        btnPredictFolder.Enabled = _classifier.IsModelLoaded;
        btnSaveResults.Enabled = _results.Count > 0;
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void ShowError(string title, Exception ex)
    {
        MessageBox.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Uygulama klasöründen yukarı doğru çıkarak depodaki "dataset" klasörünü bulur
    /// (Visual Studio'dan çalıştırıldığında exe bin\Debug\... altında olur).
    /// </summary>
    private static string? FindDefaultDatasetFolder() => FindRepoFolder("dataset");

    private static string? FindRepoFolder(string folderName)
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, folderName);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
            directory = directory.Parent;
        }
        return null;
    }
}
