// AppTheme.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 7.16 و13.9.2
// المصطلحات: recursion, as operator, static class member
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Helpers
{
    // ألوان البرنامج وتنسيق الأزرار والجداول في مكان واحد.
    public static class AppTheme
    {
        // static readonly: ألوان مشتركة لكل الشاشات
        public static readonly Color Navy = Color.FromArgb(23, 55, 94);
        public static readonly Color Blue = Color.FromArgb(36, 107, 161);
        public static readonly Color AlternateRow = Color.FromArgb(232, 238, 246);
        public static readonly Color SelectedRow = Color.FromArgb(200, 222, 245);
        public static readonly Color GridLine = Color.FromArgb(205, 214, 224);

        // يمر على كل العناصر، ويستدعي نفسه (recursion) للعناصر الموجودة داخل عناصر أخرى.
        public static void Apply(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                Button button = control as Button;
                DataGridView grid = control as DataGridView;

                if (button != null)
                {
                    StyleButton(button);
                }
                else if (grid != null)
                {
                    StyleGrid(grid);
                }
                else
                {
                    Apply(control);
                }
            }
        }

        // static method: تنسيق زر واحد
        private static void StyleButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Blue;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
        }

        // static method: تنسيق DataGridView
        private static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.GridColor = GridLine;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 32;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;
        }
    }
}
