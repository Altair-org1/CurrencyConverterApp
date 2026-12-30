// ICurrencyConverter.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.7
// المصطلحات: interface
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // interface: تحدد ما تحتاجه شاشة التحويل دون أن تعرف طريقة الحساب.
    public interface ICurrencyConverter
    {
        // كم تساوي وحدة واحدة من العملة المصدر بالعملة الهدف.
        decimal GetUnitRate(DailyRates rates, string from, string to);

        decimal Convert(DailyRates rates, decimal amount, string from, string to);
    }
}
