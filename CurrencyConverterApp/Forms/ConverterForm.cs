// ConverterForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 7.18 و14.3 و15.8 و15.13
// المصطلحات: derived class, override, event handler, out parameter, null-coalescing operator
using System;
using System.Globalization;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // التحويل بين عملتين بأحدث الأسعار. الحساب نفسه في ICurrencyConverter.
    public partial class ConverterForm : BaseContentForm
    {
        // private instance variables
        private readonly RateArchive archive;
        private readonly ICurrencyConverter converter;
        private readonly FavoritesService favorites;

        // أسعار أحدث يوم متاح
        private DailyRates latest;

        // نوقف الحساب مؤقتاً أثناء تغيير القائمتين من داخل الكود
        private bool updating;

        // constructor
        public ConverterForm(RateArchive archive, ICurrencyConverter converter, FavoritesService favorites)
        {
            InitializeComponent();
            this.archive = archive;
            this.converter = converter;
            this.favorites = favorites;
        }

        // override للـ virtual method في الـ base class
        public override void RefreshData()
        {
            latest = archive.Latest;
            bool hasRates = latest != null;

            fromComboBox.Enabled = hasRates;
            toComboBox.Enabled = hasRates;
            amountTextBox.Enabled = hasRates;
            swapButton.Enabled = hasRates;
            convertButton.Enabled = hasRates;
            addFavoriteButton.Enabled = hasRates;

            if (!hasRates)
            {
                latestDateLabel.Text = "لا توجد أسعار متاحة. استورد ملفات من شاشة أسعار العملات.";
                return;
            }

            latestDateLabel.Text = "أحدث تاريخ للأسعار: "
                + UiMessages.Ltr($"{latest.Date:yyyy-MM-dd}");

            updating = true;
            fromComboBox.Items.Clear();
            toComboBox.Items.Clear();
            foreach (string code in latest.Codes)
            {
                fromComboBox.Items.Add(code);
                toComboBox.Items.Add(code);
            }
            updating = false;

            SetPair(DailyRates.BaseCurrency, latest.Contains("ILS") ? "ILS" : DailyRates.BaseCurrency);
        }

        // تستدعيها MainForm عند استخدام زوج من المفضلة.
        public void SelectPair(string from, string to)
        {
            if (latest == null || !latest.Contains(from) || !latest.Contains(to))
            {
                UiMessages.Warning(this, "إحدى العملتين غير متوفرة في أحدث ملف أسعار.");
                return;
            }

            SetPair(from, to);
        }

        // method: تحدد العملتين ثم تحسب مرة واحدة
        private void SetPair(string from, string to)
        {
            updating = true;
            fromComboBox.SelectedItem = from;
            toComboBox.SelectedItem = to;
            updating = false;

            Calculate();
        }

        // event handler مشترك للقائمتين وحقل المبلغ
        private void Input_Changed(object sender, EventArgs e)
        {
            if (!updating)
            {
                Calculate();
            }
        }

        // event handler
        private void convertButton_Click(object sender, EventArgs e)
        {
            string error = Calculate();
            if (error != null)
            {
                UiMessages.Warning(this, error);
                amountTextBox.Focus();
            }
        }

        // event handler
        private void swapButton_Click(object sender, EventArgs e)
        {
            SetPair((string)toComboBox.SelectedItem, (string)fromComboBox.SelectedItem);
        }

        // event handler
        private void addFavoriteButton_Click(object sender, EventArgs e)
        {
            string from = (string)fromComboBox.SelectedItem;
            string to = (string)toComboBox.SelectedItem;

            if (from == to)
            {
                UiMessages.Warning(this, "اختر عملتين مختلفتين.");
            }
            else if (favorites.Add(from, to))
            {
                UiMessages.Info(this, "تمت إضافة الزوج إلى المفضلة.");
            }
            else
            {
                UiMessages.Info(this, "هذا الزوج موجود في المفضلة من قبل.");
            }
        }

        // يحسب ويعرض الناتج. يرجع null عند النجاح أو رسالة الخطأ.
        private string Calculate()
        {
            string from = fromComboBox.SelectedItem as string;
            string to = toComboBox.SelectedItem as string;
            if (latest == null || from == null || to == null)
            {
                return null;
            }

            unitRateLabel.Text = $"1 {from} = {converter.GetUnitRate(latest, from, to):F6} {to}";

            decimal amount;
            string error = ReadAmount(out amount);

            if (error == null)
            {
                try
                {
                    decimal result = converter.Convert(latest, amount, from, to);
                    resultTextBox.Text = $"{result:F4} {to}";
                }
                catch (OverflowException)
                {
                    error = "المبلغ أكبر من الحد المسموح.";
                }
            }

            if (error != null)
            {
                resultTextBox.Clear();
            }

            errorLabel.Text = error ?? "";
            return error;
        }

        // التحقق من المبلغ وإرجاعه عن طريق out parameter
        private string ReadAmount(out decimal amount)
        {
            const NumberStyles style = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite
                | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

            // TryParse لا يرمي استثناء عند الإدخال الخاطئ، بل يرجع false
            if (!decimal.TryParse(amountTextBox.Text, style, CultureInfo.InvariantCulture, out amount))
            {
                return "أدخل مبلغاً رقمياً صحيحاً، مثل 100 أو 12.5";
            }
            if (amount < 0)
            {
                return "المبلغ يجب ألا يكون سالباً.";
            }
            return null;
        }
    }
}
