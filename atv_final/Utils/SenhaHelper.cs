
using System.Security.Cryptography;

namespace atv_final.Utils
{
    public static class SenhaHelper
    {
        private const int Iteracoes = 600000;
        private const int TamanhoSalt = 16;
        private const int TamanhoHash = 32;

        public static string GerarHash(string senha)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(
                TamanhoSalt);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                senha,
                salt,
                Iteracoes,
                HashAlgorithmName.SHA256,
                TamanhoHash
            );

            return $"pbkdf2_sha256${Iteracoes}$" +
                   $"{Convert.ToHexString(salt)}$" +
                   $"{Convert.ToHexString(hash)}";
        }

        public static bool VerificarSenha(
            string senha, string hashArmazenado)
        {
            if (string.IsNullOrEmpty(senha) ||
                string.IsNullOrWhiteSpace(hashArmazenado))
            {
                return false;
            }

            string[] partes = hashArmazenado.Split('$');

            if (partes.Length != 4 ||
                partes[0] != "pbkdf2_sha256")
            {
                return false;
            }

            if (!int.TryParse(partes[1], out int iteracoes) ||
                iteracoes < 600000 ||
                iteracoes > 2000000)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromHexString(partes[2]);

                byte[] hashOriginal =
                    Convert.FromHexString(partes[3]);

                if (salt.Length != TamanhoSalt ||
                    hashOriginal.Length != TamanhoHash)
                {
                    return false;
                }

                byte[] hashCalculado =
                    Rfc2898DeriveBytes.Pbkdf2(
                        senha,
                        salt,
                        iteracoes,
                        HashAlgorithmName.SHA256,
                        TamanhoHash
                    );

                return CryptographicOperations.FixedTimeEquals(
                    hashOriginal,
                    hashCalculado
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
