// DailyRates.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.2 و10.3 و21.4
// المصطلحات: encapsulation, private instance variable, constant, throw statement
using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverterApp.Models
{
    // أسعار يوم واحد مقابل الدولار.
    // encapsulation: القاموس instance variable من نوع private، ولا يمكن إنشاء كائن ببيانات غير صالحة.
    public class DailyRates
    {
        // constants
        public const string BaseCurrency = "USD";

        // private instance variables
        private readonly Dictionary<string, decimal> rates;

        // getter-only auto-implemented property
        public DateTime Date { get; }

        // expression-bodied property
        public int Count => rates.Count;

        // رموز العملات بنفس ترتيبها في الملف.
        public List<string> Codes => rates.Keys.ToList();

        // constructor
        public DailyRates(DateTime date, IDictionary<string, decimal> rates)
        {
            if (rates == null || rates.Count == 0)
            {
                throw new ArgumentException("الملف لا يحتوي على أي أسعار.");
            }

            this.rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (KeyValuePair<string, decimal> item in rates)
            {
                string code = (item.Key ?? "").Trim().ToUpperInvariant();

                if (code.Length == 0)
                {
                    throw new ArgumentException("يوجد رمز عملة فارغ.");
                }
                if (item.Value <= 0)
                {
                    throw new ArgumentException($"سعر العملة {code} يجب أن يكون أكبر من صفر.");
                }
                if (this.rates.ContainsKey(code))
                {
                    throw new ArgumentException($"العملة {code} مكررة في الملف.");
                }

                this.rates.Add(code, item.Value);
            }

            decimal dollar;
            if (!this.rates.TryGetValue(BaseCurrency, out dollar) || dollar != 1m)
            {
                throw new ArgumentException("يجب أن يحتوي الملف على الدولار USD بسعر 1.");
            }

            Date = date.Date;
        }

        // method: هل العملة موجودة في أسعار هذا اليوم؟
        public bool Contains(string code)
        {
            return code != null && rates.ContainsKey(code);
        }

        // عدد وحدات العملة مقابل دولار واحد.
        public decimal GetRate(string code)
        {
            decimal rate;
            if (code == null || !rates.TryGetValue(code, out rate))
            {
                throw new KeyNotFoundException($"العملة {code} غير متوفرة في أسعار هذا اليوم.");
            }
            return rate;
        }
    }
}
