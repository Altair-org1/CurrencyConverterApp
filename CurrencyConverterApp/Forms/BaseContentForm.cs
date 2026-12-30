// BaseContentForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.3 و15.13
// المصطلحات: base class, visual inheritance, virtual method
using System;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    // الأساس المشترك للشاشات التي تظهر داخل النافذة الرئيسية.
    // visual inheritance: كل derived class ترث الخط والألوان واتجاه اليمين لليسار من هنا.
    public partial class BaseContentForm : Form
    {
        // parameterless constructor
        public BaseContentForm()
        {
            InitializeComponent();
        }

        // polymorphism عن طريق virtual method: تستدعيها MainForm لأي شاشة بعد فتحها،
        // وكل شاشة تعيد تعريفها لتحميل بياناتها الخاصة.
        public virtual void RefreshData()
        {
        }

        // override للـ virtual method في الـ base class
        protected override void OnLoad(EventArgs e)
        {
            AppTheme.Apply(this);
            base.OnLoad(e);
        }
    }
}
