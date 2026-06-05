using System;
using System.Collections.Generic;
using System.Linq;

namespace Multimedia_Project
{
    /// <summary>
    /// Base class for audio compression algorithms
    /// </summary>
    public abstract class AudioCompressionAlgorithm
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }

        public abstract byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels);
        public abstract byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels);
    }

    /// <summary>
    /// Nonlinear Quantization -  ﬂ„Ì„ €Ì— ŒÿÌ
    /// </summary>
    public class NonlinearQuantization : AudioCompressionAlgorithm
    {
        public NonlinearQuantization()
        {
            Name = "Nonlinear Quantization";
            Description = " ﬂ„Ì„ €Ì— ŒÿÌ - Ìﬁ·· ⁄œœ „” ÊÌ«  «·ﬂ„Ì…";
        }

        public override byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels)
        {
            if (audioData == null || audioData.Length == 0)
                throw new ArgumentException("Audio data cannot be empty");

            int quantizationLevels = Math.Max(2, bitRate / channels);
            List<byte> compressedData = new List<byte>();

            // „⁄«·Ã… «·»Ì«‰«  «·’Ê Ì…
            for (int i = 0; i < audioData.Length; i += 2)
            {
                if (i + 1 < audioData.Length)
                {
                    short sample = BitConverter.ToInt16(audioData, i);

                    //  ÿ»Ìﬁ  ﬂ„Ì„ €Ì— ŒÿÌ (?-law)
                    double normalized = sample / 32768.0;
                    double mu = 255.0;
                    double compressed = Math.Sign(normalized) * Math.Log(1 + mu * Math.Abs(normalized)) / Math.Log(1 + mu);

                    byte quantized = (byte)(Math.Abs(compressed) * 127);
                    if (normalized < 0) quantized |= 0x80;

                    compressedData.Add(quantized);
                }
            }

            return compressedData.ToArray();
        }

        public override byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            List<byte> decompressedData = new List<byte>();
            double mu = 255.0;

            foreach (byte b in compressedData)
            {
                bool isNegative = (b & 0x80) != 0;
                byte magnitude = (byte)(b & 0x7F);
                double normalized = magnitude / 127.0;

                double decompressed = Math.Sign(isNegative ? -1 : 1) * 
                    (1.0 / mu) * (Math.Pow(1 + mu, normalized) - 1);

                short sample = (short)(decompressed * 32768);
                byte[] sampleBytes = BitConverter.GetBytes(sample);

                decompressedData.AddRange(sampleBytes);
            }

            return decompressedData.ToArray();
        }
    }

    /// <summary>
    /// Differential Pulse Code Modulation (DPCM)
    /// </summary>
    public class DifferentialPulseCodeModulation : AudioCompressionAlgorithm
    {
        public DifferentialPulseCodeModulation()
        {
            Name = "Differential Pulse Code Modulation";
            Description = "DPCM -  —„Ì“ «·›—Êﬁ«  »œ·« „‰ «·ﬁÌ„ «·„ÿ·ﬁ…";
        }

        public override byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels)
        {
            if (audioData == null || audioData.Length == 0)
                throw new ArgumentException("Audio data cannot be empty");

            List<byte> compressedData = new List<byte>();
            short previousSample = 0;

            for (int i = 0; i < audioData.Length; i += 2)
            {
                if (i + 1 < audioData.Length)
                {
                    short currentSample = BitConverter.ToInt16(audioData, i);
                    short delta = (short)(currentSample - previousSample);

                    //  ÕÊÌ· «·›—ﬁ ≈·Ï ﬁÌ„… „÷€Êÿ… (4 » )
                    byte compressed = (byte)((delta >> 8) & 0x0F);
                    compressedData.Add(compressed);

                    previousSample = currentSample;
                }
            }

            return compressedData.ToArray();
        }

        public override byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            List<byte> decompressedData = new List<byte>();
            short previousSample = 0;

            foreach (byte b in compressedData)
            {
                short delta = (short)((b & 0x0F) << 8);
                short currentSample = (short)(previousSample + delta);

                byte[] sampleBytes = BitConverter.GetBytes(currentSample);
                decompressedData.AddRange(sampleBytes);

                previousSample = currentSample;
            }

            return decompressedData.ToArray();
        }
    }

    /// <summary>
    /// Predictive Differential Coding
    /// </summary>
    public class PredictiveDifferentialCoding : AudioCompressionAlgorithm
    {
        public PredictiveDifferentialCoding()
        {
            Name = "Predictive Differential Coding";
            Description = "«· ‰»ƒ «·›—ﬁÌ -  Êﬁ⁄ «·⁄Ì‰… «· «·Ì… »‰«¡ ⁄·Ï «·”«»ﬁ…";
        }

        public override byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels)
        {
            if (audioData == null || audioData.Length == 0)
                throw new ArgumentException("Audio data cannot be empty");

            List<byte> compressedData = new List<byte>();
            short previousSample = 0;
            short predictedSample = 0;

            for (int i = 0; i < audioData.Length; i += 2)
            {
                if (i + 1 < audioData.Length)
                {
                    short currentSample = BitConverter.ToInt16(audioData, i);
                    short error = (short)(currentSample - predictedSample);

                    //  Œ“Ì‰ «·Œÿ√ »‘ﬂ· „÷€Êÿ
                    byte compressed = (byte)((error >> 8) & 0xFF);
                    compressedData.Add(compressed);

                    //  ÕœÌÀ «· ‰»ƒ
                    predictedSample = (short)(previousSample + (error >> 1));
                    previousSample = currentSample;
                }
            }

            return compressedData.ToArray();
        }

        public override byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            List<byte> decompressedData = new List<byte>();
            short previousSample = 0;
            short predictedSample = 0;

            foreach (byte b in compressedData)
            {
                short error = (short)(b << 8);
                short currentSample = (short)(predictedSample + error);

                byte[] sampleBytes = BitConverter.GetBytes(currentSample);
                decompressedData.AddRange(sampleBytes);

                predictedSample = (short)(previousSample + (error >> 1));
                previousSample = currentSample;
            }

            return decompressedData.ToArray();
        }
    }

    /// <summary>
    /// Delta Modulation
    /// </summary>
    public class DeltaModulation : AudioCompressionAlgorithm
    {
        public DeltaModulation()
        {
            Name = "Delta Modulation";
            Description = " ⁄œÌ· «·œ· « -  Œ“Ì‰ « Ã«Â «· €ÌÌ— ›ﬁÿ (»  Ê«Õœ)";
        }

        public override byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels)
        {
            if (audioData == null || audioData.Length == 0)
                throw new ArgumentException("Audio data cannot be empty");

            List<byte> compressedData = new List<byte>();
            short previousSample = 0;
            byte currentByte = 0;
            int bitPosition = 0;

            for (int i = 0; i < audioData.Length; i += 2)
            {
                if (i + 1 < audioData.Length)
                {
                    short currentSample = BitConverter.ToInt16(audioData, i);

                    //  ÕœÌœ « Ã«Â «· €ÌÌ—
                    byte bit = (byte)((currentSample > previousSample) ? 1 : 0);

                    currentByte |= (byte)(bit << bitPosition);
                    bitPosition++;

                    if (bitPosition == 8)
                    {
                        compressedData.Add(currentByte);
                        currentByte = 0;
                        bitPosition = 0;
                    }

                    previousSample = currentSample;
                }
            }

            if (bitPosition > 0)
                compressedData.Add(currentByte);

            return compressedData.ToArray();
        }

        public override byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            List<byte> decompressedData = new List<byte>();
            short previousSample = 0;
            short stepSize = 100;

            foreach (byte b in compressedData)
            {
                for (int bitPosition = 0; bitPosition < 8; bitPosition++)
                {
                    byte bit = (byte)((b >> bitPosition) & 1);
                    short currentSample = (short)(previousSample + (bit == 1 ? stepSize : -stepSize));

                    byte[] sampleBytes = BitConverter.GetBytes(currentSample);
                    decompressedData.AddRange(sampleBytes);

                    previousSample = currentSample;
                }
            }

            return decompressedData.ToArray();
        }
    }

    /// <summary>
    /// Adaptive Delta Modulation
    /// </summary>
    public class AdaptiveDeltaModulation : AudioCompressionAlgorithm
    {
        public AdaptiveDeltaModulation()
        {
            Name = "Adaptive Delta Modulation";
            Description = " ⁄œÌ· «·œ· « «· ﬂÌ›Ì - ÕÃ„ «·ŒÿÊ… Ì ﬂÌ› „⁄ «· €ÌÌ—";
        }

        public override byte[] Compress(byte[] audioData, int sampleRate, int bitRate, int channels)
        {
            if (audioData == null || audioData.Length == 0)
                throw new ArgumentException("Audio data cannot be empty");

            List<byte> compressedData = new List<byte>();
            short previousSample = 0;
            double stepSize = 100.0;
            byte currentByte = 0;
            int bitPosition = 0;

            for (int i = 0; i < audioData.Length; i += 2)
            {
                if (i + 1 < audioData.Length)
                {
                    short currentSample = BitConverter.ToInt16(audioData, i);

                    //  ÕœÌœ « Ã«Â «· €ÌÌ—
                    byte bit = (byte)((currentSample > previousSample) ? 1 : 0);

                    currentByte |= (byte)(bit << bitPosition);
                    bitPosition++;

                    if (bitPosition == 8)
                    {
                        compressedData.Add(currentByte);
                        currentByte = 0;
                        bitPosition = 0;
                    }

                    //  ﬂÌ› ÕÃ„ «·ŒÿÊ…
                    stepSize *= 1.5;
                    if (stepSize > 1000) stepSize = 1000;

                    previousSample = currentSample;
                }
            }

            if (bitPosition > 0)
                compressedData.Add(currentByte);

            return compressedData.ToArray();
        }

        public override byte[] Decompress(byte[] compressedData, int sampleRate, int bitRate, int channels)
        {
            if (compressedData == null || compressedData.Length == 0)
                throw new ArgumentException("Compressed data cannot be empty");

            List<byte> decompressedData = new List<byte>();
            short previousSample = 0;
            double stepSize = 100.0;

            foreach (byte b in compressedData)
            {
                for (int bitPosition = 0; bitPosition < 8; bitPosition++)
                {
                    byte bit = (byte)((b >> bitPosition) & 1);
                    short currentSample = (short)(previousSample + (bit == 1 ? stepSize : -stepSize));

                    byte[] sampleBytes = BitConverter.GetBytes(currentSample);
                    decompressedData.AddRange(sampleBytes);

                    previousSample = currentSample;

                    //  ﬂÌ› ÕÃ„ «·ŒÿÊ…
                    stepSize *= 1.5;
                    if (stepSize > 1000) stepSize = 1000;
                }
            }

            return decompressedData.ToArray();
        }
    }
}
