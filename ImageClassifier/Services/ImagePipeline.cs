using Microsoft.ML;

namespace ImageClassifier.Services;

/// <summary>
/// Görüntüyü modele vermeden önce yapılan ön işleme adımları.
/// Hem eğitimde hem de tahminde aynı adımlar kullanılır.
/// </summary>
public static class ImagePipeline
{
    // MobileNetV2 modelinin beklediği giriş boyutu ve sütun adları (ONNX dosyasındaki adlar)
    public const int ImageSize = 224;
    public const string OnnxInputColumn = "data";
    public const string OnnxOutputColumn = "mobilenetv20_output_flatten0_reshape0";

    /// <summary>
    /// Görüntüyü dosyadan yükler, 224x224 boyutuna getirir, piksel değerlerini normalleştirir
    /// ve önceden eğitilmiş MobileNetV2 modelinden geçirerek "Features" (özellik vektörü) üretir.
    /// </summary>
    public static IEstimator<ITransformer> CreateFeatureExtractor(MLContext mlContext, string onnxModelPath)
    {
        // ImageNet normalleştirmesine yakın değerler: (piksel - 117) / 57  →  yaklaşık [-2, +2] aralığı
        const float offset = 117f;
        const float scale = 1f / 57f;

        return mlContext.Transforms.LoadImages(outputColumnName: "Image", imageFolder: "", inputColumnName: "ImagePath")
            .Append(mlContext.Transforms.ResizeImages(outputColumnName: "Image", imageWidth: ImageSize, imageHeight: ImageSize,
                inputColumnName: "Image"))
            .Append(mlContext.Transforms.ExtractPixels(outputColumnName: OnnxInputColumn, inputColumnName: "Image",
                interleavePixelColors: false, offsetImage: offset, scaleImage: scale))
            .Append(mlContext.Transforms.ApplyOnnxModel(outputColumnName: OnnxOutputColumn,
                inputColumnName: OnnxInputColumn, modelFile: onnxModelPath))
            .Append(mlContext.Transforms.CopyColumns(outputColumnName: "Features", inputColumnName: OnnxOutputColumn));
    }
}
