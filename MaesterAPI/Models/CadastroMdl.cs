namespace MaesterAPI.Models
{
    public class CadastroMdl
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Email { get; set; } = "";
        public string Celular { get; set; } = "";
        public string Rg { get; set; } = "";
        public string Cpf { get; set; } = "";
        public string Endereco { get; set; } = "";
        public string Complemento { get; set; } = "";
        public DateTime? DataNascimento { get; set; }
        public DateTime? DataCadastro { get; set; } = DateTime.Now;
        public DateTime? DataResposta { get; set; }
        public List<DependenteMdl> Dependentes { get; set; } = new();
        public bool Respondido { get; set; }
        public string fotoCnh { get; set; } = "";
        public string fotoRg { get; set; } = "";
        public string fotoCpf { get; set; } = "";
        public string fotoComprovante { get; set; } = "";
        

    }

    public class DependenteMdl
    {
        public int Id { get; set; }
        public int CadastroId { get; set; }
        public string Nome { get; set; } = "";
        public string Cpf { get; set; } = "";
        public DateTime DataNascimento { get; set; }
        public string Sexo { get; set; } = "";
        public string EstadoCivil { get; set; } = "";
        public string GrauParentesco { get; set; } = "";

    }
}
