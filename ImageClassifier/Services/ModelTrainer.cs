using System.Diagnostics;
using ImageClassifier.Models;
using Microsoft.ML;

namespace ImageClassifier.Services;

/// <summary>
/// ML.NET ile görüntü sınıflandırma modelini kodla eğitir (transfer öğrenme).
/// Önceden eğitilmiş MobileNetV2 (ONNX) her görüntüden bir özellik vektörü çıkarır,
/// bu vektörler üzerinde çok sınıflı bir sınıflandırıcı (L-BFGS Maximum Entropy) eğitilir.
/// </summary>
public class ModelTrainer
{
    private readonly MLContext _mlContext = new MLContext(seed: 1);
    private readonly string _onnxModelPath;

    public ModelTrainer(string onnxModelPath)
    {
        _onnxModelPath = onnxModelPath;
    }

    /// <summary>
    /// Veri setini okur, %80 eğitim / %20 test olarak ayırır, modeli eğitir, test verisiyle
    /// değerlendirir ve modeli .zip dosyası olarak kaydeder.
    /// </summary>
    /// <param name="progress">Arayüze ilerleme mesajı göndermek için (isteğe bağlı).</param>
    public TrainingReport Train(string datasetFolder, string modelSavePath, IProgress<string>? progress = null)
    {
        if (!File.Exists(_onnxModelPath))
        {
            throw new FileNotFoundException($"Özellik çıkarıcı ONNX modeli bulunamadı:\n{_onnxModelPath}");
        }

        var stopwatch = Stopwatch.StartNew();

        progress?.Report("Veri seti okunuyor...");
        List<ImageData> images = DatasetLoader.LoadFromFolder(datasetFolder);
        var categories = images.Select(i => i.Label).Distinct().OrderBy(c => c).ToList();

        IDataView allData = _mlContext.Data.LoadFromEnumerable(images);
        allData = _mlContext.Data.ShuffleRows(allData, seed: 1);
        var split = _mlContext.Data.TrainTestSplit(allData, testFraction: 0.2, seed: 1);

        // Eğitim işlem hattı: etiketi sayıya çevir → özellik çıkar → sınıflandırıcı → sayıyı tekrar etikete çevir
        var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "Label", inputColumnName: "Label")
            .Append(ImagePipeline.CreateFeatureExtractor(_mlContext, _onnxModelPath))
            .AppendCacheCheckpoint(_mlContext)
            .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                labelColumnName: "Label", featureColumnName: "Features"))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel",
                inputColumnName: "PredictedLabel"));

        progress?.Report($"Model eğitiliyor ({images.Count} görüntü, {categories.Count} kategori)...");
        ITransformer model = pipeline.Fit(split.TrainSet);

        progress?.Report("Model test verisiyle değerlendiriliyor...");
        IDataView testPredictions = model.Transform(split.TestSet);
        var metrics = _mlContext.MulticlassClassification.Evaluate(testPredictions, labelColumnName: "Label");

        progress?.Report("Model kaydediliyor...");
        string? folder = Path.GetDirectoryName(modelSavePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
        // ONNX modeli de .zip dosyasının içine gömülür; tahmin için ayrıca gerekmez
        _mlContext.Model.Save(model, allData.Schema, modelSavePath);

        stopwatch.Stop();
        long testCount = _mlContext.Data.CreateEnumerable<ImageData>(split.TestSet, reuseRowObject: false).Count();

        return new TrainingReport
        {
            ImageCount = images.Count,
            TestImageCount = (int)testCount,
            TrainImageCount = images.Count - (int)testCount,
            Categories = categories,
            Accuracy = metrics.MicroAccuracy,
            LogLoss = metrics.LogLoss,
            Duration = stopwatch.Elapsed,
            ModelPath = modelSavePath
        };
    }
}
