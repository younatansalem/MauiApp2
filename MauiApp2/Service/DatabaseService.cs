using SQLite;
using IsraeliBasketballApp.Models;

namespace IsraeliBasketballApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "BasketballDB.db3");

            _database = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitDBAsync()
        {
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Team>();
            await _database.CreateTableAsync<Player>();
            await _database.CreateTableAsync<Game>();
        }

    }
}
