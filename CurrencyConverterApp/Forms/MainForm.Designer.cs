namespace CurrencyConverterApp.Forms
{
    partial class MainForm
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
            this.contentPanel = new System.Windows.Forms.Panel();
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.menuButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.ratesButton = new System.Windows.Forms.Button();
            this.converterButton = new System.Windows.Forms.Button();
            this.favoritesButton = new System.Windows.Forms.Button();
            this.historyButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.sidebarPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(800, 620);
            this.contentPanel.TabIndex = 0;
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.Controls.Add(this.menuButton);
            this.sidebarPanel.Controls.Add(this.homeButton);
            this.sidebarPanel.Controls.Add(this.ratesButton);
            this.sidebarPanel.Controls.Add(this.converterButton);
            this.sidebarPanel.Controls.Add(this.favoritesButton);
            this.sidebarPanel.Controls.Add(this.historyButton);
            this.sidebarPanel.Controls.Add(this.logoutButton);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidebarPanel.Location = new System.Drawing.Point(800, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(200, 620);
            this.sidebarPanel.TabIndex = 1;
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(55)))), ((int)(((byte)(94)))));
            // 
            // menuButton
            // 
            this.menuButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.menuButton.Location = new System.Drawing.Point(8, 12);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(184, 44);
            this.menuButton.TabIndex = 2;
            this.menuButton.Text = "القائمة";
            this.menuButton.UseVisualStyleBackColor = true;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // homeButton
            // 
            this.homeButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.homeButton.Location = new System.Drawing.Point(8, 62);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(184, 44);
            this.homeButton.TabIndex = 3;
            this.homeButton.Text = "الرئيسية";
            this.homeButton.UseVisualStyleBackColor = true;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // ratesButton
            // 
            this.ratesButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.ratesButton.Location = new System.Drawing.Point(8, 112);
            this.ratesButton.Name = "ratesButton";
            this.ratesButton.Size = new System.Drawing.Size(184, 44);
            this.ratesButton.TabIndex = 4;
            this.ratesButton.Text = "أسعار العملات";
            this.ratesButton.UseVisualStyleBackColor = true;
            this.ratesButton.Click += new System.EventHandler(this.ratesButton_Click);
            // 
            // converterButton
            // 
            this.converterButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.converterButton.Location = new System.Drawing.Point(8, 162);
            this.converterButton.Name = "converterButton";
            this.converterButton.Size = new System.Drawing.Size(184, 44);
            this.converterButton.TabIndex = 5;
            this.converterButton.Text = "تحويل العملات";
            this.converterButton.UseVisualStyleBackColor = true;
            this.converterButton.Click += new System.EventHandler(this.converterButton_Click);
            // 
            // favoritesButton
            // 
            this.favoritesButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.favoritesButton.Location = new System.Drawing.Point(8, 212);
            this.favoritesButton.Name = "favoritesButton";
            this.favoritesButton.Size = new System.Drawing.Size(184, 44);
            this.favoritesButton.TabIndex = 6;
            this.favoritesButton.Text = "المفضلة";
            this.favoritesButton.UseVisualStyleBackColor = true;
            this.favoritesButton.Click += new System.EventHandler(this.favoritesButton_Click);
            // 
            // historyButton
            // 
            this.historyButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.historyButton.Location = new System.Drawing.Point(8, 262);
            this.historyButton.Name = "historyButton";
            this.historyButton.Size = new System.Drawing.Size(184, 44);
            this.historyButton.TabIndex = 7;
            this.historyButton.Text = "التحليل التاريخي";
            this.historyButton.UseVisualStyleBackColor = true;
            this.historyButton.Click += new System.EventHandler(this.historyButton_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.logoutButton.Location = new System.Drawing.Point(8, 312);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(184, 44);
            this.logoutButton.TabIndex = 8;
            this.logoutButton.Text = "تسجيل الخروج";
            this.logoutButton.UseVisualStyleBackColor = true;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Button menuButton;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button ratesButton;
        private System.Windows.Forms.Button converterButton;
        private System.Windows.Forms.Button favoritesButton;
        private System.Windows.Forms.Button historyButton;
        private System.Windows.Forms.Button logoutButton;
    }
}
