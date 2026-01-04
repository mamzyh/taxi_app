using SQLite;

namespace taxi_app
{
    public static class DBConnection
    {
        // Database filename
        public const string DatabaseFilename = "taxi.db3";

        // Database flags
        public const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite | // Open the database for reading and writing
            SQLiteOpenFlags.Create |    // Create the database if it doesn't exist
            SQLiteOpenFlags.SharedCache; // Enable shared cache for better performance

        // Database path
        public static string DatabasePath
        {
            get
            {
                // Get the local application data folder
                var basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(basePath, DatabaseFilename);
            }
        }
    }
}