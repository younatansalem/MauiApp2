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
        // משתמש
        // הוספת משתמש
        public async Task<int> AddUserAsync(User user)
        {
            await InitDBAsync();
            return await _database.InsertAsync(user);
        }

        // שליפת כל המשתמשים
        public async Task<List<User>> GetUsersAsync()
        {
            await InitDBAsync();
            return await _database.Table<User>().ToListAsync();
        }

        // שליפת משתמש לפי שם משתמש
        public async Task<User> GetUserByUsernameAsync(string username)
        {
            await InitDBAsync();

            return await _database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }

        // שליפת משתמש לפי ID
        public async Task<User> GetUserByIdAsync(int id)
        {
            await InitDBAsync();

            return await _database.Table<User>()
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        // עדכון משתמש
        public async Task<int> UpdateUserAsync(User user)
        {
            await InitDBAsync();
            return await _database.UpdateAsync(user);
        }

        // מחיקת משתמש
        public async Task<int> DeleteUserAsync(User user)
        {
            await InitDBAsync();
            return await _database.DeleteAsync(user);
        }
        
        //קבוצה 

        // הוספת קבוצה
        public async Task<int> AddTeamAsync(Team team)
        {
            await InitDBAsync();
            return await _database.InsertAsync(team);
        }

        // שליפת כל הקבוצות
        public async Task<List<Team>> GetTeamsAsync()
        {
            await InitDBAsync();
            return await _database.Table<Team>().ToListAsync();
        }

        // שליפת קבוצה לפי ID
        public async Task<Team> GetTeamByIdAsync(int id)
        {
            await InitDBAsync();

            return await _database.Table<Team>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        // עדכון קבוצה
        public async Task<int> UpdateTeamAsync(Team team)
        {
            await InitDBAsync();
            return await _database.UpdateAsync(team);
        }

        // מחיקת קבוצה
        public async Task<int> DeleteTeamAsync(Team team)
        {
            await InitDBAsync();
            return await _database.DeleteAsync(team);
        }

        // שחקן
        // הוספת שחקן
        public async Task<int> AddPlayerAsync(Player player)
        {
            await InitDBAsync();
            return await _database.InsertAsync(player);
        }

        // שליפת כל השחקנים
        public async Task<List<Player>> GetPlayersAsync()
        {
            await InitDBAsync();
            return await _database.Table<Player>().ToListAsync();
        }

        // שליפת שחקנים לפי קבוצה
        public async Task<List<Player>> GetPlayersByTeamAsync(int teamId)
        {
            await InitDBAsync();

            return await _database.Table<Player>()
                .Where(p => p.TeamId == teamId)
                .ToListAsync();
        }

        // שליפת שחקן לפי ID
        public async Task<Player> GetPlayerByIdAsync(int id)
        {
            await InitDBAsync();

            return await _database.Table<Player>()
                .Where(p => p.Id == id)
                .FirstOrDefaultAsync();
        }

        // עדכון שחקן
        public async Task<int> UpdatePlayerAsync(Player player)
        {
            await InitDBAsync();
            return await _database.UpdateAsync(player);
        }

        // מחיקת שחקן
        public async Task<int> DeletePlayerAsync(Player player)
        {
            await InitDBAsync();
            return await _database.DeleteAsync(player);
        }
        // משחק
        // הוספת משחק
        public async Task<int> AddGameAsync(Game game)
        {
            await InitDBAsync();
            return await _database.InsertAsync(game);
        }

        // שליפת כל המשחקים
        public async Task<List<Game>> GetGamesAsync()
        {
            await InitDBAsync();

            return await _database.Table<Game>()
                .OrderBy(g => g.GameDate)
                .ToListAsync();
        }

        // שליפת משחקים של קבוצה מסוימת
        public async Task<List<Game>> GetGamesByTeamAsync(int teamId)
        {
            await InitDBAsync();

            return await _database.Table<Game>()
                .Where(g => g.HomeTeamId == teamId || g.AwayTeamId == teamId)
                .ToListAsync();
        }

        // שליפת משחק לפי ID
        public async Task<Game> GetGameByIdAsync(int id)
        {
            await InitDBAsync();

            return await _database.Table<Game>()
                .Where(g => g.Id == id)
                .FirstOrDefaultAsync();
        }

        // עדכון משחק
        public async Task<int> UpdateGameAsync(Game game)
        {
            await InitDBAsync();
            return await _database.UpdateAsync(game);
        }

        // מחיקת משחק
        public async Task<int> DeleteGameAsync(Game game)
        {
            await InitDBAsync();
            return await _database.DeleteAsync(game);
        }
        //ממוצע פונקציה שמחזירה את ממוצע הנקודות של כל השחקנים
        public async Task<double> GetAveragePointsAsync()
        {
            await InitDBAsync();

            return await _database.ExecuteScalarAsync<double>(
                "SELECT AVG(PointsPerGame) FROM Player");
        }
        //מוצא את הקבוצה של השחקן 
        public async Task<Team> GetPlayerTeamAsync(int playerId)
        {
            await InitDBAsync();

            Player player = await GetPlayerByIdAsync(playerId);

            if (player == null)
            {
                return null;
            }

            return await GetTeamByIdAsync(player.TeamId);
        }
        // קבלת ממוצע הנקודות של שחקן
        public async Task<double?> GetPlayerAveragePointsAsync(int playerId)
        {
            await InitDBAsync();

            Player player = await GetPlayerByIdAsync(playerId);

            if (player == null)
            {
                return null;
            }

            return player.PointsPerGame;
        }


    }
}
