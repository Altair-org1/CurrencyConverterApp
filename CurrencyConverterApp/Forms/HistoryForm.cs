// HistoryForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 13.3 و15.4 و15.8 و15.13
// المصطلحات: derived class, override, event handler, DateTimePicker, exception handling
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // رسم تغير سعر عملة مقابل الدولار خلال فترة، مع الإحصاءات.
    public partial class HistoryForm : BaseContentForm
    {
        // private instance variables
        private readonly RateArchive archive;
        private readonly HistoryAnalyzer analyzer;

        // constructor
        public HistoryForm(RateArchive archive, HistoryAnalyzer analyzer)
        {
            InitializeComponent();
            this.archive = archive;
            this.analyzer = analyzer;
            ConfigureChart();
        }

        // override للـ virtual method في الـ base class
        public override void RefreshData()
        {
            List<DateTime> dates = archive.Dates;
            showButton.Enabled = dates.Count > 0;

            if (dates.Count == 0)
            {
                statsLabel.Text = "لا توجد أسعار متاحة. استورد ملفات من شاشة أسعار العملات.";
                return;
            }

            fromDateTimePicker.Value = dates[0];
            toDateTimePicker.Value = dates[dates.Count - 1];
            ShowGregorianDate(fromDateTimePicker);
            ShowGregorianDate(toDateTimePicker);

            currencyComboBox.Items.Clear();
            foreach (string code in archive.GetAllCodes())
            {
                if (code != DailyRates.BaseCurrency)
                {
                    currencyComboBox.Items.Add(code);
                }
            }

            if (currencyComboBox.Items.Contains("ILS"))
            {
                currencyComboBox.SelectedItem = "ILS";
            }
            else if (currencyComboBox.Items.Count > 0)
            {
                currencyComboBox.SelectedIndex = 0;
            }
        }

        // event handler مشترك لحقلي التاريخ، و sender هو الحقل الذي تغير
        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            ShowGregorianDate((DateTimePicker)sender);
        }

        // DateTimePicker يعرض التاريخ بتقويم ويندوز، وقد يكون هجرياً.
        // وضع التاريخ الميلادي بين علامتي ' يجعله يظهر كما هو بصيغة yyyy-MM-dd
        private static void ShowGregorianDate(DateTimePicker picker)
        {
            string date = picker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            picker.CustomFormat = $"'{date}'";
        }

        // event handler
        private void showButton_Click(object sender, EventArgs e)
        {
            string code = currencyComboBox.SelectedItem as string;
            if (code == null)
            {
                UiMessages.Warning(this, "اختر العملة أولاً.");
                return;
            }

            ClearResult();

            try
            {
                HistoryResult history = analyzer.Analyze(code, fromDateTimePicker.Value, toDateTimePicker.Value);

                if (!history.HasData)
                {
                    UiMessages.Info(this, "لا توجد بيانات لهذه العملة خلال الفترة المحددة.");
                    return;
                }

                DrawChart(code, history);
                ShowStatistics(history);
            }
            catch (ArgumentException ex)
            {
                UiMessages.Warning(this, ex.Message);
            }
        }

        // مسح الرسم والإحصاءات السابقة
        private void ClearResult()
        {
            ratesChart.Series["Rates"].Points.Clear();
            statsLabel.Text = "";
        }

        // عرض الإحصاءات باستخدام string interpolation
        private void ShowStatistics(HistoryResult history)
        {
            statsLabel.Text = $"عدد الأيام: {history.Points.Count}   |   أدنى: {history.Minimum:F4}"
                + $"   |   أعلى: {history.Maximum:F4}   |   المتوسط: {history.Average:F4}";
        }

        // إعدادات ثابتة للرسم البياني
        private void ConfigureChart()
        {
            Series series = ratesChart.Series["Rates"];
            series.ChartType = SeriesChartType.Line;
            series.XValueType = ChartValueType.Date;
            series.BorderWidth = 3;
            series.Color = AppTheme.Blue;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 9;
            series.ToolTip = "#VALX{yyyy-MM-dd} : #VALY{0.0000}";

            ChartArea area = ratesChart.ChartAreas["MainArea"];
            area.AxisX.Title = "التاريخ";
            area.AxisX.LabelStyle.Format = "MM-dd";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
        }

        // إضافة النقاط وضبط حدود المحورين
        private void DrawChart(string code, HistoryResult history)
        {
            Series series = ratesChart.Series["Rates"];
            foreach (RatePoint point in history.Points)
            {
                // الحساب كله decimal، والتحويل إلى double للرسم فقط
                series.Points.AddXY(point.Date, (double)point.Rate);
            }

            ChartArea area = ratesChart.ChartAreas["MainArea"];
            area.AxisY.Title = code + " لكل دولار";

            // هامش يوم قبل أول نقطة وبعد آخر نقطة، وبحد أقصى حوالي 8 تواريخ مكتوبة
            DateTime first = history.Points[0].Date;
            DateTime last = history.Points[history.Points.Count - 1].Date;
            area.AxisX.Minimum = first.AddDays(-1).ToOADate();
            area.AxisX.Maximum = last.AddDays(1).ToOADate();
            area.AxisX.Interval = Math.Max(1, Math.Ceiling((last - first).TotalDays / 8));

            // المحور لا يبدأ من الصفر حتى يظهر التغير الصغير في السعر
            double minimum = (double)history.Minimum;
            double maximum = (double)history.Maximum;
            double margin = maximum > minimum ? (maximum - minimum) * 0.2 : maximum * 0.01;
            area.AxisY.Minimum = minimum - margin;
            area.AxisY.Maximum = maximum + margin;
        }
    }
}
