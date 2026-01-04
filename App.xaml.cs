using Microsoft.Maui.Controls;

namespace taxi_app
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }

        public App()
        {
            InitializeComponent();

            // Hardcode database path (platform-specific)
            string dbPath = "taxi.db"; // Default path (adjust for each platform)
#if ANDROID
            dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "taxi.db");
#elif IOS
            dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "..", "Library", "taxi.db");
#endif

            Database = new DatabaseService(dbPath);

            // Set NavigationPage as the main page
            MainPage = new NavigationPage(new WelcomePage());
        }
    }
}