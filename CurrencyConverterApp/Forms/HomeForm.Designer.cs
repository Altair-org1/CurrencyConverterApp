namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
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
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.aboutLabel = new System.Windows.Forms.Label();
            this.hintLabel = new System.Windows.Forms.Label();
            this.ratesInfoLabel = new System.Windows.Forms.Label();
            this.converterInfoLabel = new System.Windows.Forms.Label();
            this.favoritesInfoLabel = new System.Windows.Forms.Label();
            this.historyInfoLabel = new System.Windows.Forms.Label();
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
            this.titleLabel.Text = "نظام تحويل العملات";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.welcomeLabel.Location = new System.Drawing.Point(30, 80);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(740, 35);
            this.welcomeLabel.TabIndex = 1;
            this.welcomeLabel.Text = "مرحباً بك في نظام تحويل العملات";
            this.welcomeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 13F);
            // 
            // aboutLabel
            // 
            this.aboutLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.aboutLabel.Location = new System.Drawing.Point(30, 120);
            this.aboutLabel.Name = "aboutLabel";
            this.aboutLabel.Size = new System.Drawing.Size(740, 30);
            this.aboutLabel.TabIndex = 2;
            this.aboutLabel.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.aboutLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // hintLabel
            // 
            this.hintLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.hintLabel.Location = new System.Drawing.Point(30, 170);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(740, 30);
            this.hintLabel.TabIndex = 3;
            this.hintLabel.Text = "اختر إحدى الوظائف من القائمة الجانبية:";
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.hintLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // 
            // ratesInfoLabel
            // 
            this.ratesInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.ratesInfoLabel.Location = new System.Drawing.Point(30, 210);
            this.ratesInfoLabel.Name = "ratesInfoLabel";
            this.ratesInfoLabel.Size = new System.Drawing.Size(740, 30);
            this.ratesInfoLabel.TabIndex = 4;
            this.ratesInfoLabel.Text = "أسعار العملات: استعراض أسعار أي يوم متاح واستيراد ملفات جديدة";
            this.ratesInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // converterInfoLabel
            // 
            this.converterInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.converterInfoLabel.Location = new System.Drawing.Point(30, 245);
            this.converterInfoLabel.Name = "converterInfoLabel";
            this.converterInfoLabel.Size = new System.Drawing.Size(740, 30);
            this.converterInfoLabel.TabIndex = 5;
            this.converterInfoLabel.Text = "تحويل العملات: تحويل مبلغ بين أي عملتين بأحدث الأسعار";
            this.converterInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // favoritesInfoLabel
            // 
            this.favoritesInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.favoritesInfoLabel.Location = new System.Drawing.Point(30, 280);
            this.favoritesInfoLabel.Name = "favoritesInfoLabel";
            this.favoritesInfoLabel.Size = new System.Drawing.Size(740, 30);
            this.favoritesInfoLabel.TabIndex = 6;
            this.favoritesInfoLabel.Text = "المفضلة: أزواج العملات المحفوظة خلال هذه الجلسة";
            this.favoritesInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // historyInfoLabel
            // 
            this.historyInfoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.historyInfoLabel.Location = new System.Drawing.Point(30, 315);
            this.historyInfoLabel.Name = "historyInfoLabel";
            this.historyInfoLabel.Size = new System.Drawing.Size(740, 30);
            this.historyInfoLabel.TabIndex = 7;
            this.historyInfoLabel.Text = "التحليل التاريخي: رسم بياني لتغير سعر العملة مقابل الدولار";
            this.historyInfoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // HomeForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.welcomeLabel);
            this.Controls.Add(this.aboutLabel);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.ratesInfoLabel);
            this.Controls.Add(this.converterInfoLabel);
            this.Controls.Add(this.favoritesInfoLabel);
            this.Controls.Add(this.historyInfoLabel);
            this.Name = "HomeForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Label aboutLabel;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label ratesInfoLabel;
        private System.Windows.Forms.Label converterInfoLabel;
        private System.Windows.Forms.Label favoritesInfoLabel;
        private System.Windows.Forms.Label historyInfoLabel;
    }
}
