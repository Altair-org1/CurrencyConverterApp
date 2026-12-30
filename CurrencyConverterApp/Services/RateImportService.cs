// RateImportService.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.7 و13.3 و17.9
// المصطلحات: composition, foreach statement, exception handling, class Directory
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // يقرأ الملفات ويضيف الصالح منها إلى الأرشيف. خطأ في ملف لا يوقف بقية الملفات.
    public class RateImportService
    {
        // private instance variables
        private readonly RateArchive archive;
        private readonly RateFileReader reader;

        // composition: النوع هو الـ abstract class، فيمكن تمرير أي derived class منه
        public RateImportService(RateArchive archive, RateFileReader reader)
        {
            this.archive = archive;
            this.reader = reader;
        }

        // تحميل عدة ملفات، مع try و catch لكل ملف
        public ImportResult ImportFiles(IEnumerable<string> paths)
        {
            ImportResult result = new ImportResult();

            foreach (string path in paths)
            {
                try
                {
                    DailyRates day = reader.Read(path);
                    archive.AddOrUpdate(day);
                    result.AddSuccess(day.Date);
                }
                catch (RateFileException ex)
                {
                    result.AddError($"{Path.GetFileName(path)}: {ex.Message}");
                }
            }

            return result;
        }

        // تحميل كل ملفات مجلد باستخدام class Directory
        public ImportResult ImportFolder(string folder)
        {
            if (!Directory.Exists(folder))
            {
                ImportResult missing = new ImportResult();
                missing.AddError("مجلد البيانات Data غير موجود بجانب البرنامج.");
                return missing;
            }

            return ImportFiles(Directory.GetFiles(folder, reader.SearchPattern).OrderBy(path => path));
        }
    }
}
