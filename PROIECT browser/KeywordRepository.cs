using Microsoft.Data.Sqlite;

namespace PROIECT_browser
{
    public sealed class KeywordRepository
    {
        private static readonly Lazy<KeywordRepository> _instance =
            new Lazy<KeywordRepository>(() => new KeywordRepository());

        private string _connectionString = "Data Source=blocked.db";
        private bool _isConfigured;

        private KeywordRepository()
        {
        }

        public static KeywordRepository Instance
        {
            get { return _instance.Value; }
        }

        public void Configure(string databasePath)
        {
            if (_isConfigured)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(databasePath))
            {
                databasePath = "blocked.db";
            }

            SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
            builder.DataSource = databasePath;

            _connectionString = builder.ToString();
            _isConfigured = true;
        }

        public async Task InitializeAsync()
        {
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Keywords (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
                        );";

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<List<string>> GetAllAsync()
        {
            List<string> results = new List<string>();

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT Keyword FROM Keywords ORDER BY Keyword COLLATE NOCASE;";

                    using (SqliteDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            results.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return results;
        }

        public async Task<bool> AddAsync(string keyword)
        {
            string normalized = keyword.Trim();

            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO Keywords (Keyword)
                        VALUES ($keyword);";
                    command.Parameters.AddWithValue("$keyword", normalized);

                    try
                    {
                        int rows = await command.ExecuteNonQueryAsync();
                        return rows > 0;
                    }
                    catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
                    {
                        return false;
                    }
                }
            }
        }

        public async Task<bool> DeleteAsync(string keyword)
        {
            using (SqliteConnection connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM Keywords WHERE Keyword = $keyword COLLATE NOCASE;";
                    command.Parameters.AddWithValue("$keyword", keyword);

                    int rows = await command.ExecuteNonQueryAsync();
                    return rows > 0;
                }
            }
        }
    }
}