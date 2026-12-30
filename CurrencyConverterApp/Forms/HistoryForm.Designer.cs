namespace CurrencyConverterApp.Forms
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.titleLabel = new System.Windows.Forms.Label();
            this.fromDateLabel = new System.Windows.Forms.Label();
            this.fromDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.toDateLabel = new System.Windows.Forms.Label();
            this.toDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.currencyLabel = new System.Windows.Forms.Label();
            this.currencyComboBox = new System.Windows.Forms.ComboBox();
            this.showButton = new System.Windows.Forms.Button();
            this.ratesChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.statsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ratesChart)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.Location = new System.Drawing.Point(30, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(740, 40);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            this.titleLabel.Text = "التحليل التاريخي مقابل الدولار";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fromDateLabel
            // 
            this.fromDateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromDateLabel.Location = new System.Drawing.Point(680, 75);
            this.fromDateLabel.Name = "fromDateLabel";
            this.fromDateLabel.Size = new System.Drawing.Size(90, 30);
            this.fromDateLabel.TabIndex = 1;
            this.fromDateLabel.Text = "من تاريخ";
            this.fromDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fromDateTimePicker
            // 
            this.fromDateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromDateTimePicker.Location = new System.Drawing.Point(510, 77);
            this.fromDateTimePicker.Name = "fromDateTimePicker";
            this.fromDateTimePicker.Size = new System.Drawing.Size(160, 25);
            this.fromDateTimePicker.TabIndex = 2;
            this.fromDateTimePicker.CustomFormat = "yyyy-MM-dd";
            this.fromDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fromDateTimePicker.ValueChanged += new System.EventHandler(this.dateTimePicker_ValueChanged);
            // 
            // toDateLabel
            // 
            this.toDateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toDateLabel.Location = new System.Drawing.Point(680, 117);
            this.toDateLabel.Name = "toDateLabel";
            this.toDateLabel.Size = new System.Drawing.Size(90, 30);
            this.toDateLabel.TabIndex = 3;
            this.toDateLabel.Text = "إلى تاريخ";
            this.toDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toDateTimePicker
            // 
            this.toDateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toDateTimePicker.Location = new System.Drawing.Point(510, 119);
            this.toDateTimePicker.Name = "toDateTimePicker";
            this.toDateTimePicker.Size = new System.Drawing.Size(160, 25);
            this.toDateTimePicker.TabIndex = 4;
            this.toDateTimePicker.CustomFormat = "yyyy-MM-dd";
            this.toDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.toDateTimePicker.ValueChanged += new System.EventHandler(this.dateTimePicker_ValueChanged);
            // 
            // currencyLabel
            // 
            this.currencyLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.currencyLabel.Location = new System.Drawing.Point(400, 75);
            this.currencyLabel.Name = "currencyLabel";
            this.currencyLabel.Size = new System.Drawing.Size(80, 30);
            this.currencyLabel.TabIndex = 5;
            this.currencyLabel.Text = "العملة";
            this.currencyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // currencyComboBox
            // 
            this.currencyComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.currencyComboBox.Location = new System.Drawing.Point(230, 77);
            this.currencyComboBox.Name = "currencyComboBox";
            this.currencyComboBox.Size = new System.Drawing.Size(160, 25);
            this.currencyComboBox.TabIndex = 6;
            this.currencyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currencyComboBox.FormattingEnabled = true;
            // 
            // showButton
            // 
            this.showButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.showButton.Location = new System.Drawing.Point(230, 115);
            this.showButton.Name = "showButton";
            this.showButton.Size = new System.Drawing.Size(160, 36);
            this.showButton.TabIndex = 7;
            this.showButton.Text = "عرض الرسم";
            this.showButton.UseVisualStyleBackColor = true;
            this.showButton.Click += new System.EventHandler(this.showButton_Click);
            // 
            // ratesChart
            // 
            this.ratesChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "MainArea";
            this.ratesChart.ChartAreas.Add(chartArea1);
            this.ratesChart.Location = new System.Drawing.Point(30, 170);
            this.ratesChart.Name = "ratesChart";
            series1.ChartArea = "MainArea";
            series1.Name = "Rates";
            this.ratesChart.Series.Add(series1);
            this.ratesChart.Size = new System.Drawing.Size(740, 390);
            this.ratesChart.TabIndex = 8;
            this.ratesChart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // statsLabel
            // 
            this.statsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.statsLabel.Location = new System.Drawing.Point(30, 570);
            this.statsLabel.Name = "statsLabel";
            this.statsLabel.Size = new System.Drawing.Size(740, 30);
            this.statsLabel.TabIndex = 9;
            this.statsLabel.Text = "";
            this.statsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // HistoryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.fromDateLabel);
            this.Controls.Add(this.fromDateTimePicker);
            this.Controls.Add(this.toDateLabel);
            this.Controls.Add(this.toDateTimePicker);
            this.Controls.Add(this.currencyLabel);
            this.Controls.Add(this.currencyComboBox);
            this.Controls.Add(this.showButton);
            this.Controls.Add(this.ratesChart);
            this.Controls.Add(this.statsLabel);
            this.Name = "HistoryForm";
            ((System.ComponentModel.ISupportInitialize)(this.ratesChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label fromDateLabel;
        private System.Windows.Forms.DateTimePicker fromDateTimePicker;
        private System.Windows.Forms.Label toDateLabel;
        private System.Windows.Forms.DateTimePicker toDateTimePicker;
        private System.Windows.Forms.Label currencyLabel;
        private System.Windows.Forms.ComboBox currencyComboBox;
        private System.Windows.Forms.Button showButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart ratesChart;
        private System.Windows.Forms.Label statsLabel;
    }
}
