using Microsoft.Data.Sqlite;

namespace PROIECT_browser
{
    public sealed class BlockedLogRepository
    {
        private static readonly Lazy<BlockedLogRepository> _instance =
            new Lazy<BlockedLogRepository>(() => new BlockedLogRepository());

        public static BlockedLogRepository Instance => _instance.Value;

        private string _connectionString = string.Empty;

        private BlockedLogRepository()
        {
        }

        public void Configure(string dbPath)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                throw new ArgumentException("Calea bazei de date nu poate fi goala.", nameof(dbPath));
            }

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath
            }.ToString();
        }

        public async Task InitializeAsync()
        {
            EnsureConfigured();

            await using SqliteConnection connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string sql = @"
                CREATE TABLE IF NOT EXISTS BlockedLogs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    BlockedAt TEXT NOT NULL,
                    Url TEXT NOT NULL,
                    Keyword TEXT NOT NULL
                );";

            await using SqliteCommand command = new SqliteCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        public async Task LogAsync(string url, string keyword)
        {
            EnsureConfigured();

            await using SqliteConnection connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string sql = @"
                INSERT INTO BlockedLogs (BlockedAt, Url, Keyword)
                VALUES (@blockedAt, @url, @keyword);";

            await using SqliteCommand command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@blockedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@url", url);
            command.Parameters.AddWithValue("@keyword", keyword);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<BlockedLogEntry>> GetAllAsync()
        {
            EnsureConfigured();

            List<BlockedLogEntry> entries = new List<BlockedLogEntry>();

            await using SqliteConnection connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            const string sql = @"
                SELECT Id, BlockedAt, Url, Keyword
                FROM BlockedLogs
                ORDER BY Id DESC;";

            await using SqliteCommand command = new SqliteCommand(sql, connection);
            await using SqliteDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                entries.Add(new BlockedLogEntry
                {
                    Id = reader.GetInt32(0),
                    BlockedAt = reader.GetString(1),
                    Url = reader.GetString(2),
                    Keyword = reader.GetString(3)
                });
            }

            return entries;
        }

        private void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("BlockedLogRepository nu este configurat.");
            }
        }
    }
}