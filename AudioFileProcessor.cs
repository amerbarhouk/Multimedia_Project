using System;
using System.IO;
using System.Linq;

namespace Multimedia_Project
{
    /// <summary>
    /// Audio file information
    /// </summary>
    public class AudioFileInfo
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long FileSizeBytes { get; set; }
        public int SampleRate { get; set; }
        public int BitDepth { get; set; }
        public int Channels { get; set; }
        public TimeSpan Duration { get; set; }
        public string EncodingType { get; set; }

        public override string ToString()
        {
            return $"File: {FileName}\nSize: {FileSizeBytes} bytes\nSample Rate: {SampleRate} Hz\n" +
                   $"Bit Depth: {BitDepth} bit\nChannels: {Channels}\nDuration: {Duration:hh\\:mm\\:ss}\n" +
                   $"Encoding: {EncodingType}";
        }
    }

    /// <summary>
    /// Compression settings
    /// </summary>
   
    /// <summary>
    /// Compression result statistics
    /// </summary>
   
    /// <summary>
    /// Audio file processor - handles reading, writing, and compression
    /// </summary>
    public class AudioFileProcessor
    {
        /// <summary>
        /// Read audio file and extract information
        /// </summary>
        public AudioFileInfo ReadAudioFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            FileInfo fileInfo = new FileInfo(filePath);
            AudioFileInfo audioInfo = new AudioFileInfo
            {
                FilePath = filePath,
                FileName = fileInfo.Name,
                FileSizeBytes = fileInfo.Length
            };

            // Try to read WAV file header
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        // Read RIFF header
                        string riff = new string(br.ReadChars(4));
                        if (riff != "RIFF")
                        {
                            audioInfo.EncodingType = "Unknown";
                            audioInfo.SampleRate = 44100;
                            audioInfo.BitDepth = 16;
                            audioInfo.Channels = 2;
                            audioInfo.Duration = TimeSpan.FromSeconds(fileInfo.Length / (44100.0 * 2 * 2));
                            return audioInfo;
                        }

                        int fileSize = br.ReadInt32();
                        string wave = new string(br.ReadChars(4));

                        // Find fmt chunk
                        while (br.BaseStream.Position < br.BaseStream.Length)
                        {
                            string chunkId = new string(br.ReadChars(4));
                            int chunkSize = br.ReadInt32();

                            if (chunkId == "fmt ")
                            {
                                short audioFormat = br.ReadInt16();
                                short numChannels = br.ReadInt16();
                                int sampleRate = br.ReadInt32();
                                int byteRate = br.ReadInt32();
                                short blockAlign = br.ReadInt16();
                                short bitsPerSample = br.ReadInt16();

                                audioInfo.Channels = numChannels;
                                audioInfo.SampleRate = sampleRate;
                                audioInfo.BitDepth = bitsPerSample;
                                audioInfo.EncodingType = GetAudioFormatName(audioFormat);

                                // Calculate duration
                                long dataSize = fileInfo.Length - 44; // Approximate
                                double durationSeconds = dataSize / (double)byteRate;
                                audioInfo.Duration = TimeSpan.FromSeconds(durationSeconds);

                                break;
                            }
                            else
                            {
                                br.BaseStream.Seek(chunkSize, SeekOrigin.Current);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Default values if parsing fails
                audioInfo.EncodingType = "Unknown";
                audioInfo.SampleRate = 44100;
                audioInfo.BitDepth = 16;
                audioInfo.Channels = 2;
                audioInfo.Duration = TimeSpan.FromSeconds(fileInfo.Length / (44100.0 * 2 * 2));
            }

            return audioInfo;
        }

        /// <summary>
        /// Read raw audio data from file
        /// </summary>
        public byte[] ReadAudioData(string filePath, int skipBytes = 44)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            byte[] audioData = File.ReadAllBytes(filePath);

            // Skip WAV header (typically 44 bytes)
            if (audioData.Length > skipBytes)
            {
                return audioData.Skip(skipBytes).ToArray();
            }

            return audioData;
        }

        /// <summary>
        /// Write compressed audio file
        /// </summary>
        public void WriteCompressedFile(string outputPath, byte[] compressedData, AudioFileInfo originalInfo, CompressionSettings settings)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            // Create a simple header with metadata
            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    // Custom header
                    bw.Write("CAUD".ToCharArray()); // Custom audio format identifier
                    bw.Write(1); // Version
                    bw.Write(settings.Algorithm.Name);
                    bw.Write(settings.SampleRate);
                    bw.Write(settings.BitRate);
                    bw.Write(settings.Channels);
                    bw.Write(settings.QuantizationLevels);
                    bw.Write(originalInfo.Duration.TotalSeconds);
                    bw.Write(compressedData.Length);
                    bw.Write(compressedData);
                }
            }
        }

        /// <summary>
        /// Get audio format name from format code
        /// </summary>
        private string GetAudioFormatName(short format)
        {
            switch (format)
            {
                case 1:
                    return "PCM";
                case 2:
                    return "ADPCM";
                case 6:
                    return "A-law";
                case 7:
                    return "µ-law";
                default:
                    return $"Format {format}";
            }
        }
    }
}
