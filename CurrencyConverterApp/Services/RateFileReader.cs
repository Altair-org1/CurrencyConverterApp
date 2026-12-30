// RateFileReader.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.4 و13.7 و13.10
// المصطلحات: abstract class, abstract method, try block, catch block, exception filter, InnerException
using System;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // abstract class: يعرّف خطوات قراءة أي ملف أسعار.
    // فتح الملف مشترك هنا، أما تفسير المحتوى فيتركه لكل derived class.
    public abstract class RateFileReader
    {
        // نمط أسماء الملفات التي يدعمها القارئ، مثل *.json
        public abstract string SearchPattern { get; }

        // abstract method: كل derived class يكتب طريقته في تفسير المحتوى
        protected abstract DailyRates Parse(string content);

        // method مشتركة لكل الـ derived classes: تفتح الملف ثم تستدعي Parse
        public DailyRates Read(string path)
        {
            try
            {
                string content = File.ReadAllText(path);
                return Parse(content);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // exception filter: الشرط when يحدد أي استثناءات نلتقطها هنا
                throw new RateFileException("تعذر فتح الملف، أو لا توجد صلاحية لقراءته.", ex);
            }
            catch (ArgumentException ex)
            {
                // أخطاء التحقق القادمة من DailyRates
                throw new RateFileException(ex.Message, ex);
            }
        }
    }
}
