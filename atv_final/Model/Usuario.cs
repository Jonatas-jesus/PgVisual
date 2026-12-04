namespace atv_final.Model
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Login { get; set; } = string.Empty;

        public string SenhaHash { get; set; } = string.Empty;

        public string Perfil { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; }
    }
}
