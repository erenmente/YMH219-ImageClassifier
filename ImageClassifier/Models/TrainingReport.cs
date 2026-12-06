namespace ImageClassifier.Models;

/// <summary>
/// Model eğitimi bittikten sonra kullanıcıya gösterilen özet bilgiler.
/// </summary>
public class TrainingReport
{
    public int ImageCount { get; init; }

    public int TrainImageCount { get; init; }

    public int TestImageCount { get; init; }

    public IReadOnlyList<string> Categories { get; init; } = Array.Empty<string>();

    /// <summary>Test görüntülerinde doğru tahmin oranı (0-1).</summary>
    public double Accuracy { get; init; }

    /// <summary>Logaritmik kayıp: küçük olması modelin tahminlerinden daha emin olduğunu gösterir.</summary>
    public double LogLoss { get; init; }

    public TimeSpan Duration { get; init; }

    public string ModelPath { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"Kategori sayısı: {Categories.Count} ({string.Join(", ", Categories)})\n" +
               $"Görüntü sayısı: {ImageCount} (eğitim: {TrainImageCount}, test: {TestImageCount})\n" +
               $"Test doğruluğu: {Accuracy:P1}\n" +
               $"Log-loss: {LogLoss:F3}\n" +
               $"Süre: {Duration.TotalSeconds:F1} sn\n" +
               $"Kaydedilen model: {ModelPath}";
    }
}
