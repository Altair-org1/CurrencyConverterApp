// CurrencyNames.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.9 و21.4 و21.7
// المصطلحات: static class member, Dictionary<K,V>, dictionary initializer
using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    // الأسماء العربية للعملات، لأن ملفات JSON تحتوي على الرموز فقط.
    public static class CurrencyNames
    {
        // static variable
        private static readonly Dictionary<string, string> Names =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = "دولار أمريكي",
                ["ILS"] = "شيكل",
                ["JOD"] = "دينار أردني",
                ["EGP"] = "جنيه مصري",
                ["SAR"] = "ريال سعودي",
                ["AED"] = "درهم إماراتي",
                ["KWD"] = "دينار كويتي",
                ["QAR"] = "ريال قطري",
                ["BHD"] = "دينار بحريني",
                ["OMR"] = "ريال عماني",
                ["TRY"] = "ليرة تركية"
            };

        // إذا كانت العملة غير معروفة نعرض رمزها بدل الاسم.
        public static string GetName(string code)
        {
            string name;
            return Names.TryGetValue(code, out name) ? name : code;
        }
    }
}
