// RateFileException.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 13.8
// المصطلحات: user-defined exception class, parameterless constructor, base-class constructor
using System;

namespace CurrencyConverterApp.Services
{
    // user-defined exception class خاص بملفات الأسعار، رسالته مفهومة ويمكن عرضها للمستخدم.
    public class RateFileException : Exception
    {
        // three constructors كما يوصي الكتاب لأي user-defined exception class
        public RateFileException() : base("تعذرت قراءة ملف الأسعار.")
        {
        }

        // constructor
        public RateFileException(string message) : base(message)
        {
        }

        // constructor
        public RateFileException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
