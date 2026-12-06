using Microsoft.ML.Data;

namespace ImageClassifier.Models;

/// <summary>
/// ML.NET modelinin ham çıktısı. Sütun adları eğitim işlem hattındaki (pipeline) adlarla aynı olmalıdır.
/// </summary>
public class ImagePrediction
{
    /// <summary>Modelin tahmin ettiği kategori adı.</summary>
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her kategori için olasılık değeri (toplamı 1). Sırası modelin etiket sırasıdır.</summary>
    [ColumnName("Score")]
    public float[] Score { get; set; } = Array.Empty<float>();
}
