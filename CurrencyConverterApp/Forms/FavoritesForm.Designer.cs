namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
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
            this.useButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.favoritesDataGridView = new System.Windows.Forms.DataGridView();
            this.hintLabel = new System.Windows.Forms.Label();
            this.fromColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.favoritesDataGridView)).BeginInit();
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
            this.titleLabel.Text = "التحويلات المفضلة";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // useButton
            // 
            this.useButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.useButton.Location = new System.Drawing.Point(590, 78);
            this.useButton.Name = "useButton";
            this.useButton.Size = new System.Drawing.Size(180, 36);
            this.useButton.TabIndex = 1;
            this.useButton.Text = "استخدام الزوج";
            this.useButton.UseVisualStyleBackColor = true;
            this.useButton.Click += new System.EventHandler(this.useButton_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteButton.Location = new System.Drawing.Point(400, 78);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(180, 36);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "حذف المحدد";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // favoritesDataGridView
            // 
            this.favoritesDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.favoritesDataGridView.AllowUserToAddRows = false;
            this.favoritesDataGridView.AllowUserToDeleteRows = false;
            this.favoritesDataGridView.AllowUserToResizeRows = false;
            this.favoritesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.favoritesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fromColumn,
            this.toColumn});
            this.favoritesDataGridView.Location = new System.Drawing.Point(30, 130);
            this.favoritesDataGridView.Name = "favoritesDataGridView";
            this.favoritesDataGridView.MultiSelect = false;
            this.favoritesDataGridView.ReadOnly = true;
            this.favoritesDataGridView.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.favoritesDataGridView.RowHeadersVisible = false;
            this.favoritesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.favoritesDataGridView.Size = new System.Drawing.Size(740, 430);
            this.favoritesDataGridView.TabIndex = 3;
            this.favoritesDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.favoritesDataGridView_CellDoubleClick);
            // 
            // hintLabel
            // 
            this.hintLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.hintLabel.Location = new System.Drawing.Point(30, 570);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(740, 30);
            this.hintLabel.TabIndex = 4;
            this.hintLabel.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.hintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fromColumn
            // 
            this.fromColumn.HeaderText = "من عملة";
            this.fromColumn.Name = "fromColumn";
            this.fromColumn.ReadOnly = true;
            this.fromColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // toColumn
            // 
            this.toColumn.HeaderText = "إلى عملة";
            this.toColumn.Name = "toColumn";
            this.toColumn.ReadOnly = true;
            this.toColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FavoritesForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.useButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.favoritesDataGridView);
            this.Controls.Add(this.hintLabel);
            this.Name = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.favoritesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button useButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.DataGridView favoritesDataGridView;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn fromColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn toColumn;
    }
}
