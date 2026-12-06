using System.Globalization;
using System.Text;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Tahmin sonuçlarını CSV dosyasına kaydeder (Excel ile açılabilir).
/// </summary>
public static class ResultExporter
{
    public static void SaveToCsv(IEnumerable<PredictionResult> results, string filePath)
    {
        var lines = new List<string> { "Dosya;Tahmin;Guven;Tum Skorlar;Tarih" };
        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        foreach (PredictionResult result in results)
        {
            string allScores = string.Join(" | ", result.AllScores.Select(s =>
                $"{s.Label}={s.Score.ToString("F4", CultureInfo.InvariantCulture)}"));

            lines.Add(string.Join(";",
                Escape(result.FileName),
                Escape(result.PredictedLabel),
                result.Confidence.ToString("F4", CultureInfo.InvariantCulture),
                Escape(allScores),
                date));
        }

        // UTF-8 BOM ile yaz: Excel Türkçe karakterleri doğru gösterir
        File.WriteAllLines(filePath, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string value)
    {
        if (value.Contains(';') || value.Contains('"'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}
