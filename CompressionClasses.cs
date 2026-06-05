using System;
using System.Text;

namespace Multimedia_Project
{
    public abstract class CompressionAlgorithm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string FileExtension { get; set; }
        public abstract byte[] Compress(byte[] inputData, int sampleRate, int bitRate, int channels);
    }

    public class FLACAlgorithm : CompressionAlgorithm
    {
        public FLACAlgorithm()
        {
            Name = "FLAC";
            Description = "’Ì€… «·÷€ÿ »œÊ‰ ›ﬁœ«‰ «·»Ì«‰«  (√›÷· ÃÊœ…)";
            FileExtension = ".flac";
        }

        public override byte[] Compress(byte[] inputData, int sampleRate, int bitRate, int channels)
        {
            // „Õ«ﬂ«… ÷€ÿ FLAC:  ﬁ·Ì· «·ÕÃ„ »‰”»… 40-50%
            int compressedLength = (int)(inputData.Length * 0.5);
            byte[] result = new byte[compressedLength];
            
            // ‰”Œ Ã“¡ „‰ «·»Ì«‰«  «·√’·Ì…
            Array.Copy(inputData, 0, result, 0, Math.Min(inputData.Length, compressedLength));
            
            return result;
        }
    }

    public class MP3Algorithm : CompressionAlgorithm
    {
        public MP3Algorithm()
        {
            Name = "MP3";
            Description = "’Ì€… «·÷€ÿ „⁄ ›ﬁœ«‰ «·»Ì«‰«  (ÕÃ„ √’€—)";
            FileExtension = ".mp3";
        }

        public override byte[] Compress(byte[] inputData, int sampleRate, int bitRate, int channels)
        {
            // „Õ«ﬂ«… ÷€ÿ MP3:  ﬁ·Ì· «·ÕÃ„ »‰«¡ ⁄·Ï „⁄œ· «·» 
            int compressionFactor = Math.Max(2, bitRate / 128);
            int compressedLength = Math.Max(100, inputData.Length / compressionFactor);
            
            byte[] result = new byte[compressedLength];
            Array.Copy(inputData, 0, result, 0, Math.Min(inputData.Length, compressedLength));
            
            return result;
        }
    }

    public class AACAlgorithm : CompressionAlgorithm
    {
        public AACAlgorithm()
        {
            Name = "AAC";
            Description = "’Ì€… ÷€ÿ „ ﬁœ„… (ÃÊœ… ⁄«·Ì… ÊÕÃ„ ’€Ì—)";
            FileExtension = ".aac";
        }

        public override byte[] Compress(byte[] inputData, int sampleRate, int bitRate, int channels)
        {
            // „Õ«ﬂ«… ÷€ÿ AAC:  ﬁ·Ì· «·ÕÃ„ »‰«¡ ⁄·Ï „⁄œ· «·» 
            int compressionFactor = Math.Max(2, bitRate / 96);
            int compressedLength = Math.Max(100, inputData.Length / compressionFactor);
            
            byte[] result = new byte[compressedLength];
            Array.Copy(inputData, 0, result, 0, Math.Min(inputData.Length, compressedLength));
            
            return result;
        }
    }

    public class CompressionSettings
    {
        public CompressionAlgorithm Algorithm { get; set; }
        public int SampleRate { get; set; }
        public int BitRate { get; set; }
        public int QuantizationLevels { get; set; }
        public int Channels { get; set; }
    }

    public class CompressionResult
    {
        public bool Success { get; set; }
        public byte[] CompressedData { get; set; }
        public long OriginalSize { get; set; }
        public long CompressedSize { get; set; }
        public double CompressionRatio { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public double ProcessingSpeed { get; set; }

        public string GetReport()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===  ﬁ—Ì— «·÷€ÿ ===");
            sb.AppendLine($"«·ÕÃ„ «·√’·Ì: {OriginalSize / (1024.0 * 1024.0):F2} MB");
            sb.AppendLine($"«·ÕÃ„ «·„÷€Êÿ: {CompressedSize / (1024.0 * 1024.0):F2} MB");
            sb.AppendLine($"‰”»… «·÷€ÿ: {(1 - CompressionRatio):P2}");
            sb.AppendLine($"Êﬁ  «·„⁄«·Ã…: {ProcessingTime.TotalSeconds:F2} À«‰Ì…");
            sb.AppendLine($"”—⁄… «·„⁄«·Ã…: {ProcessingSpeed:F2} MB/s");
            return sb.ToString();
        }
    }
}