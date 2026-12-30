// Program.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.9 و13.6
// المصطلحات: method Main, using statement, static method
using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // تنسيق ثابت للأرقام والتواريخ مهما كانت لغة ويندوز
            Application.CurrentCulture = CultureInfo.InvariantCulture;

            AppServices services = new AppServices();
            LoadBundledFiles(services);

            // كل دورة = جلسة: دخول ثم الشاشة الرئيسية. تسجيل الخروج يبدأ دورة جديدة
            while (ShowLogin(services) && ShowMain(services))
            {
                services.Favorites.Clear();
            }
        }

        // static method: تحميل ملفات JSON المرفقة عند بدء التشغيل
        private static void LoadBundledFiles(AppServices services)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            ImportResult result = services.Importer.ImportFolder(folder);

            if (result.Errors.Count > 0)
            {
                UiMessages.Warning(null, "تعذر تحميل بعض ملفات الأسعار:" + Environment.NewLine
                    + string.Join(Environment.NewLine, result.Errors));
            }
        }

        // يرجع true عند نجاح الدخول، و false إذا أُغلقت النافذة.
        private static bool ShowLogin(AppServices services)
        {
            using (LoginForm login = new LoginForm(services.Authentication))
            {
                return login.ShowDialog() == DialogResult.OK;
            }
        }

        // يرجع true إذا اختار المستخدم تسجيل الخروج، و false إذا أغلق البرنامج.
        private static bool ShowMain(AppServices services)
        {
            using (MainForm main = new MainForm(services))
            {
                main.ShowDialog();
                return main.LogoutRequested;
            }
        }
    }
}
