namespace MaesterAPI.Models
{
    public class ImagemMdl
    {
        public int Id { get; set; }
        public int CadastroId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public byte[] Arquivo { get; set; } = Array.Empty<byte>();
        public DateTime DataUpload { get; set; }
    }

    public class ImagemUploadDto
    {
        public int CadastroId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Base64 { get; set; } = string.Empty;
    }

}
