using System;
using System.IO;
using System.Text;
using NAudio.Wave;

namespace Multimedia_Project
{
    public class AudioInfo
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public int SampleRate { get; set; }
        public int Channels { get; set; }
        public TimeSpan Duration { get; set; }
        public int BitDepth { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"«·„·›: {FileName}");
            sb.AppendLine($"«·ÕÃ„: {FileSize / (1024.0 * 1024.0):F2} MB");
            sb.AppendLine($"«·„”«—: {FilePath}");
            sb.AppendLine($"«·„œ…: {Duration.Minutes:D2}:{Duration.Seconds:D2}");
            sb.AppendLine($"„⁄œ· «·⁄Ì‰« : {SampleRate} Hz");
            sb.AppendLine($"⁄œœ «·ﬁ‰Ê« : {Channels}");
            sb.AppendLine($"⁄„ﬁ «·» : {BitDepth}");
            return sb.ToString();
        }
    }

    public class AudioProcessor
    {
        public AudioInfo ReadAudioFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"«·„·› €Ì— „ÊÃÊœ: {filePath}");

            try
            {
                using (var reader = new AudioFileReader(filePath))
                {
                    var fileInfo = new FileInfo(filePath);
                    return new AudioInfo
                    {
                        FilePath = filePath,
                        FileName = fileInfo.Name,
                        FileSize = fileInfo.Length,
                        SampleRate = reader.WaveFormat.SampleRate,
                        Channels = reader.WaveFormat.Channels,
                        Duration = reader.TotalTime,
                        BitDepth = reader.WaveFormat.BitsPerSample
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Œÿ√ ›Ì ﬁ—«¡… «·„·›: {ex.Message}", ex);
            }
        }

        public byte[] ReadAudioData(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"«·„·› €Ì— „ÊÃÊœ: {filePath}");

            try
            {
                return File.ReadAllBytes(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"Œÿ√ ›Ì ﬁ—«¡… »Ì«‰«  «·„·›: {ex.Message}", ex);
            }
        }

        public void WriteCompressedFile(string filePath, byte[] compressedData)
        {
            try
            {
                File.WriteAllBytes(filePath, compressedData);
            }
            catch (Exception ex)
            {
                throw new Exception($"Œÿ√ ›Ì Õ›Ÿ «·„·›: {ex.Message}", ex);
            }
        }
    }
}