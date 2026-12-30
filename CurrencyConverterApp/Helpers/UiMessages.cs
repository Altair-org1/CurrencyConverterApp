// UiMessages.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.9 و14.2
// المصطلحات: static method, class MessageBox
using System.Windows.Forms;

namespace CurrencyConverterApp.Helpers
{
    // رسائل بتنسيق عربي من اليمين لليسار.
    public static class UiMessages
    {
        // constants
        private const string Title = "نظام تحويل العملات";

        // LRM: رمز غير مرئي يمنع انقلاب التاريخ عند كتابته بعد نص عربي
        private const string LeftToRightMark = "\u200E";

        // static method: رسالة معلومات
        public static void Info(IWin32Window owner, string text)
        {
            Show(owner, text, MessageBoxIcon.Information);
        }

        // static method: رسالة تنبيه
        public static void Warning(IWin32Window owner, string text)
        {
            Show(owner, text, MessageBoxIcon.Warning);
        }

        // إحاطة النص برمز LRM حتى يظهر من اليسار لليمين
        public static string Ltr(string text)
        {
            return LeftToRightMark + text + LeftToRightMark;
        }

        // method خاصة مشتركة بين Info و Warning
        private static void Show(IWin32Window owner, string text, MessageBoxIcon icon)
        {
            MessageBox.Show(owner, text, Title, MessageBoxButtons.OK, icon,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
