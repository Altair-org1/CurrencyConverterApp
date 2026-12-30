// IAuthenticationService.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.7
// المصطلحات: interface
namespace CurrencyConverterApp.Services
{
    public interface IAuthenticationService
    {
        bool Login(string userName, string password);
    }
}
