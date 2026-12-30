// FixedAuthenticationService.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.7
// المصطلحات: interface implementation, constant
namespace CurrencyConverterApp.Services
{
    // بيانات دخول ثابتة لأغراض تعليمية فقط كما تطلب وثيقة المشروع.
    public class FixedAuthenticationService : IAuthenticationService
    {
        // constants
        private const string ValidUserName = "Admin";
        private const string ValidPassword = "123";

        // interface implementation: مقارنة القيم مع الـ constants
        public bool Login(string userName, string password)
        {
            return userName == ValidUserName && password == ValidPassword;
        }
    }
}
