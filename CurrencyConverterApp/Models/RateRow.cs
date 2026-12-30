// RateRow.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 4.8 و8.6.1
// المصطلحات: class, constructor, getter-only auto-implemented property
namespace CurrencyConverterApp.Models
{
    // صف واحد في جدول الأسعار. أسماء الخصائص مرتبطة بأعمدة DataGridView.
    public class RateRow
    {
        // getter-only auto-implemented property
        public string Code { get; }
        public string ArabicName { get; }
        public decimal RatePerDollar { get; }

        // constructor
        public RateRow(string code, string arabicName, decimal ratePerDollar)
        {
            Code = code;
            ArabicName = arabicName;
            RatePerDollar = ratePerDollar;
        }
    }
}
