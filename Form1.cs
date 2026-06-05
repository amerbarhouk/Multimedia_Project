using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;

namespace Multimedia_Project
{
    public partial class Form1 : Form
    {
        // Audio Playback
        private IWavePlayer wavePlayer;
        private AudioFileReader audioFileReader;
        private System.Windows.Forms.Timer playbackTimer;

        // Audio Data
        private AudioInfo currentAudioInfo;
        private byte[] currentAudioData;
        private AudioProcessor audioProcessor;
        private List<CompressionAlgorithm> algorithms;

        // Compression
        private CompressionResult lastCompressionResult;
        private CancellationTokenSource cancellationTokenSource;

        private string currentFilePath = "";
        private bool isPlaying = false;

        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            wavePlayer = new WaveOutEvent();
            audioProcessor = new AudioProcessor();

            // Initialize playback timer
            playbackTimer = new System.Windows.Forms.Timer();
            playbackTimer.Interval = 100;
            playbackTimer.Tick += PlaybackTimer_Tick;

            // Initialize algorithms
            algorithms = new List<CompressionAlgorithm>
            {
                new FLACAlgorithm(),
                new MP3Algorithm(),
                new AACAlgorithm()
            };

            // Populate algorithm combo box
            this.cmbAlgorithm.Items.Clear();
            foreach (var algo in algorithms)
            {
                this.cmbAlgorithm.Items.Add(algo.Name);
            }
            this.cmbAlgorithm.SelectedIndex = 0;

            // Configure drag & drop
            this.AllowDrop = true;
            this.DragEnter += Form1_DragEnter;
            this.DragDrop += Form1_DragDrop;
            this.txtFilePath.AllowDrop = true;
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (isPlaying && audioFileReader != null && wavePlayer.PlaybackState == PlaybackState.Playing)
            {
                double currentPosition = audioFileReader.CurrentTime.TotalSeconds;
                double totalDuration = audioFileReader.TotalTime.TotalSeconds;

                if (totalDuration > 0)
                {
                    int progressPercentage = (int)((currentPosition / totalDuration) * 100);
                    this.progressBarPreview.Value = Math.Min(100, progressPercentage);

                    string timeDisplay = $"{audioFileReader.CurrentTime:mm\\:ss} / {audioFileReader.TotalTime:mm\\:ss}";
                    this.lblProgress.Text = timeDisplay;
                }
            }
            else if (isPlaying && wavePlayer.PlaybackState != PlaybackState.Playing)
            {
                playbackTimer.Stop();
                isPlaying = false;
                this.progressBarPreview.Value = 100;
                this.lblProgress.Text = "انتهى التشغيل";
                this.btnPlayPreview.Enabled = true;
            }
        }

