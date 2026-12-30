// JsonRateFileReader.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 11.2 و12.5 و17.6
// المصطلحات: concrete derived class, override, deserialization
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // concrete derived class: يرث abstract class RateFileReader ويعمل override لـ Parse لملفات JSON.
    public class JsonRateFileReader : RateFileReader
    {
        // constants
        private const string DateFormat = "yyyy-MM-dd";

        // شكل ملف JSON كما هو. يطابق JavaScriptSerializer أسماء الخصائص
        // مع المفاتيح date و base و rates دون حساسية لحالة الأحرف.
        private class RateFileContent
        {
            public string Date { get; set; }
            public string Base { get; set; }
            public Dictionary<string, decimal> Rates { get; set; }
        }

        // override للـ abstract member في الـ abstract class
        public override string SearchPattern => "*.json";

        // override للـ abstract member في الـ abstract class
        protected override DailyRates Parse(string content)
        {
            RateFileContent file = Deserialize(content);

            if (file == null)
            {
                throw new RateFileException("الملف فارغ.");
            }

            DateTime date;
            bool validDate = DateTime.TryParseExact(
                file.Date, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

            // النطاق يمنع تواريخ لا يقبلها DateTimePicker مثل السنة 0001
            if (!validDate || date.Year < 1900 || date.Year > 2100)
            {
                throw new RateFileException("التاريخ غير صحيح، والصيغة المطلوبة yyyy-MM-dd.");
            }

            if (file.Base != DailyRates.BaseCurrency)
            {
                throw new RateFileException("العملة المرجعية يجب أن تكون USD.");
            }

            // بقية التحقق (الأسعار الموجبة والدولار = 1) داخل DailyRates
            return new DailyRates(date, file.Rates);
        }

        // deserialization: تحويل نص JSON إلى object
        private static RateFileContent Deserialize(string content)
        {
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                return serializer.Deserialize<RateFileContent>(content);
            }
            catch (Exception ex)
            {
                // نلتقط Exception العام هنا لأن المكتبة ترمي أنواعاً مختلفة
                // حسب شكل الخطأ: نص تالف، أو قيمة ليست رقماً، أو رقم كبير جداً
                throw new RateFileException("محتوى الملف ليس JSON صالحاً بالشكل المطلوب.", ex);
            }
        }
    }
}
