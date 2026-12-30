// HistoryResult.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 9.4 و21.11.1
// المصطلحات: generic collection List<T>, expression-bodied property, lambda expression, LINQ extension methods Min, Max, Average
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverterApp.Models
{
    // نتيجة التحليل التاريخي: النقاط وإحصاءاتها.
    public class HistoryResult
    {
        // private instance variables
        private readonly List<RatePoint> points;

        // constructor
        public HistoryResult(List<RatePoint> points)
        {
            this.points = points;

            // Min و Max و Average ترمي استثناء مع القائمة الفارغة، لذلك نفحص أولاً
            if (this.points.Count > 0)
            {
                Minimum = this.points.Min(p => p.Rate);
                Maximum = this.points.Max(p => p.Rate);
                Average = this.points.Average(p => p.Rate);
            }
        }

        // expression-bodied property
        public IReadOnlyList<RatePoint> Points => points;

        // expression-bodied property
        public bool HasData => points.Count > 0;

        // getter-only auto-implemented property
        public decimal Minimum { get; }
        public decimal Maximum { get; }
        public decimal Average { get; }
    }
}
