using Dapper;
using Npgsql;
using System.Data;

namespace MaesterAPI.Migration
{
    public static class MigrationRunner
    {
        public static void ApplyMigrations(string connectionString)
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            //garante tabela de histórico
            conn.Execute(@"
                CREATE TABLE IF NOT EXISTS __MigrationsHistory (
                    Id SERIAL PRIMARY KEY,
                    ScriptName VARCHAR(200) NOT NULL UNIQUE,
                    AppliedOn TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                );
            ");

            //busca scripts já aplicados
            var applied = conn.Query<string>(
                "SELECT ScriptName FROM __MigrationsHistory"
            ).ToHashSet();

            //garante que a pasta existe
            if (!Directory.Exists("Migrations"))
                Directory.CreateDirectory("Migrations");

            //executa scripts em ordem
            foreach (var file in Directory.GetFiles("Migrations", "*.sql").OrderBy(f => f))
            {
                var scriptName = Path.GetFileName(file);

                //ignora scripts já aplicados
                if (applied.Contains(scriptName))
                    continue;

                var sql = File.ReadAllText(file);

                using var tran = conn.BeginTransaction();
                try
                {
                    //executa múltiplos comandos no mesmo arquivo
                    conn.Execute(sql, transaction: tran);

                    //registra no histórico
                    conn.Execute(
                        "INSERT INTO __MigrationsHistory (ScriptName) VALUES (@ScriptName)",
                        new { ScriptName = scriptName },
                        transaction: tran
                    );

                    tran.Commit();

                    Console.WriteLine($"Migration aplicada: {scriptName}");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    Console.WriteLine($"Erro ao aplicar migration {scriptName}: {ex.Message}");
                    throw; // impede startup com banco inconsistente
                }
            }
        }
    }
}
