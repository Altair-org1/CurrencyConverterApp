// ImportResult.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 4.7 و13.9.3
// المصطلحات: auto-implemented property, nullable type, private set accessor
using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    // ملخص عملية تحميل مجموعة ملفات: كم ملفاً نجح، وما أخطاء الباقي.
    public class ImportResult
    {
        // private instance variables
        private readonly List<string> errors = new List<string>();

        // auto-implemented property
        public int SuccessCount { get; private set; }
        public DateTime? LastImportedDate { get; private set; }

        // expression-bodied property
        public IReadOnlyList<string> Errors => errors;

        // تسجيل ملف نجح تحميله
        public void AddSuccess(DateTime date)
        {
            SuccessCount++;
            LastImportedDate = date;
        }

        // تسجيل رسالة خطأ لملف فشل تحميله
        public void AddError(string message)
        {
            errors.Add(message);
        }
    }
}
