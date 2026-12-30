// LoginForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 14.3 و14.5
// المصطلحات: event handler, event sender, TextBox, Button
using System;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        // private instance variables
        private readonly IAuthenticationService authentication;

        // constructor
        public LoginForm(IAuthenticationService authentication)
        {
            InitializeComponent();
            this.authentication = authentication;
            AppTheme.Apply(this);
        }

        // event handler
        private void loginButton_Click(object sender, EventArgs e)
        {
            if (authentication.Login(userNameTextBox.Text.Trim(), passwordTextBox.Text))
            {
                // تعيين DialogResult يغلق النافذة ويعيد النتيجة إلى Program
                DialogResult = DialogResult.OK;
                return;
            }

            errorLabel.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
            passwordTextBox.Clear();
            passwordTextBox.Focus();
        }
    }
}
