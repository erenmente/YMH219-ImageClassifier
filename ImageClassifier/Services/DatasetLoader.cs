using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Etiketli görüntü veri setini klasörden okur.
/// Beklenen yapı: her alt klasör bir kategoridir, klasör adı etiket olarak kullanılır.
///   dataset/papatya/*.jpg
///   dataset/gul/*.jpg
/// </summary>
public static class DatasetLoader
{
    /// <summary>Desteklenen görüntü uzantıları.</summary>
    public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

    public static bool IsImageFile(string path)
    {
        string extension = Path.GetExtension(path).ToLowerInvariant();
        return ImageExtensions.Contains(extension);
    }

    /// <summary>
    /// Klasördeki tüm görüntüleri etiketleriyle birlikte döndürür.
    /// </summary>
    /// <exception cref="DirectoryNotFoundException">Klasör yoksa.</exception>
    /// <exception cref="InvalidDataException">En az iki kategori veya yeterli görüntü yoksa.</exception>
    public static List<ImageData> LoadFromFolder(string datasetFolder)
    {
        if (!Directory.Exists(datasetFolder))
        {
            throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı:\n{datasetFolder}");
        }

        var images = new List<ImageData>();

        foreach (string categoryFolder in Directory.GetDirectories(datasetFolder).OrderBy(d => d))
        {
            string label = Path.GetFileName(categoryFolder);

            foreach (string file in Directory.GetFiles(categoryFolder).Where(IsImageFile).OrderBy(f => f))
            {
                images.Add(new ImageData { ImagePath = file, Label = label });
            }
        }

        var categories = images.Select(i => i.Label).Distinct().ToList();
        if (categories.Count < 2)
        {
            throw new InvalidDataException(
                "Veri setinde en az iki kategori (görüntü içeren alt klasör) bulunmalıdır.\n" +
                "Örnek yapı: dataset\\papatya\\*.jpg, dataset\\gul\\*.jpg");
        }

        // Her kategoride en az birkaç örnek olmalı; aksi halde model öğrenemez
        const int minimumPerCategory = 5;
        var smallCategories = images.GroupBy(i => i.Label)
                                    .Where(g => g.Count() < minimumPerCategory)
                                    .Select(g => g.Key)
                                    .ToList();
        if (smallCategories.Count > 0)
        {
            throw new InvalidDataException(
                $"Şu kategorilerde {minimumPerCategory}'ten az görüntü var: {string.Join(", ", smallCategories)}");
        }

        return images;
    }

    /// <summary>Bir klasördeki (alt klasörler hariç) görüntü dosyalarını döndürür.</summary>
    public static List<string> GetImageFiles(string folder)
    {
        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException($"Klasör bulunamadı:\n{folder}");
        }

        return Directory.GetFiles(folder).Where(IsImageFile).OrderBy(f => f).ToList();
    }
}
