// RatesForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 13.6 و15.8 و15.13 و17.5
// المصطلحات: derived class, override, event handler, using statement, ComboBox
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // عرض أسعار يوم محدد واستيراد ملفات جديدة.
    public partial class RatesForm : BaseContentForm
    {
        // private instance variables
        private readonly RateArchive archive;
        private readonly RateImportService importer;

        // constructor
        public RatesForm(RateArchive archive, RateImportService importer)
        {
            InitializeComponent();
            this.archive = archive;
            this.importer = importer;

            // الأعمدة الثلاثة معرفة في التصميم، فنمنع توليد أعمدة إضافية
            ratesDataGridView.AutoGenerateColumns = false;
        }

        // override للـ virtual method في الـ base class
        public override void RefreshData()
        {
            LoadDates(archive.Latest?.Date);
        }

        // تعبئة الـ ComboBox بالتواريخ. المعامل nullable type
        private void LoadDates(DateTime? selected)
        {
            // تعيين DataSource يطلق SelectedIndexChanged فيتحدث الجدول تلقائياً
            dateComboBox.DataSource = archive.Dates;

            if (selected.HasValue)
            {
                dateComboBox.SelectedItem = selected.Value;
            }

            ShowSelectedDay();
        }

        // event handler
        private void dateComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedDay();
        }

        // عرض أسعار اليوم المختار في الـ DataGridView
        private void ShowSelectedDay()
        {
            DailyRates day = (dateComboBox.SelectedItem is DateTime)
                ? archive.GetDay((DateTime)dateComboBox.SelectedItem)
                : null;

            if (day == null)
            {
                ratesDataGridView.DataSource = null;
                statusLabel.Text = "لا توجد أسعار متاحة. استخدم زر استيراد JSON لإضافة ملفات.";
                return;
            }

            List<RateRow> rows = new List<RateRow>();
            foreach (string code in day.Codes)
            {
                rows.Add(new RateRow(code, CurrencyNames.GetName(code), day.GetRate(code)));
            }

            ratesDataGridView.DataSource = rows;
            statusLabel.Text = $"عدد العملات: {day.Count}   |   تاريخ البيانات: "
                + UiMessages.Ltr($"{day.Date:yyyy-MM-dd}");
        }

        // event handler
        private void importButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختيار ملفات الأسعار";
                dialog.Filter = "JSON (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                ImportResult result = importer.ImportFiles(dialog.FileNames);

                if (result.LastImportedDate.HasValue)
                {
                    LoadDates(result.LastImportedDate);
                }

                ShowImportResult(result);
            }
        }

        // عرض ملخص الاستيراد للمستخدم
        private void ShowImportResult(ImportResult result)
        {
            string message = $"عدد الملفات المستوردة بنجاح: {result.SuccessCount}";

            if (result.Errors.Count == 0)
            {
                UiMessages.Info(this, message);
                return;
            }

            message += Environment.NewLine + Environment.NewLine + "ملفات لم تُستورد:"
                + Environment.NewLine + string.Join(Environment.NewLine, result.Errors);
            UiMessages.Warning(this, message);
        }
    }
}
