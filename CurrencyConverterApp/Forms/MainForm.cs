// MainForm.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 12.3 و14.3 و14.6 و21.9
// المصطلحات: polymorphism, event handler, Panel, delegate, statement lambda
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    // النافذة الرئيسية: قائمة جانبية ومنطقة تعرض شاشة واحدة في كل مرة.
    public partial class MainForm : Form
    {
        // constants
        private const int ExpandedWidth = 200;
        private const int CollapsedWidth = 60;

        // private instance variables
        private readonly AppServices services;
        private readonly Dictionary<Button, string> icons;
        private readonly Dictionary<Button, string> captions;

        // private instance variables
        private BaseContentForm currentPage;
        private bool collapsed;

        // true إذا أُغلقت النافذة بسبب تسجيل الخروج وليس بزر الإغلاق.
        public bool LogoutRequested { get; private set; }

        // constructor
        public MainForm(AppServices services)
        {
            InitializeComponent();
            this.services = services;

            this.icons = new Dictionary<Button, string>
            {
                [menuButton] = "☰",
                [homeButton] = "⌂",
                [ratesButton] = "$",
                [converterButton] = "⇄",
                [favoritesButton] = "★",
                [historyButton] = "↗",
                [logoutButton] = "✕"
            };

            this.captions = new Dictionary<Button, string>();
            foreach (Button button in this.icons.Keys)
            {
                this.captions.Add(button, button.Text);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = AppTheme.Blue;
                button.BackColor = AppTheme.Navy;
                button.ForeColor = Color.White;
                button.Cursor = Cursors.Hand;
            }

            UpdateSidebar();
        }

        // event handler
        private void MainForm_Load(object sender, EventArgs e)
        {
            OpenPage(new HomeForm(), homeButton);
        }

        // event handler
        private void menuButton_Click(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            UpdateSidebar();
        }

        // event handler
        private void homeButton_Click(object sender, EventArgs e)
        {
            OpenPage(new HomeForm(), homeButton);
        }

        // event handler
        private void ratesButton_Click(object sender, EventArgs e)
        {
            OpenPage(new RatesForm(services.Archive, services.Importer), ratesButton);
        }

        // event handler
        private void converterButton_Click(object sender, EventArgs e)
        {
            OpenConverter();
        }

        // event handler
        private void favoritesButton_Click(object sender, EventArgs e)
        {
            FavoritesForm page = new FavoritesForm(services.Favorites);
            page.PairSelected += FavoritesForm_PairSelected;
            OpenPage(page, favoritesButton);
        }

        // event handler
        private void historyButton_Click(object sender, EventArgs e)
        {
            OpenPage(new HistoryForm(services.Archive, services.Analyzer), historyButton);
        }

        // event handler
        private void logoutButton_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        // event handler
        private void FavoritesForm_PairSelected(object sender, PairSelectedEventArgs e)
        {
            // BeginInvoke يؤجل فتح الشاشة حتى ينتهي حدث النقر المزدوج،
            // لأن فتحها يحذف شاشة المفضلة والجدول الذي ما زال ينفذ الحدث
            BeginInvoke(new Action(() =>
            {
                ConverterForm converter = OpenConverter();
                converter.SelectPair(e.From, e.To);
            }));
        }

        // فتح شاشة التحويل وإرجاعها للمستدعي
        private ConverterForm OpenConverter()
        {
            ConverterForm page = new ConverterForm(
                services.Archive, services.Converter, services.Favorites);
            OpenPage(page, converterButton);
            return page;
        }

        // يعرض Form داخل Panel. المعامل من نوع الـ base class، فيقبل أي derived class (polymorphism).
        private void OpenPage(BaseContentForm page, Button navigationButton)
        {
            BaseContentForm previous = currentPage;
            currentPage = page;

            page.TopLevel = false;        // ليست نافذة مستقلة، بل عنصر داخل اللوحة
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            page.Show();
            page.BringToFront();
            page.RefreshData();           // تُنفذ نسخة الشاشة الفعلية

            if (previous != null)
            {
                contentPanel.Controls.Remove(previous);
                previous.Dispose();       // تحرير الذاكرة
            }

            HighlightButton(navigationButton);
        }

        // تلوين زر الشاشة الحالية
        private void HighlightButton(Button active)
        {
            foreach (Button button in icons.Keys)
            {
                button.BackColor = button == active ? AppTheme.Blue : AppTheme.Navy;
            }
        }

        // طي القائمة الجانبية أو توسيعها
        private void UpdateSidebar()
        {
            sidebarPanel.Width = collapsed ? CollapsedWidth : ExpandedWidth;

            foreach (Button button in icons.Keys)
            {
                if (collapsed)
                {
                    button.Text = icons[button];
                    button.TextAlign = ContentAlignment.MiddleCenter;
                }
                else
                {
                    button.Text = $"{icons[button]}  {captions[button]}";
                    // مع RightToLeft = Yes تظهر MiddleLeft على اليمين
                    button.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
        }
    }
}
