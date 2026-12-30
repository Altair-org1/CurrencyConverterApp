// RatePoint.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 4.8 و8.6.1
// المصطلحات: class, constructor, getter-only auto-implemented property
using System;

namespace CurrencyConverterApp.Models
{
    // نقطة واحدة على الرسم البياني: تاريخ وسعر.
    public class RatePoint
    {
        // getter-only auto-implemented property
        public DateTime Date { get; }
        public decimal Rate { get; }

        // constructor
        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }
}
