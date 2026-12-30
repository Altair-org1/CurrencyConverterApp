// FavoritesService.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 9.4
// المصطلحات: generic collection List<T>, private instance variable
using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    // الأزواج المفضلة في الذاكرة فقط. Item1 = من عملة، Item2 = إلى عملة.
    public class FavoritesService
    {
        // private instance variables
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        // expression-bodied property
        public IReadOnlyList<Tuple<string, string>> Pairs => pairs;

        // يرجع false إذا كان الزوج محفوظاً من قبل.
        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);

            // Contains يستخدم Equals، و Tuple يقارن القيم وليس المراجع
            if (pairs.Contains(pair))
            {
                return false;
            }

            pairs.Add(pair);
            return true;
        }

        // حذف زوج، ويرجع false إذا لم يوجد
        public bool Remove(Tuple<string, string> pair)
        {
            return pairs.Remove(pair);
        }

        // مسح كل الأزواج عند انتهاء الجلسة
        public void Clear()
        {
            pairs.Clear();
        }
    }
}
