namespace ImageClassifier.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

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
        this.grpImage = new System.Windows.Forms.GroupBox();
        this.picImage = new System.Windows.Forms.PictureBox();
        this.lblFileName = new System.Windows.Forms.Label();
        this.grpModel = new System.Windows.Forms.GroupBox();
        this.lblModelStatus = new System.Windows.Forms.Label();
        this.btnLoadModel = new System.Windows.Forms.Button();
        this.btnTrain = new System.Windows.Forms.Button();
        this.grpPrediction = new System.Windows.Forms.GroupBox();
        this.btnSelectImage = new System.Windows.Forms.Button();
        this.lblPredictionTitle = new System.Windows.Forms.Label();
        this.lblPrediction = new System.Windows.Forms.Label();
        this.lblConfidence = new System.Windows.Forms.Label();
        this.prgConfidence = new System.Windows.Forms.ProgressBar();
        this.lblScoresTitle = new System.Windows.Forms.Label();
        this.lstScores = new System.Windows.Forms.ListView();
        this.colScoreLabel = new System.Windows.Forms.ColumnHeader();
        this.colScoreValue = new System.Windows.Forms.ColumnHeader();
        this.grpBatch = new System.Windows.Forms.GroupBox();
        this.btnPredictFolder = new System.Windows.Forms.Button();
        this.btnSaveResults = new System.Windows.Forms.Button();
        this.lblBatchInfo = new System.Windows.Forms.Label();
        this.lstResults = new System.Windows.Forms.ListView();
        this.colResultFile = new System.Windows.Forms.ColumnHeader();
        this.colResultLabel = new System.Windows.Forms.ColumnHeader();
        this.colResultConfidence = new System.Windows.Forms.ColumnHeader();
        this.colResultSecond = new System.Windows.Forms.ColumnHeader();
        this.stsMain = new System.Windows.Forms.StatusStrip();
        this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.grpImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
        this.grpModel.SuspendLayout();
        this.grpPrediction.SuspendLayout();
        this.grpBatch.SuspendLayout();
        this.stsMain.SuspendLayout();
        this.SuspendLayout();
        //
        // grpImage
        //
        this.grpImage.Controls.Add(this.picImage);
        this.grpImage.Controls.Add(this.lblFileName);
        this.grpImage.Location = new System.Drawing.Point(12, 12);
        this.grpImage.Name = "grpImage";
        this.grpImage.Size = new System.Drawing.Size(470, 430);
        this.grpImage.TabIndex = 0;
        this.grpImage.TabStop = false;
        this.grpImage.Text = "Seçilen Görüntü (sürükle-bırak da yapabilirsiniz)";
        //
        // picImage
        //
        this.picImage.AllowDrop = true;
        this.picImage.BackColor = System.Drawing.Color.White;
        this.picImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picImage.Location = new System.Drawing.Point(12, 25);
        this.picImage.Name = "picImage";
        this.picImage.Size = new System.Drawing.Size(446, 370);
        this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picImage.TabIndex = 0;
        this.picImage.TabStop = false;
        this.picImage.DragDrop += new System.Windows.Forms.DragEventHandler(this.picImage_DragDrop);
        this.picImage.DragEnter += new System.Windows.Forms.DragEventHandler(this.picImage_DragEnter);
        //
        // lblFileName
        //
        this.lblFileName.AutoEllipsis = true;
        this.lblFileName.Location = new System.Drawing.Point(12, 402);
        this.lblFileName.Name = "lblFileName";
        this.lblFileName.Size = new System.Drawing.Size(446, 20);
        this.lblFileName.TabIndex = 1;
        this.lblFileName.Text = "Henüz görüntü seçilmedi.";
        //
        // grpModel
        //
        this.grpModel.Controls.Add(this.lblModelStatus);
        this.grpModel.Controls.Add(this.btnLoadModel);
        this.grpModel.Controls.Add(this.btnTrain);
        this.grpModel.Location = new System.Drawing.Point(494, 12);
        this.grpModel.Name = "grpModel";
        this.grpModel.Size = new System.Drawing.Size(494, 95);
        this.grpModel.TabIndex = 1;
        this.grpModel.TabStop = false;
        this.grpModel.Text = "Model";
        //
        // lblModelStatus
        //
        this.lblModelStatus.AutoEllipsis = true;
        this.lblModelStatus.Location = new System.Drawing.Point(12, 25);
        this.lblModelStatus.Name = "lblModelStatus";
        this.lblModelStatus.Size = new System.Drawing.Size(470, 20);
        this.lblModelStatus.TabIndex = 0;
        this.lblModelStatus.Text = "Model yüklenmedi.";
        //
        // btnLoadModel
        //
        this.btnLoadModel.Location = new System.Drawing.Point(12, 52);
        this.btnLoadModel.Name = "btnLoadModel";
        this.btnLoadModel.Size = new System.Drawing.Size(150, 30);
        this.btnLoadModel.TabIndex = 1;
        this.btnLoadModel.Text = "Model Yükle...";
        this.btnLoadModel.UseVisualStyleBackColor = true;
        this.btnLoadModel.Click += new System.EventHandler(this.btnLoadModel_Click);
        //
        // btnTrain
        //
        this.btnTrain.Location = new System.Drawing.Point(170, 52);
        this.btnTrain.Name = "btnTrain";
        this.btnTrain.Size = new System.Drawing.Size(150, 30);
        this.btnTrain.TabIndex = 2;
        this.btnTrain.Text = "Modeli Eğit...";
        this.btnTrain.UseVisualStyleBackColor = true;
        this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
        //
        // grpPrediction
        //
        this.grpPrediction.Controls.Add(this.btnSelectImage);
        this.grpPrediction.Controls.Add(this.lblPredictionTitle);
        this.grpPrediction.Controls.Add(this.lblPrediction);
        this.grpPrediction.Controls.Add(this.lblConfidence);
        this.grpPrediction.Controls.Add(this.prgConfidence);
        this.grpPrediction.Controls.Add(this.lblScoresTitle);
        this.grpPrediction.Controls.Add(this.lstScores);
        this.grpPrediction.Location = new System.Drawing.Point(494, 115);
        this.grpPrediction.Name = "grpPrediction";
        this.grpPrediction.Size = new System.Drawing.Size(494, 327);
        this.grpPrediction.TabIndex = 2;
        this.grpPrediction.TabStop = false;
        this.grpPrediction.Text = "Tahmin";
        //
        // btnSelectImage
        //
        this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSelectImage.Location = new System.Drawing.Point(12, 25);
        this.btnSelectImage.Name = "btnSelectImage";
        this.btnSelectImage.Size = new System.Drawing.Size(200, 34);
        this.btnSelectImage.TabIndex = 0;
        this.btnSelectImage.Text = "Görüntü Seç...";
        this.btnSelectImage.UseVisualStyleBackColor = true;
        this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
        //
        // lblPredictionTitle
        //
        this.lblPredictionTitle.AutoSize = true;
        this.lblPredictionTitle.Location = new System.Drawing.Point(12, 74);
        this.lblPredictionTitle.Name = "lblPredictionTitle";
        this.lblPredictionTitle.Size = new System.Drawing.Size(46, 15);
        this.lblPredictionTitle.TabIndex = 1;
        this.lblPredictionTitle.Text = "Tahmin:";
        //
        // lblPrediction
        //
        this.lblPrediction.AutoEllipsis = true;
        this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblPrediction.Location = new System.Drawing.Point(80, 64);
        this.lblPrediction.Name = "lblPrediction";
        this.lblPrediction.Size = new System.Drawing.Size(402, 34);
        this.lblPrediction.TabIndex = 2;
        this.lblPrediction.Text = "-";
        //
        // lblConfidence
        //
        this.lblConfidence.Location = new System.Drawing.Point(12, 102);
        this.lblConfidence.Name = "lblConfidence";
        this.lblConfidence.Size = new System.Drawing.Size(470, 20);
        this.lblConfidence.TabIndex = 3;
        this.lblConfidence.Text = "Güven skoru: -";
        //
        // prgConfidence
        //
        this.prgConfidence.Location = new System.Drawing.Point(12, 125);
        this.prgConfidence.Name = "prgConfidence";
        this.prgConfidence.Size = new System.Drawing.Size(470, 18);
        this.prgConfidence.TabIndex = 4;
        //
        // lblScoresTitle
        //
        this.lblScoresTitle.AutoSize = true;
        this.lblScoresTitle.Location = new System.Drawing.Point(12, 152);
        this.lblScoresTitle.Name = "lblScoresTitle";
        this.lblScoresTitle.Size = new System.Drawing.Size(150, 15);
        this.lblScoresTitle.TabIndex = 5;
        this.lblScoresTitle.Text = "Tüm kategorilerin skorları:";
        //
        // lstScores
        //
        this.lstScores.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colScoreLabel,
            this.colScoreValue});
        this.lstScores.FullRowSelect = true;
        this.lstScores.Location = new System.Drawing.Point(12, 172);
        this.lstScores.Name = "lstScores";
        this.lstScores.Size = new System.Drawing.Size(470, 140);
        this.lstScores.TabIndex = 6;
        this.lstScores.UseCompatibleStateImageBehavior = false;
        this.lstScores.View = System.Windows.Forms.View.Details;
        //
        // colScoreLabel
        //
        this.colScoreLabel.Text = "Kategori";
        this.colScoreLabel.Width = 260;
        //
        // colScoreValue
        //
        this.colScoreValue.Text = "Güven skoru";
        this.colScoreValue.Width = 150;
        //
        // grpBatch
        //
        this.grpBatch.Controls.Add(this.btnPredictFolder);
        this.grpBatch.Controls.Add(this.btnSaveResults);
        this.grpBatch.Controls.Add(this.lblBatchInfo);
        this.grpBatch.Controls.Add(this.lstResults);
        this.grpBatch.Location = new System.Drawing.Point(12, 450);
        this.grpBatch.Name = "grpBatch";
        this.grpBatch.Size = new System.Drawing.Size(976, 180);
        this.grpBatch.TabIndex = 3;
        this.grpBatch.TabStop = false;
        this.grpBatch.Text = "Tahmin Sonuçları (bir satıra tıklayınca görüntü gösterilir)";
        //
        // btnPredictFolder
        //
        this.btnPredictFolder.Location = new System.Drawing.Point(12, 25);
        this.btnPredictFolder.Name = "btnPredictFolder";
        this.btnPredictFolder.Size = new System.Drawing.Size(220, 30);
        this.btnPredictFolder.TabIndex = 0;
        this.btnPredictFolder.Text = "Klasörü Toplu Tahmin Et...";
        this.btnPredictFolder.UseVisualStyleBackColor = true;
        this.btnPredictFolder.Click += new System.EventHandler(this.btnPredictFolder_Click);
        //
        // btnSaveResults
        //
        this.btnSaveResults.Location = new System.Drawing.Point(240, 25);
        this.btnSaveResults.Name = "btnSaveResults";
        this.btnSaveResults.Size = new System.Drawing.Size(220, 30);
        this.btnSaveResults.TabIndex = 1;
        this.btnSaveResults.Text = "Sonuçları Kaydet (CSV)...";
        this.btnSaveResults.UseVisualStyleBackColor = true;
        this.btnSaveResults.Click += new System.EventHandler(this.btnSaveResults_Click);
        //
        // lblBatchInfo
        //
        this.lblBatchInfo.AutoEllipsis = true;
        this.lblBatchInfo.Location = new System.Drawing.Point(470, 31);
        this.lblBatchInfo.Name = "lblBatchInfo";
        this.lblBatchInfo.Size = new System.Drawing.Size(494, 20);
        this.lblBatchInfo.TabIndex = 2;
        this.lblBatchInfo.Text = "Henüz tahmin yapılmadı.";
        //
        // lstResults
        //
        this.lstResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colResultFile,
            this.colResultLabel,
            this.colResultConfidence,
            this.colResultSecond});
        this.lstResults.FullRowSelect = true;
        this.lstResults.GridLines = true;
        this.lstResults.Location = new System.Drawing.Point(12, 62);
        this.lstResults.MultiSelect = false;
        this.lstResults.Name = "lstResults";
        this.lstResults.Size = new System.Drawing.Size(952, 108);
        this.lstResults.TabIndex = 3;
        this.lstResults.UseCompatibleStateImageBehavior = false;
        this.lstResults.View = System.Windows.Forms.View.Details;
        this.lstResults.SelectedIndexChanged += new System.EventHandler(this.lstResults_SelectedIndexChanged);
        //
        // colResultFile
        //
        this.colResultFile.Text = "Dosya";
        this.colResultFile.Width = 320;
        //
        // colResultLabel
        //
        this.colResultLabel.Text = "Tahmin";
        this.colResultLabel.Width = 180;
        //
        // colResultConfidence
        //
        this.colResultConfidence.Text = "Güven";
        this.colResultConfidence.Width = 110;
        //
        // colResultSecond
        //
        this.colResultSecond.Text = "En yakın ikinci kategori";
        this.colResultSecond.Width = 300;
        //
        // stsMain
        //
        this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
        this.stsMain.Location = new System.Drawing.Point(0, 638);
        this.stsMain.Name = "stsMain";
        this.stsMain.Size = new System.Drawing.Size(1000, 22);
        this.stsMain.SizingGrip = false;
        this.stsMain.TabIndex = 4;
        //
        // lblStatus
        //
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(40, 17);
        this.lblStatus.Text = "Hazır.";
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 660);
        this.Controls.Add(this.grpImage);
        this.Controls.Add(this.grpModel);
        this.Controls.Add(this.grpPrediction);
        this.Controls.Add(this.grpBatch);
        this.Controls.Add(this.stsMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 - ML.NET Görüntü Sınıflandırma";
        this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.grpImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
        this.grpModel.ResumeLayout(false);
        this.grpPrediction.ResumeLayout(false);
        this.grpPrediction.PerformLayout();
        this.grpBatch.ResumeLayout(false);
        this.stsMain.ResumeLayout(false);
        this.stsMain.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpImage;
    private System.Windows.Forms.PictureBox picImage;
    private System.Windows.Forms.Label lblFileName;
    private System.Windows.Forms.GroupBox grpModel;
    private System.Windows.Forms.Label lblModelStatus;
    private System.Windows.Forms.Button btnLoadModel;
    private System.Windows.Forms.Button btnTrain;
    private System.Windows.Forms.GroupBox grpPrediction;
    private System.Windows.Forms.Button btnSelectImage;
    private System.Windows.Forms.Label lblPredictionTitle;
    private System.Windows.Forms.Label lblPrediction;
    private System.Windows.Forms.Label lblConfidence;
    private System.Windows.Forms.ProgressBar prgConfidence;
    private System.Windows.Forms.Label lblScoresTitle;
    private System.Windows.Forms.ListView lstScores;
    private System.Windows.Forms.ColumnHeader colScoreLabel;
    private System.Windows.Forms.ColumnHeader colScoreValue;
    private System.Windows.Forms.GroupBox grpBatch;
    private System.Windows.Forms.Button btnPredictFolder;
    private System.Windows.Forms.Button btnSaveResults;
    private System.Windows.Forms.Label lblBatchInfo;
    private System.Windows.Forms.ListView lstResults;
    private System.Windows.Forms.ColumnHeader colResultFile;
    private System.Windows.Forms.ColumnHeader colResultLabel;
    private System.Windows.Forms.ColumnHeader colResultConfidence;
    private System.Windows.Forms.ColumnHeader colResultSecond;
    private System.Windows.Forms.StatusStrip stsMain;
    private System.Windows.Forms.ToolStripStatusLabel lblStatus;
}
