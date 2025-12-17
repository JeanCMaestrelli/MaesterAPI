using Dapper;
using MaesterAPI.Models;
using Npgsql;
using System.Data;

namespace MaesterAPI.Repository
{
    public class DependentesRepository
    {
        private readonly string? _connectionString;

        public DependentesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<IEnumerable<DependenteMdl>> GetDependentesByCadastroIdAsync(int cadastroId)
        {
            using var conn = Connection;
            conn.Open();

            string sql = "SELECT * FROM Dependentes WHERE CadastroId = @CadastroId";
            return await conn.QueryAsync<DependenteMdl>(sql, new { CadastroId = cadastroId });
        }

        public async Task<ResponseDtoWithData<int>> InsertDependenteAsync(DependenteMdl dependente, int cadastroId)
        {
            var response = new ResponseDtoWithData<int>();

            try
            {
                using var conn = Connection;
                conn.Open();

                string sql = @"INSERT INTO Dependentes 
                               (CadastroId, Nome, Cpf, DataNascimento, Sexo, EstadoCivil, GrauParentesco)
                               VALUES 
                               (@CadastroId, @Nome, @Cpf, @DataNascimento, @Sexo, @EstadoCivil, @GrauParentesco)
                               RETURNING Id";

                int id = await conn.ExecuteScalarAsync<int>(sql, new
                {
                    CadastroId = cadastroId,
                    dependente.Nome,
                    dependente.Cpf,
                    dependente.DataNascimento,
                    dependente.Sexo,
                    dependente.EstadoCivil,
                    dependente.GrauParentesco
                });

                response.IsOk = true;
                response.Data = new List<int> { id };
            }
            catch (Exception ex)
            {
                response.IsOk = false;
                response.Error = ex.Message;
            }

            return response;
        }

        public async Task<ResponseDto> DeleteDependenteAsync(int id)
        {
            var response = new ResponseDto();

            try
            {
                using var conn = Connection;
                conn.Open();

                string sql = "DELETE FROM Dependentes WHERE Id=@Id";
                int rows = await conn.ExecuteAsync(sql, new { Id = id });

                if (rows == 0)
                {
                    response.IsOk = false;
                    response.Error = "Dependente não encontrado";
                }
                else
                {
                    response.IsOk = true;
                }
            }
            catch (Exception ex)
            {
                response.IsOk = false;
                response.Error = ex.Message;
            }

            return response;
        }
    }
}