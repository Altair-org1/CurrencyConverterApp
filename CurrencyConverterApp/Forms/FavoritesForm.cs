// FavoritesForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 13.9.1 و14.3.3 و15.13
// المصطلحات: derived class, override, event, delegate, null-conditional operator
using System;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // عرض الأزواج المحفوظة واستخدامها وحذفها.
    public partial class FavoritesForm : BaseContentForm
    {
        // private instance variables
        private readonly FavoritesService favorites;

        // تبلغ الشاشة الرئيسية بالزوج المختار دون أن تعرف كيف تفتح شاشة التحويل.
        public event EventHandler<PairSelectedEventArgs> PairSelected;

        // constructor
        public FavoritesForm(FavoritesService favorites)
        {
            InitializeComponent();
            this.favorites = favorites;
        }

        // override للـ virtual method في الـ base class
        public override void RefreshData()
        {
            favoritesDataGridView.Rows.Clear();

            foreach (Tuple<string, string> pair in favorites.Pairs)
            {
                int index = favoritesDataGridView.Rows.Add(pair.Item1, pair.Item2);
                favoritesDataGridView.Rows[index].Tag = pair;   // نربط الصف بالزوج الأصلي
            }

            bool hasPairs = favorites.Pairs.Count > 0;
            useButton.Enabled = hasPairs;
            deleteButton.Enabled = hasPairs;
            hintLabel.Text = hasPairs
                ? "انقر نقراً مزدوجاً على الصف لاستخدام الزوج"
                : "لا توجد أزواج محفوظة. أضف زوجاً من شاشة تحويل العملات.";
        }

        // event handler
        private void useButton_Click(object sender, EventArgs e)
        {
            UsePair(favoritesDataGridView.CurrentRow);
        }

        // event handler
        private void favoritesDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex = -1 يعني أن النقر كان على رأس العمود
            if (e.RowIndex >= 0)
            {
                UsePair(favoritesDataGridView.Rows[e.RowIndex]);
            }
        }

        // event handler
        private void deleteButton_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetPair(favoritesDataGridView.CurrentRow);
            if (pair == null)
            {
                UiMessages.Warning(this, "اختر زوجاً من الجدول أولاً.");
                return;
            }

            favorites.Remove(pair);
            RefreshData();
        }

        // إطلاق الـ event مع الزوج الموجود في الصف
        private void UsePair(DataGridViewRow row)
        {
            Tuple<string, string> pair = GetPair(row);
            if (pair == null)
            {
                UiMessages.Warning(this, "اختر زوجاً من الجدول أولاً.");
                return;
            }

            // null-conditional operator: يطلق الـ event فقط إذا كان هناك من يستمع له
            PairSelected?.Invoke(this, new PairSelectedEventArgs(pair.Item1, pair.Item2));
        }

        // static method: قراءة الزوج المرتبط بالصف، أو null
        private static Tuple<string, string> GetPair(DataGridViewRow row)
        {
            return row?.Tag as Tuple<string, string>;
        }
    }
}
