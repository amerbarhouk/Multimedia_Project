namespace Multimedia_Project
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Tab Control
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();

            // Tab 1: File Input and Preview
            this.lblFileInput = new System.Windows.Forms.Label();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.grpFileInfo = new System.Windows.Forms.GroupBox();
            this.txtFileInfo = new System.Windows.Forms.TextBox();
            this.btnPlayPreview = new System.Windows.Forms.Button();
            this.btnStopPreview = new System.Windows.Forms.Button();
            this.progressBarPreview = new System.Windows.Forms.ProgressBar();

            // Tab 2: Compression Settings and Process
            this.grpAlgorithm = new System.Windows.Forms.GroupBox();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.grpSettings = new System.Windows.Forms.GroupBox();
            this.lblSampleRate = new System.Windows.Forms.Label();
            this.numSampleRate = new System.Windows.Forms.NumericUpDown();
            this.lblBitRate = new System.Windows.Forms.Label();
            this.numBitRate = new System.Windows.Forms.NumericUpDown();
            this.lblQuantization = new System.Windows.Forms.Label();
            this.numQuantization = new System.Windows.Forms.NumericUpDown();
            this.btnCompress = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.progressBarCompression = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.chartCompressionRatio = new System.Windows.Forms.PictureBox();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.btnSaveCompressed = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numSampleRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBitRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantization)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCompressionRatio)).BeginInit();
            this.SuspendLayout();

            // ============ Tab Control Setup ============
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular);
            this.tabControl1.ItemSize = new System.Drawing.Size(150, 35);
            this.tabControl1.Padding = new System.Drawing.Point(15, 8);
            this.tabControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl1.RightToLeftLayout = true;
                
            // ============ Tab Page 1: معاينة الملف ============
            this.tabPage1.Text = "🎵 إدخال الملف ومعاينة";
            this.tabPage1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage1.Controls.Add(this.lblFileInput);
            this.tabPage1.Controls.Add(this.txtFilePath);
            this.tabPage1.Controls.Add(this.btnBrowse);
            this.tabPage1.Controls.Add(this.grpFileInfo);
            this.tabPage1.Controls.Add(this.btnPlayPreview);
            this.tabPage1.Controls.Add(this.btnStopPreview);
            this.tabPage1.Controls.Add(this.progressBarPreview);
            this.tabPage1.Padding = new System.Windows.Forms.Padding(15);

            // ============ Tab Page 2: ضغط الملف ============
            this.tabPage2.Text = "📦 ضغط الملف";
            this.tabPage2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage2.Controls.Add(this.grpAlgorithm);
            this.tabPage2.Controls.Add(this.grpSettings);
            this.tabPage2.Controls.Add(this.btnCompress);
            this.tabPage2.Controls.Add(this.btnCancel);
            this.tabPage2.Controls.Add(this.progressBarCompression);
            this.tabPage2.Controls.Add(this.lblProgress);
            this.tabPage2.Controls.Add(this.chartCompressionRatio);
            this.tabPage2.Controls.Add(this.grpResults);
            this.tabPage2.Controls.Add(this.btnSaveCompressed);
            this.tabPage2.Controls.Add(this.btnReset);
            this.tabPage2.Padding = new System.Windows.Forms.Padding(15);

            // ============ Tab 1 Controls ============

            // Label - اختر ملف صوتي
            this.lblFileInput.AutoSize = true;
            this.lblFileInput.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            this.lblFileInput.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblFileInput.Location = new System.Drawing.Point(520, 15);
            this.lblFileInput.Text = "🎶 اختر ملف صوتي:";
            this.lblFileInput.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // TextBox - مسار الملف
            this.txtFilePath.Font = new System.Drawing.Font("Calibri", 10F);
            this.txtFilePath.Location = new System.Drawing.Point(120, 40);
            this.txtFilePath.Size = new System.Drawing.Size(400, 28);
            this.txtFilePath.AllowDrop = true;
            this.txtFilePath.BackColor = System.Drawing.Color.White;
            this.txtFilePath.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilePath.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilePath.DragEnter += new System.Windows.Forms.DragEventHandler(this.TxtFilePath_DragEnter);
            this.txtFilePath.DragDrop += new System.Windows.Forms.DragEventHandler(this.TxtFilePath_DragDrop);

            // Browse Button
            this.btnBrowse.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.Location = new System.Drawing.Point(15, 40);
            this.btnBrowse.Size = new System.Drawing.Size(100, 28);
            this.btnBrowse.Text = "📂 استعراض";
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);

            // File Info Group Box
            this.grpFileInfo.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.grpFileInfo.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.grpFileInfo.Location = new System.Drawing.Point(15, 80);
            this.grpFileInfo.Size = new System.Drawing.Size(505, 200);
            this.grpFileInfo.Text = "📋 معلومات الملف";
            this.grpFileInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpFileInfo.Controls.Add(this.txtFileInfo);

            this.txtFileInfo.Font = new System.Drawing.Font("Calibri", 9F);
            this.txtFileInfo.Location = new System.Drawing.Point(8, 25);
            this.txtFileInfo.Size = new System.Drawing.Size(489, 167);
            this.txtFileInfo.Multiline = true;
            this.txtFileInfo.ReadOnly = true;
            this.txtFileInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFileInfo.BackColor = System.Drawing.Color.White;
            this.txtFileInfo.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.txtFileInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFileInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Play Preview Button
            this.btnPlayPreview.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlayPreview.Location = new System.Drawing.Point(15, 290);
            this.btnPlayPreview.Size = new System.Drawing.Size(120, 35);
            this.btnPlayPreview.Text = "▶ تشغيل";
            this.btnPlayPreview.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnPlayPreview.ForeColor = System.Drawing.Color.White;
            this.btnPlayPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlayPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlayPreview.Click += new System.EventHandler(this.BtnPlayPreview_Click);

            // Stop Preview Button
            this.btnStopPreview.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnStopPreview.Location = new System.Drawing.Point(145, 290);
            this.btnStopPreview.Size = new System.Drawing.Size(120, 35);
            this.btnStopPreview.Text = "⏹ إيقاف";
            this.btnStopPreview.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnStopPreview.ForeColor = System.Drawing.Color.White;
            this.btnStopPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopPreview.Click += new System.EventHandler(this.BtnStopPreview_Click);

            // Progress Bar - Preview
            this.progressBarPreview.Location = new System.Drawing.Point(15, 335);
            this.progressBarPreview.Size = new System.Drawing.Size(505, 25);
            this.progressBarPreview.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarPreview.ForeColor = System.Drawing.Color.FromArgb(76, 175, 80);

            // ============ Tab 2 Controls ============

            // Algorithm Group Box
            this.grpAlgorithm.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.grpAlgorithm.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.grpAlgorithm.Location = new System.Drawing.Point(15, 15);
            this.grpAlgorithm.Size = new System.Drawing.Size(505, 75);
            this.grpAlgorithm.Text = "⚙️ اختر خوارزمية الضغط";
            this.grpAlgorithm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpAlgorithm.Controls.Add(this.cmbAlgorithm);

            this.cmbAlgorithm.Font = new System.Drawing.Font("Calibri", 10F);
            this.cmbAlgorithm.Location = new System.Drawing.Point(8, 30);
            this.cmbAlgorithm.Size = new System.Drawing.Size(489, 28);
            this.cmbAlgorithm.BackColor = System.Drawing.Color.White;
            this.cmbAlgorithm.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbAlgorithm.SelectedIndexChanged += new System.EventHandler(this.CmbAlgorithm_SelectedIndexChanged);

            // Settings Group Box
            this.grpSettings.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.grpSettings.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.grpSettings.Location = new System.Drawing.Point(15, 100);
            this.grpSettings.Size = new System.Drawing.Size(505, 145);
            this.grpSettings.Text = "🔧 إعدادات الضغط";
            this.grpSettings.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSettings.Controls.Add(this.lblSampleRate);
            this.grpSettings.Controls.Add(this.numSampleRate);
            this.grpSettings.Controls.Add(this.lblBitRate);
            this.grpSettings.Controls.Add(this.numBitRate);
            this.grpSettings.Controls.Add(this.lblQuantization);
            this.grpSettings.Controls.Add(this.numQuantization);

            // Sample Rate Label
            this.lblSampleRate.AutoSize = true;
            this.lblSampleRate.Font = new System.Drawing.Font("Calibri", 9F);
            this.lblSampleRate.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblSampleRate.Location = new System.Drawing.Point(330, 25);
            this.lblSampleRate.Text = "معدل أخذ العينات (Hz):";
            this.lblSampleRate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            this.numSampleRate.Font = new System.Drawing.Font("Calibri", 9F);
            this.numSampleRate.Location = new System.Drawing.Point(8, 23);
            this.numSampleRate.Size = new System.Drawing.Size(100, 24);
            this.numSampleRate.Minimum = 8000;
            this.numSampleRate.Maximum = 192000;
            this.numSampleRate.Value = 44100;
            this.numSampleRate.BackColor = System.Drawing.Color.White;
            this.numSampleRate.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.numSampleRate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Bit Rate Label
            this.lblBitRate.AutoSize = true;
            this.lblBitRate.Font = new System.Drawing.Font("Calibri", 9F);
            this.lblBitRate.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblBitRate.Location = new System.Drawing.Point(350, 57);
            this.lblBitRate.Text = "معدل البت (kbps):";
            this.lblBitRate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            this.numBitRate.Font = new System.Drawing.Font("Calibri", 9F);
            this.numBitRate.Location = new System.Drawing.Point(8, 55);
            this.numBitRate.Size = new System.Drawing.Size(100, 24);
            this.numBitRate.Minimum = 8;
            this.numBitRate.Maximum = 320;
            this.numBitRate.Value = 128;
            this.numBitRate.BackColor = System.Drawing.Color.White;
            this.numBitRate.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.numBitRate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Quantization Label
            this.lblQuantization.AutoSize = true;
            this.lblQuantization.Font = new System.Drawing.Font("Calibri", 9F);
            this.lblQuantization.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblQuantization.Location = new System.Drawing.Point(330, 89);
            this.lblQuantization.Text = "مستويات التكميم:";
            this.lblQuantization.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            this.numQuantization.Font = new System.Drawing.Font("Calibri", 9F);
            this.numQuantization.Location = new System.Drawing.Point(8, 87);
            this.numQuantization.Size = new System.Drawing.Size(100, 24);
            this.numQuantization.Minimum = 1;
            this.numQuantization.Maximum = 256;
            this.numQuantization.Value = 256;
            this.numQuantization.BackColor = System.Drawing.Color.White;
            this.numQuantization.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.numQuantization.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Compress Button
            this.btnCompress.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnCompress.Location = new System.Drawing.Point(15, 255);
            this.btnCompress.Size = new System.Drawing.Size(130, 40);
            this.btnCompress.Text = "▶ ابدأ الضغط";
            this.btnCompress.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnCompress.ForeColor = System.Drawing.Color.White;
            this.btnCompress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCompress.Click += new System.EventHandler(this.BtnCompress_Click);

            // Cancel Button
            this.btnCancel.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(155, 255);
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.Text = "⏹ إلغاء";
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Enabled = false;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // Progress Bar - Compression
            this.progressBarCompression.Location = new System.Drawing.Point(15, 305);
            this.progressBarCompression.Size = new System.Drawing.Size(505, 25);
            this.progressBarCompression.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBarCompression.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);

            // Progress Label
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblProgress.Location = new System.Drawing.Point(15, 340);
            this.lblProgress.Text = "جاهز";
            this.lblProgress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Chart - Compression Ratio
            this.chartCompressionRatio.Location = new System.Drawing.Point(15, 370);
            this.chartCompressionRatio.Size = new System.Drawing.Size(240, 150);
            this.chartCompressionRatio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chartCompressionRatio.BackColor = System.Drawing.Color.White;

            // Results Group Box
            this.grpResults.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.grpResults.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.grpResults.Location = new System.Drawing.Point(280, 370);
            this.grpResults.Size = new System.Drawing.Size(240, 150);
            this.grpResults.Text = "📊 تقرير النتائج";
            this.grpResults.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpResults.Controls.Add(this.txtResults);

            this.txtResults.Font = new System.Drawing.Font("Calibri", 8F);
            this.txtResults.Location = new System.Drawing.Point(8, 25);
            this.txtResults.Size = new System.Drawing.Size(224, 117);
            this.txtResults.Multiline = true;
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.BackColor = System.Drawing.Color.White;
            this.txtResults.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.txtResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtResults.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Save Button
            this.btnSaveCompressed.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveCompressed.Location = new System.Drawing.Point(15, 535);
            this.btnSaveCompressed.Size = new System.Drawing.Size(140, 35);
            this.btnSaveCompressed.Text = "💾 حفظ الملف";
            this.btnSaveCompressed.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnSaveCompressed.ForeColor = System.Drawing.Color.White;
            this.btnSaveCompressed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCompressed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveCompressed.Click += new System.EventHandler(this.BtnSaveCompressed_Click);

            // Reset Button
            this.btnReset.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.Location = new System.Drawing.Point(380, 535);
            this.btnReset.Size = new System.Drawing.Size(140, 35);
            this.btnReset.Text = "🔄 إعادة ضبط";
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

            // ============ Main Form ============
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl1);
            this.Text = "🎵 تطبيق ضغط الملفات الصوتية | Audio Compression Application";
            this.Font = new System.Drawing.Font("Calibri", 10F);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Icon = System.Drawing.SystemIcons.Application;
            this.MinimumSize = new System.Drawing.Size(800, 500);

            ((System.ComponentModel.ISupportInitialize)(this.numSampleRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBitRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantization)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCompressionRatio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblFileInput;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox grpFileInfo;
        private System.Windows.Forms.TextBox txtFileInfo;
        private System.Windows.Forms.Button btnPlayPreview;
        private System.Windows.Forms.Button btnStopPreview;
        private System.Windows.Forms.ProgressBar progressBarPreview;
        private System.Windows.Forms.GroupBox grpAlgorithm;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.GroupBox grpSettings;
        private System.Windows.Forms.Label lblSampleRate;
        private System.Windows.Forms.NumericUpDown numSampleRate;
        private System.Windows.Forms.Label lblBitRate;
        private System.Windows.Forms.NumericUpDown numBitRate;
        private System.Windows.Forms.Label lblQuantization;
        private System.Windows.Forms.NumericUpDown numQuantization;
        private System.Windows.Forms.Button btnCompress;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ProgressBar progressBarCompression;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.PictureBox chartCompressionRatio;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Button btnSaveCompressed;
        private System.Windows.Forms.Button btnReset;
    }
}

