// PairSelectedEventArgs.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 11.2 و14.3.3
// المصطلحات: derived class, getter-only auto-implemented property
using System;

namespace CurrencyConverterApp.Forms
{
    // البيانات المرسلة مع حدث اختيار زوج من المفضلة.
    public class PairSelectedEventArgs : EventArgs
    {
        // getter-only auto-implemented property
        public string From { get; }
        public string To { get; }

        // constructor
        public PairSelectedEventArgs(string from, string to)
        {
            From = from;
            To = to;
        }
    }
}
