// UsdBasedConverter.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 6.6.3 و12.7
// المصطلحات: interface implementation, nameof operator, type decimal
using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // تحويل بالاعتماد على الدولار كعملة مرجعية:
    // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
    public class UsdBasedConverter : ICurrencyConverter
    {
        // سعر وحدة واحدة، ويستخدم Convert نفسها
        public decimal GetUnitRate(DailyRates rates, string from, string to)
        {
            return Convert(rates, 1m, from, to);
        }

        // interface implementation: تنفيذ قاعدة الحساب
        public decimal Convert(DailyRates rates, decimal amount, string from, string to)
        {
            if (rates == null)
            {
                throw new ArgumentNullException(nameof(rates));
            }
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ يجب ألا يكون سالباً.");
            }

            decimal rateTo = rates.GetRate(to);
            decimal rateFrom = rates.GetRate(from);

            // Result = Amount × (RateTo ÷ RateFrom)
            return amount * (rateTo / rateFrom);
        }
    }
}
