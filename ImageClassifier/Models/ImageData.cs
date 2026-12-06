namespace ImageClassifier.Models;

/// <summary>
/// Eğitim veri setindeki bir görüntü: dosya yolu ve etiketi (kategori adı).
/// ML.NET bu sınıfın özelliklerini sütun olarak okur.
/// </summary>
public class ImageData
{
    public string ImagePath { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}
