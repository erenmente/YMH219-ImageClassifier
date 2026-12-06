namespace ImageClassifier.Models;

/// <summary>
/// Bir kategori ve o kategoriye ait güven skoru (0-1 arası olasılık).
/// </summary>
public class ClassScore
{
    public ClassScore(string label, float score)
    {
        Label = label;
        Score = score;
    }

    public string Label { get; }

    public float Score { get; }

    /// <summary>Skoru yüzde olarak yazar, ör. "%92,4".</summary>
    public string ScoreText => Score.ToString("P1");
}
