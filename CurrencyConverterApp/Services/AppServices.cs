// AppServices.cs
// المرجع: Deitel, Visual C# How to Program, 6th ed.، الأقسام 10.7
// المصطلحات: composition, getter-only auto-implemented property
namespace CurrencyConverterApp.Services
{
    // ينشئ الخدمات مرة واحدة لتتشارك كل الشاشات نفس الأرشيف ونفس المفضلة.
    public class AppServices
    {
        // getter-only auto-implemented property
        public RateArchive Archive { get; }
        public RateImportService Importer { get; }
        public ICurrencyConverter Converter { get; }
        public FavoritesService Favorites { get; }
        public HistoryAnalyzer Analyzer { get; }
        public IAuthenticationService Authentication { get; }

        // parameterless constructor
        public AppServices()
        {
            Archive = new RateArchive();
            Importer = new RateImportService(Archive, new JsonRateFileReader());
            Converter = new UsdBasedConverter();
            Favorites = new FavoritesService();
            Analyzer = new HistoryAnalyzer(Archive);
            Authentication = new FixedAuthenticationService();
        }
    }
}
