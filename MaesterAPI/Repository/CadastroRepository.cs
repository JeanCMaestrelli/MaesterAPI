using Dapper;
using MaesterAPI.Models;
using Npgsql;
using System.Data;

namespace MaesterAPI.Repository
{
    public class CadastroRepository
    {
        private readonly string? _connectionString;

        public CadastroRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<ResponseDtoWithData<CadastroMdl>> GetAllAsync()
        {
            try
            {
                using var conn = Connection;
                string sql = "SELECT * FROM Cadastros";
                var result = await conn.QueryAsync<CadastroMdl>(sql);

                return new ResponseDtoWithData<CadastroMdl>
                {
                    IsOk = true,
                    Data = result.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<CadastroMdl>
                {
                    IsOk = false,
                    Error = $"Erro ao buscar cadastros: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDtoWithData<CadastroMdl>> GetByIdAsync(int id)
        {
            var response = new ResponseDtoWithData<CadastroMdl>();

            try
            {
                using var conn = Connection;

                var sql = @"SELECT * FROM Cadastros WHERE Id=@Id;
                    SELECT * FROM Dependentes WHERE CadastroId=@Id;";

                using var multi = await conn.QueryMultipleAsync(sql, new { Id = id });

                var cadastro = await multi.ReadFirstOrDefaultAsync<CadastroMdl>();

                if (cadastro == null)
                {
                    response.IsOk = false;
                    response.Error = "Cadastro não encontrado";
                    response.Data = null;
                    return response;
                }

                cadastro.Dependentes = (await multi.ReadAsync<DependenteMdl>()).ToList();

                response.IsOk = true;
                response.Data = new List<CadastroMdl> { cadastro };
                return response;
            }
            catch (Exception ex)
            {
                response.IsOk = false;
                response.Error = ex.Message;
                response.Data = null;
                return response;
            }
        }

        public async Task<ResponseDtoWithData<int>> InsertAsync(CadastroMdl cadastro)
        {
            try
            {
                using var conn = Connection;
                string sql = @"INSERT INTO Cadastros 
                               (Nome, Email, Celular, Rg, Cpf, Endereco, Complemento, DataNascimento, DataCadastro) 
                               VALUES (@Nome, @Email, @Celular, @Rg, @Cpf, @Endereco, @Complemento, @DataNascimento, @DataCadastro)
                               RETURNING Id";

                var id = await conn.ExecuteScalarAsync<int>(sql, cadastro);

                return new ResponseDtoWithData<int>
                {
                    IsOk = true,
                    Data = new List<int> { id }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<int>
                {
                    IsOk = false,
                    Error = $"Erro ao inserir cadastro: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto> UpdateAsync(CadastroMdl cadastro)
        {

            using var conn = Connection;
            conn.Open(); //sem isso, BeginTransaction trava dapper nao sabe abrir
            using var tran = conn.BeginTransaction();

            try
            {
                
                // Atualiza cadastro
                string sqlCadastro = @"UPDATE Cadastros SET 
                                Nome=@Nome, Email=@Email, Celular=@Celular, Rg=@Rg, Cpf=@Cpf,
                                Endereco=@Endereco, Complemento=@Complemento,
                                DataNascimento=@DataNascimento, DataResposta=@DataResposta, Respondido=@Respondido
                               WHERE Id=@Id";

                await conn.ExecuteAsync(sqlCadastro, cadastro, tran);

                // Remove dependentes antigos
                await conn.ExecuteAsync(
                    "DELETE FROM Dependentes WHERE CadastroId=@Id",
                    new { cadastro.Id },
                    tran
                );

                // Insere dependentes novos
                string sqlDep = @"INSERT INTO Dependentes 
                         (CadastroId, Nome, Cpf, Sexo, EstadoCivil, GrauParentesco, DataNascimento)
                         VALUES 
                         (@CadastroId, @Nome, @Cpf, @Sexo, @EstadoCivil, @GrauParentesco, @DataNascimento)";

                foreach (var dep in cadastro.Dependentes)
                {
                    dep.CadastroId = cadastro.Id;
                    await conn.ExecuteAsync(sqlDep, dep, tran);
                }

                tran.Commit();
                return new ResponseDto { IsOk = true };
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new ResponseDto { IsOk = false, Error = ex.Message };
            }

        }
        //Error = $"Erro ao atualizar cadastro Id={cadastro.Id}: {ex.Message}"
        public async Task<ResponseDto> DeleteAsync(int id)
        {
            try
            {
                using var conn = Connection;
                string sql = "DELETE FROM Cadastros WHERE Id=@Id";
                await conn.ExecuteAsync(sql, new { Id = id });

                return new ResponseDto { IsOk = true };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsOk = false,
                    Error = $"Erro ao excluir cadastro Id={id}: {ex.Message}"
                };
            }
        }
    }
}