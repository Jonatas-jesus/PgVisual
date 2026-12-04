
using atv_final.DAO;
using atv_final.Model;
using atv_final.Utils;

namespace atv_final.Controller
{
    public class UsuarioController
    {
        private readonly UsuarioDAO _usuarioDAO = new();

        public Usuario? Autenticar(string login, string senha)
        {
            // Validação dos campos obrigatórios
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new ArgumentException(
                    "Informe o login.");
            }

            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new ArgumentException(
                    "Informe a senha.");
            }

            // Consulta o usuário no banco
            Usuario? usuario =
                _usuarioDAO.BuscarPorLogin(login.Trim());

            // Verifica se o usuário existe e está ativo
            if (usuario == null || !usuario.Ativo)
            {
                return null;
            }

            // Valida a senha informada
            bool senhaValida = SenhaHelper.VerificarSenha(
                senha,
                usuario.SenhaHash
            );

            if (!senhaValida)
            {
                return null;
            }

            // Não encaminha o hash para a interface
            usuario.SenhaHash = string.Empty;

            // Retorna o usuário autenticado
            return usuario;
        }
    }
}
