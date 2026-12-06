using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Eğitilmiş ML.NET modelini yükler ve görüntüler için tahmin (Predict) yapar.
/// </summary>
public class ImageClassifierService
{
    private readonly MLContext _mlContext = new MLContext();
    private PredictionEngine<ImageData, ImagePrediction>? _predictionEngine;
    private string[] _labels = Array.Empty<string>();

    /// <summary>Model yüklü mü?</summary>
    public bool IsModelLoaded => _predictionEngine != null;

    /// <summary>Yüklü modelin bildiği kategoriler.</summary>
    public IReadOnlyList<string> Labels => _labels;

    public string ModelPath { get; private set; } = string.Empty;

    /// <summary>
    /// .zip model dosyasını yükler.
    /// </summary>
    /// <exception cref="FileNotFoundException">Dosya yoksa.</exception>
    /// <exception cref="InvalidDataException">Dosya geçerli bir ML.NET görüntü modeli değilse.</exception>
    public void LoadModel(string modelPath)
    {
        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException($"Model dosyası bulunamadı:\n{modelPath}");
        }

        try
        {
            ITransformer model = _mlContext.Model.Load(modelPath, out _);
            var engine = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);

            // Kategori adları "Score" sütununun slot adlarında saklanır (skor dizisiyle aynı sırada)
            VBuffer<ReadOnlyMemory<char>> slotNames = default;
            engine.OutputSchema["Score"].GetSlotNames(ref slotNames);
            string[] labels = slotNames.DenseValues().Select(s => s.ToString()).ToArray();

            if (labels.Length < 2)
            {
                throw new InvalidDataException("Modelde en az iki kategori bulunmalıdır.");
            }

            // Hata yoksa eskisinin yerine geçir
            _predictionEngine?.Dispose();
            _predictionEngine = engine;
            _labels = labels;
            ModelPath = modelPath;
        }
        catch (InvalidDataException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidDataException(
                $"Model dosyası yüklenemedi. Dosya bozuk ya da bu uygulamanın modeli olmayabilir.\n\nAyrıntı: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Tek bir görüntünün kategorisini tahmin eder.
    /// </summary>
    /// <exception cref="InvalidOperationException">Model yüklenmemişse.</exception>
    /// <exception cref="FileNotFoundException">Görüntü dosyası yoksa.</exception>
    /// <exception cref="InvalidDataException">Dosya geçerli bir görüntü değilse.</exception>
    public PredictionResult Predict(string imagePath)
    {
        if (_predictionEngine == null)
        {
            throw new InvalidOperationException("Önce bir model yükleyin veya eğitin.");
        }

        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException($"Görüntü dosyası bulunamadı:\n{imagePath}");
        }

        if (!DatasetLoader.IsImageFile(imagePath))
        {
            throw new InvalidDataException(
                $"Desteklenmeyen dosya türü: {Path.GetExtension(imagePath)}\n" +
                $"Desteklenenler: {string.Join(", ", DatasetLoader.ImageExtensions)}");
        }

        ImagePrediction prediction;
        try
        {
            prediction = _predictionEngine.Predict(new ImageData { ImagePath = imagePath });
        }
        catch (Exception ex)
        {
            throw new InvalidDataException(
                $"Görüntü okunamadı (dosya bozuk olabilir):\n{Path.GetFileName(imagePath)}\n\nAyrıntı: {ex.Message}", ex);
        }

        var scores = new List<ClassScore>();
        for (int i = 0; i < _labels.Length && i < prediction.Score.Length; i++)
        {
            scores.Add(new ClassScore(_labels[i], prediction.Score[i]));
        }

        return new PredictionResult(imagePath, scores);
    }
}
