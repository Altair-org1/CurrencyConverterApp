namespace CurrencyConverterApp.Forms
{
    partial class ConverterForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.latestDateLabel = new System.Windows.Forms.Label();
            this.fromLabel = new System.Windows.Forms.Label();
            this.fromComboBox = new System.Windows.Forms.ComboBox();
            this.amountLabel = new System.Windows.Forms.Label();
            this.amountTextBox = new System.Windows.Forms.TextBox();
            this.swapButton = new System.Windows.Forms.Button();
            this.toLabel = new System.Windows.Forms.Label();
            this.toComboBox = new System.Windows.Forms.ComboBox();
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.addFavoriteButton = new System.Windows.Forms.Button();
            this.convertButton = new System.Windows.Forms.Button();
            this.unitRateLabel = new System.Windows.Forms.Label();
            this.errorLabel = new System.Windows.Forms.Label();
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
            this.titleLabel.Text = "تحويل العملات";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // latestDateLabel
            // 
            this.latestDateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.latestDateLabel.Location = new System.Drawing.Point(30, 62);
            this.latestDateLabel.Name = "latestDateLabel";
            this.latestDateLabel.Size = new System.Drawing.Size(740, 28);
            this.latestDateLabel.TabIndex = 1;
            this.latestDateLabel.Text = "";
            this.latestDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fromLabel
            // 
            this.fromLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromLabel.Location = new System.Drawing.Point(610, 110);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(160, 30);
            this.fromLabel.TabIndex = 2;
            this.fromLabel.Text = "من عملة";
            this.fromLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fromComboBox
            // 
            this.fromComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.fromComboBox.Location = new System.Drawing.Point(290, 112);
            this.fromComboBox.Name = "fromComboBox";
            this.fromComboBox.Size = new System.Drawing.Size(300, 25);
            this.fromComboBox.TabIndex = 3;
            this.fromComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fromComboBox.FormattingEnabled = true;
            this.fromComboBox.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            // 
            // amountLabel
            // 
            this.amountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amountLabel.Location = new System.Drawing.Point(610, 155);
            this.amountLabel.Name = "amountLabel";
            this.amountLabel.Size = new System.Drawing.Size(160, 30);
            this.amountLabel.TabIndex = 4;
            this.amountLabel.Text = "المبلغ";
            this.amountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // amountTextBox
            // 
            this.amountTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amountTextBox.Location = new System.Drawing.Point(290, 157);
            this.amountTextBox.Name = "amountTextBox";
            this.amountTextBox.Size = new System.Drawing.Size(300, 25);
            this.amountTextBox.TabIndex = 5;
            this.amountTextBox.Text = "100";
            this.amountTextBox.TextChanged += new System.EventHandler(this.Input_Changed);
            // 
            // swapButton
            // 
            this.swapButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.swapButton.Location = new System.Drawing.Point(290, 200);
            this.swapButton.Name = "swapButton";
            this.swapButton.Size = new System.Drawing.Size(300, 36);
            this.swapButton.TabIndex = 6;
            this.swapButton.Text = "تبديل العملات";
            this.swapButton.UseVisualStyleBackColor = true;
            this.swapButton.Click += new System.EventHandler(this.swapButton_Click);
            // 
            // toLabel
            // 
            this.toLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toLabel.Location = new System.Drawing.Point(610, 250);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(160, 30);
            this.toLabel.TabIndex = 7;
            this.toLabel.Text = "إلى عملة";
            this.toLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toComboBox
            // 
            this.toComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toComboBox.Location = new System.Drawing.Point(290, 252);
            this.toComboBox.Name = "toComboBox";
            this.toComboBox.Size = new System.Drawing.Size(300, 25);
            this.toComboBox.TabIndex = 8;
            this.toComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.toComboBox.FormattingEnabled = true;
            this.toComboBox.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            // 
            // resultLabel
            // 
            this.resultLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.resultLabel.Location = new System.Drawing.Point(610, 295);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(160, 30);
            this.resultLabel.TabIndex = 9;
            this.resultLabel.Text = "المبلغ بعد التحويل";
            this.resultLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // resultTextBox
            // 
            this.resultTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.resultTextBox.Location = new System.Drawing.Point(290, 297);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.Size = new System.Drawing.Size(300, 25);
            this.resultTextBox.TabIndex = 10;
            this.resultTextBox.BackColor = System.Drawing.Color.White;
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.resultTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // addFavoriteButton
            // 
            this.addFavoriteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addFavoriteButton.Location = new System.Drawing.Point(445, 345);
            this.addFavoriteButton.Name = "addFavoriteButton";
            this.addFavoriteButton.Size = new System.Drawing.Size(145, 38);
            this.addFavoriteButton.TabIndex = 11;
            this.addFavoriteButton.Text = "إضافة للمفضلة";
            this.addFavoriteButton.UseVisualStyleBackColor = true;
            this.addFavoriteButton.Click += new System.EventHandler(this.addFavoriteButton_Click);
            // 
            // convertButton
            // 
            this.convertButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.convertButton.Location = new System.Drawing.Point(290, 345);
            this.convertButton.Name = "convertButton";
            this.convertButton.Size = new System.Drawing.Size(145, 38);
            this.convertButton.TabIndex = 12;
            this.convertButton.Text = "تحويل";
            this.convertButton.UseVisualStyleBackColor = true;
            this.convertButton.Click += new System.EventHandler(this.convertButton_Click);
            // 
            // unitRateLabel
            // 
            this.unitRateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.unitRateLabel.Location = new System.Drawing.Point(290, 400);
            this.unitRateLabel.Name = "unitRateLabel";
            this.unitRateLabel.Size = new System.Drawing.Size(300, 30);
            this.unitRateLabel.TabIndex = 13;
            this.unitRateLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.unitRateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorLabel
            // 
            this.errorLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.errorLabel.Location = new System.Drawing.Point(290, 435);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new System.Drawing.Size(300, 45);
            this.errorLabel.TabIndex = 14;
            this.errorLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.errorLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // ConverterForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.latestDateLabel);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fromComboBox);
            this.Controls.Add(this.amountLabel);
            this.Controls.Add(this.amountTextBox);
            this.Controls.Add(this.swapButton);
            this.Controls.Add(this.toLabel);
            this.Controls.Add(this.toComboBox);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.addFavoriteButton);
            this.Controls.Add(this.convertButton);
            this.Controls.Add(this.unitRateLabel);
            this.Controls.Add(this.errorLabel);
            this.Name = "ConverterForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label latestDateLabel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.ComboBox fromComboBox;
        private System.Windows.Forms.Label amountLabel;
        private System.Windows.Forms.TextBox amountTextBox;
        private System.Windows.Forms.Button swapButton;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.ComboBox toComboBox;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Button addFavoriteButton;
        private System.Windows.Forms.Button convertButton;
        private System.Windows.Forms.Label unitRateLabel;
        private System.Windows.Forms.Label errorLabel;
    }
}
