namespace ImageClassifier.Models;

/// <summary>
/// Arayüzde gösterilen, yorumlanmış tahmin sonucu.
/// </summary>
public class PredictionResult
{
    public PredictionResult(string imagePath, IReadOnlyList<ClassScore> scores)
    {
        if (scores.Count == 0)
        {
            throw new ArgumentException("Tahmin sonucu en az bir kategori skoru içermelidir.", nameof(scores));
        }

        ImagePath = imagePath;
        // En yüksek skor en başta olacak şekilde sırala
        AllScores = scores.OrderByDescending(s => s.Score).ToList();
    }

    public string ImagePath { get; }

    public string FileName => Path.GetFileName(ImagePath);

    /// <summary>Tüm kategorilerin skorları (büyükten küçüğe).</summary>
    public IReadOnlyList<ClassScore> AllScores { get; }

    /// <summary>Tahmin edilen kategori (en yüksek skorlu).</summary>
    public string PredictedLabel => AllScores[0].Label;

    /// <summary>Tahmin edilen kategorinin güven skoru (0-1).</summary>
    public float Confidence => AllScores[0].Score;
}