        // File Selection and Info
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات صوتية (*.wav;*.mp3)|*.wav;*.mp3|جميع الملفات (*.*)|*.*";
                ofd.Title = "اختر ملف صوتي";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadAudioFile(ofd.FileName);
                }
            }
        }

        private void TxtFilePath_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void TxtFilePath_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                LoadAudioFile(files[0]);
            }
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                LoadAudioFile(files[0]);
            }
        }

        private void LoadAudioFile(string filePath)
        {
            try
            {
                currentAudioInfo = audioProcessor.ReadAudioFile(filePath);
                currentAudioData = audioProcessor.ReadAudioData(filePath);
                currentFilePath = filePath;
                this.txtFilePath.Text = filePath;
                this.txtFileInfo.Text = currentAudioInfo.ToString();

                decimal sampleRateValue = Math.Max(8000, Math.Min(192000, currentAudioInfo.SampleRate));
                this.numSampleRate.Value = sampleRateValue;

                this.progressBarPreview.Value = 0;
                this.lblProgress.Text = "جاهز للتشغيل";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في قراءة الملف:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Preview
        private void BtnPlayPreview_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("الرجاء اختيار ملف صوتي أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (wavePlayer.PlaybackState == PlaybackState.Playing)
                {
                    wavePlayer.Stop();
                    playbackTimer.Stop();
                    isPlaying = false;
                    this.btnPlayPreview.Enabled = true;
                    this.lblProgress.Text = "متوقف";
                    return;
                }

                audioFileReader = new AudioFileReader(currentFilePath);
                wavePlayer.Init(audioFileReader);
                wavePlayer.Play();

                isPlaying = true;
                this.btnPlayPreview.Enabled = false;
                this.progressBarPreview.Value = 0;
                
                playbackTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التشغيل:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStopPreview_Click(object sender, EventArgs e)
        {
            try
            {
                if (isPlaying)
                {
                    wavePlayer.Stop();
                    playbackTimer.Stop();
                    isPlaying = false;
                    this.btnPlayPreview.Enabled = true;
                    this.progressBarPreview.Value = 0;
                    this.lblProgress.Text = "متوقف";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Algorithm Selection
        private void CmbAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = this.cmbAlgorithm.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < algorithms.Count)
            {
                var selectedAlgorithm = algorithms[selectedIndex];
                MessageBox.Show($"تم اختيار: {selectedAlgorithm.Name}\n\n{selectedAlgorithm.Description}", "معلومات الخوارزمية");
            }
        }

        // Compression
        private void BtnCompress_Click(object sender, EventArgs e)
        {
            if (currentAudioData == null)
            {
                MessageBox.Show("الرجاء اختيار ملف صوتي أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.btnCompress.Enabled = false;
                this.btnCancel.Enabled = true;
                cancellationTokenSource = new CancellationTokenSource();

                var settings = new CompressionSettings
                {
                    Algorithm = algorithms[this.cmbAlgorithm.SelectedIndex],
                    SampleRate = (int)this.numSampleRate.Value,
                    BitRate = (int)this.numBitRate.Value,
                    QuantizationLevels = (int)this.numQuantization.Value,
                    Channels = currentAudioInfo.Channels
                };

                Task.Run(() => CompressAudioAsync(settings), cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الضغط:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.btnCompress.Enabled = true;
                this.btnCancel.Enabled = false;
            }
        }

        private void CompressAudioAsync(CompressionSettings settings)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();

                UpdateProgress("جاري الضغط...", 0);

                byte[] compressedData = settings.Algorithm.Compress(currentAudioData,
                    settings.SampleRate, settings.BitRate, settings.Channels);

                stopwatch.Stop();

                lastCompressionResult = new CompressionResult
                {
                    Success = true,
                    CompressedData = compressedData,
                    OriginalSize = currentAudioData.Length,
                    CompressedSize = compressedData.Length,
                    CompressionRatio = (double)compressedData.Length / currentAudioData.Length,
                    ProcessingTime = stopwatch.Elapsed,
                    ProcessingSpeed = (currentAudioData.Length / 1024.0 / 1024.0) / stopwatch.Elapsed.TotalSeconds
                };

                UpdateProgress("اكتمل الضغط بنجاح!", 100);
                DisplayCompressionResults();
                DrawCompressionChart();

                this.Invoke(new Action(() =>
                {
                    this.btnCompress.Enabled = true;
                    this.btnCancel.Enabled = false;
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show($"خطأ في عملية الضغط:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdateProgress("فشلت عملية الضغط", 0);
                    this.btnCompress.Enabled = true;
                    this.btnCancel.Enabled = false;
                }));
            }
        }

        private void UpdateProgress(string message, int percentage)
        {
            if (this.lblProgress.InvokeRequired)
            {
                this.lblProgress.Invoke(new Action(() =>
                {
                    this.lblProgress.Text = message;
                }));
            }
            else
            {
                this.lblProgress.Text = message;
            }

            if (this.progressBarCompression.InvokeRequired)
            {
                this.progressBarCompression.Invoke(new Action(() =>
                {
                    this.progressBarCompression.Value = Math.Min(100, percentage);
                }));
            }
            else
            {
                this.progressBarCompression.Value = Math.Min(100, percentage);
            }
        }

        private void DisplayCompressionResults()
        {
            if (lastCompressionResult != null)
            {
                this.Invoke(new Action(() =>
                {
                    this.txtResults.Text = lastCompressionResult.GetReport();
                }));
            }
        }

        private void DrawCompressionChart()
        {
            if (lastCompressionResult == null) return;

            this.Invoke(new Action(() =>
            {
                Bitmap bitmap = new Bitmap(this.chartCompressionRatio.Width, this.chartCompressionRatio.Height);
                Graphics g = Graphics.FromImage(bitmap);

                try
                {
                    g.Clear(Color.White);

                    float originalHeight = (float)lastCompressionResult.OriginalSize / lastCompressionResult.OriginalSize * 150;
                    float compressedHeight = (float)lastCompressionResult.CompressedSize / lastCompressionResult.OriginalSize * 150;

                    g.FillRectangle(Brushes.Blue, 20, 200 - originalHeight, 40, originalHeight);
                    g.FillRectangle(Brushes.Green, 80, 200 - compressedHeight, 40, compressedHeight);

                    g.DrawString("قبل", SystemFonts.DefaultFont, Brushes.Black, 20, 210);
                    g.DrawString("بعد", SystemFonts.DefaultFont, Brushes.Black, 80, 210);

                    string ratio = $"{(1 - lastCompressionResult.CompressionRatio):P0}";
                    g.DrawString($"نسبة الضغط: {ratio}", SystemFonts.DefaultFont, Brushes.Red, 10, 10);
                }
                finally
                {
                    g.Dispose();
                }

                this.chartCompressionRatio.Image = bitmap;
            }));
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            cancellationTokenSource?.Cancel();
            this.btnCompress.Enabled = true;
            this.btnCancel.Enabled = false;
            UpdateProgress("تم إلغاء العملية", 0);
        }

        // Save Compressed File
        private void BtnSaveCompressed_Click(object sender, EventArgs e)
        {
            if (lastCompressionResult == null)
            {
                MessageBox.Show("لا توجد بيانات مضغوطة للحفظ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedAlgorithm = algorithms[this.cmbAlgorithm.SelectedIndex];
                string fileExtension = selectedAlgorithm.FileExtension;
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(currentAudioInfo.FilePath);

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = $"ملفات {selectedAlgorithm.Name} (*{fileExtension})|*{fileExtension}|جميع الملفات (*.*)|*.*";
                    sfd.FileName = fileNameWithoutExt + "_compressed" + fileExtension;
                    sfd.DefaultExt = fileExtension;

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sfd.FileName, lastCompressionResult.CompressedData);

                        long savedFileSize = new FileInfo(sfd.FileName).Length;
                        MessageBox.Show(
                            $"تم حفظ الملف بنجاح!\n\n" +
                            $"اسم الملف: {Path.GetFileName(sfd.FileName)}\n" +
                            $"الصيغة: {selectedAlgorithm.Name}\n" +
                            $"حجم الملف: {savedFileSize / 1024.0:F2} KB\n" +
                            $"نسبة الضغط: {(1 - lastCompressionResult.CompressionRatio):P2}",
                            "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (MessageBox.Show("هل تريد تشغيل الملف المضغوط الآن؟", "تشغيل الملف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            PlayCompressedFile(sfd.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الملف:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PlayCompressedFile(string filePath)
        {
            try
            {
                if (wavePlayer.PlaybackState == PlaybackState.Playing)
                {
                    wavePlayer.Stop();
                }

                audioFileReader = new AudioFileReader(filePath);
                wavePlayer.Init(audioFileReader);
                wavePlayer.Play();

                isPlaying = true;
                this.lblProgress.Text = "جاري تشغيل الملف المضغوط...";
                this.btnPlayPreview.Enabled = false;
                this.progressBarPreview.Value = 0;
                playbackTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تشغيل الملف المضغوط:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Reset
        private void BtnReset_Click(object sender, EventArgs e)
        {
            playbackTimer.Stop();
            wavePlayer.Stop();
            isPlaying = false;

            this.txtFilePath.Clear();
            this.txtFileInfo.Clear();
            this.txtResults.Clear();
            this.progressBarCompression.Value = 0;
            this.progressBarPreview.Value = 0;
            this.lblProgress.Text = "جاهز";
            this.btnPlayPreview.Enabled = true;
            this.chartCompressionRatio.Image = null;
            currentAudioInfo = null;
            currentAudioData = null;
            lastCompressionResult = null;
            this.numSampleRate.Value = 44100;
            this.numBitRate.Value = 128;
            this.numQuantization.Value = 256;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            playbackTimer?.Dispose();
            wavePlayer?.Stop();
            wavePlayer?.Dispose();
            audioFileReader?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

