
using Microsoft.Data.Sqlite;

namespace OrderTracker.Data
{
    public enum DatabaseMode
    {
        Production,
        Testing
    }

    
    public static class DatabaseManager
    {
        private static readonly string DatabaseFolder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "OrderTracker"
            );

        // Default menggunakan database testing
        public static DatabaseMode Mode { get; set; } =
            DatabaseMode.Production;

        public static string DatabasePath =>
            Path.Combine(
                DatabaseFolder,
                Mode == DatabaseMode.Production
                    ? "ordertracker_test.db"
                    : "ordertracker.db"

            );

        public static string DatabaseName => Path.GetFileName(DatabasePath);

        public static string DatabaseLocation => Path.GetDirectoryName(DatabasePath) ?? string.Empty;
        public static string DatabaseExtension => Path.GetExtension(DatabasePath);
        public static void SwitchDatabase(DatabaseMode mode)
        {
            Mode = mode;
            Initialize();
        }

        public static bool IsConnected()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void BackupDatabase(string destinationPath)
        {
            using var source = GetConnection();
            using var backup = new SqliteConnection(
                $"Data Source={destinationPath}");

            source.Open();
            backup.Open();

            source.BackupDatabase(backup);
        }
        public static void RestoreDatabase(string sourcePath)
        {
            using var source = new SqliteConnection(
                $"Data Source={sourcePath};Mode=ReadOnly");

            using var destination = GetConnection();

            source.Open();
            destination.Open();

            source.BackupDatabase(destination);
        }
        private static readonly string MigrationFolder =
            Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Migrations"
            );

        public static SqliteConnection GetConnection()
        {
            var connectionString =
                new SqliteConnectionStringBuilder
                {
                    DataSource = DatabasePath,
                    Mode = SqliteOpenMode.ReadWriteCreate,
                    ForeignKeys = true
                }.ToString();

            return new SqliteConnection(connectionString);
        }

        public static void Initialize()
        {
            Directory.CreateDirectory(DatabaseFolder);

            using var connection = GetConnection();
            connection.Open();

            // Membuat tabel pencatat versi database
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS SchemaVersion
                    (
                        Version INTEGER PRIMARY KEY,
                        AppliedAt TEXT NOT NULL
                    );
                ";

                command.ExecuteNonQuery();
            }

            // Membaca versi database saat ini
            int currentVersion;

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT COALESCE(MAX(Version), 0)
                    FROM SchemaVersion;
                ";

                currentVersion = Convert.ToInt32(
                    command.ExecuteScalar()
                );
            }

            // Daftar migration
            var migrations = new[]
            {
                new
                {
                    Version = 1,
                    FileName = "001_InitialSchema.sql"
                },
                new
                {
                    Version = 2,
                    FileName = "002_FixDeletedItemRestore.sql"
                },
                new
                {
                    Version = 3,
                    FileName = "003_UpdateOrderArrivalRules.sql"
                }
            };

            // Menjalankan migration yang belum diterapkan
            foreach (var migration in migrations)
            {
                if (migration.Version <= currentVersion)
                    continue;

                string migrationPath = Path.Combine(
                    MigrationFolder,
                    migration.FileName
                );

                if (!File.Exists(migrationPath))
                {
                    throw new FileNotFoundException(
                        $"Migration tidak ditemukan: {migration.FileName}",
                        migrationPath
                    );
                }

                string migrationSql =
                    File.ReadAllText(migrationPath);

                using var transaction =
                    connection.BeginTransaction();

                using var migrationCommand =
                    connection.CreateCommand();

                migrationCommand.Transaction = transaction;
                migrationCommand.CommandText = migrationSql;
                migrationCommand.ExecuteNonQuery();

                using var versionCommand =
                    connection.CreateCommand();

                versionCommand.Transaction = transaction;
                versionCommand.CommandText = @"
                    INSERT INTO SchemaVersion
                    (Version, AppliedAt)
                    VALUES
                    (@Version, @AppliedAt);
                ";

                versionCommand.Parameters.AddWithValue(
                    "@Version",
                    migration.Version
                );

                versionCommand.Parameters.AddWithValue(
                    "@AppliedAt",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                );

                versionCommand.ExecuteNonQuery();

                transaction.Commit();
            }
        }
    }
}
