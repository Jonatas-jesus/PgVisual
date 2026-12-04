
namespace atv_final.Model
{
    public class Categoria
    {
        public int IdCategoria { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
