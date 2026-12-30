// RateArchive.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 9.5 و10.7 و21.2
// المصطلحات: SortedList<K,V>, LINQ query, range variable, where clause, expression-bodied property
using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // أرشيف الأسعار في الذاكرة. SortedList يبقي الأيام مرتبة حسب التاريخ تلقائياً.
    public class RateArchive
    {
        // private instance variables
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();

        // كل التواريخ المتاحة من الأقدم إلى الأحدث.
        public List<DateTime> Dates => days.Keys.ToList();

        // أحدث يوم متاح، أو null إذا كان الأرشيف فارغاً.
        public DailyRates Latest => days.Count == 0 ? null : days.Values[days.Count - 1];

        // يضيف يوماً جديداً، أو يستبدل أسعار اليوم إذا كان موجوداً.
        public void AddOrUpdate(DailyRates day)
        {
            days[day.Date] = day;
        }

        // أسعار يوم محدد، أو null إذا لم يوجد
        public DailyRates GetDay(DateTime date)
        {
            DailyRates day;
            return days.TryGetValue(date.Date, out day) ? day : null;
        }

        // LINQ query يرجع الأيام الواقعة داخل الفترة.
        public List<DailyRates> GetRange(DateTime startDate, DateTime endDate)
        {
            var selectedDays =
                from day in days.Values
                where day.Date >= startDate.Date && day.Date <= endDate.Date
                select day;

            return selectedDays.ToList();
        }

        // كل رموز العملات الظاهرة في أي يوم، دون تكرار.
        public List<string> GetAllCodes()
        {
            var allCodes =
                from day in days.Values
                from code in day.Codes
                select code;

            return allCodes.Distinct().ToList();
        }
    }
}
