// HistoryAnalyzer.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 9.4 و10.7
// المصطلحات: composition, generic collection List<T>, throw statement
using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يستخرج أسعار عملة خلال فترة. الأيام الناقصة تُترك ناقصة ولا نخترع لها قيماً.
    public class HistoryAnalyzer
    {
        // private instance variables
        private readonly RateArchive archive;

        // constructor
        public HistoryAnalyzer(RateArchive archive)
        {
            this.archive = archive;
        }

        // جمع نقاط العملة خلال الفترة في List<RatePoint>
        public HistoryResult Analyze(string code, DateTime startDate, DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException("تاريخ البداية يجب أن يسبق تاريخ النهاية أو يساويه.");
            }

            List<RatePoint> points = new List<RatePoint>();

            foreach (DailyRates day in archive.GetRange(startDate, endDate))
            {
                if (day.Contains(code))
                {
                    points.Add(new RatePoint(day.Date, day.GetRate(code)));
                }
            }

            return new HistoryResult(points);
        }
    }
}
