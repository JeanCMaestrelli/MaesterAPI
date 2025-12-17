using Dapper;
using MaesterAPI.Models;
using Npgsql;
using System.Data;

namespace MaesterAPI.Repository
{
    public class ImagensRepository
    {
        private readonly string _connectionString;

        public ImagensRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(config), "Connection string não encontrada.");
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<ResponseDtoWithData<ImagemMdl>> GetImagensByCadastroIdAsync(int cadastroId)
        {
            try
            {
                using var conn = Connection;
                conn.Open();

                const string sql = @"
                SELECT Id, CadastroId, Tipo, Arquivo, DataUpload
                FROM Imagens
                WHERE CadastroId = @CadastroId
                ORDER BY Tipo;";

                var imagens = await conn.QueryAsync<ImagemMdl>(sql, new { CadastroId = cadastroId });

                return new ResponseDtoWithData<ImagemMdl>
                {
                    IsOk = true,
                    Data = imagens.ToList()
                };
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<ImagemMdl>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public async Task<ResponseDto> InsertImagemAsync(int cadastroId, string tipo, byte[] arquivo)
        {
            try
            {
                using var conn = Connection;
                conn.Open();

                const string sql = @"
            INSERT INTO Imagens (CadastroId, Tipo, Arquivo)
            VALUES (@CadastroId, @Tipo, @Arquivo);
        ";

                await conn.ExecuteAsync(sql, new
                {
                    CadastroId = cadastroId,
                    Tipo = tipo,
                    Arquivo = arquivo
                });

                return new ResponseDto { IsOk = true };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public async Task<ResponseDto> DeleteImagemAsync(int id)
        {
            try
            {
                using var conn = Connection;
                conn.Open();

                const string sql = "DELETE FROM Imagens WHERE Id = @Id";

                await conn.ExecuteAsync(sql, new { Id = id });

                return new ResponseDto
                {
                    IsOk = true
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}