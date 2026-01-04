using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace taxi_app
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<User>().Wait();
            _database.CreateTableAsync<Ride>().Wait();
        }

        // User Operations
        public Task<List<User>> GetUsersAsync()
        {
            return _database.Table<User>().ToListAsync();
        }

        public Task<int> SaveUserAsync(User user)
        {
            return _database.InsertAsync(user);
        }

        // Ride Operations
        public Task<List<Ride>> GetRidesAsync()
        {
            return _database.Table<Ride>().ToListAsync();
        }

        public Task<int> SaveRideAsync(Ride ride)
        {
            return _database.InsertAsync(ride);
        }
    }
}