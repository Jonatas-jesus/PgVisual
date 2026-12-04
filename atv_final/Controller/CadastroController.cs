using System.Data;
using atv_final.DAO;
using atv_final.Model;
using atv_final.Utils;
namespace atv_final.Controller;
public class CadastroController(string modulo,Usuario usuario)
{
    public Cadastro Modelo {get;}=Cadastros.Obter(modulo);
    readonly CadastroDAO dao=new();
    void Autorizar(){if(!usuario.Ativo || (modulo=="Usuários" && usuario.Perfil!="ADMINISTRADOR"))throw new UnauthorizedAccessException("Acesso negado.");}
    public DataTable Listar(string busca,bool inativos,int categoria=0){Autorizar();return dao.Listar(Modelo,busca,inativos,categoria);}
    public int Salvar(int id,Dictionary<string,string> valores){Autorizar();var d=new Dictionary<string,object?>();foreach(var f in Modelo.Campos){string s=valores[f.Nome];if(f.Tipo!="senha")s=s.Trim();if(s.Length>f.Limite)throw new ArgumentException(f.Rotulo+": limite excedido.");if(string.IsNullOrWhiteSpace(s)){if(f.Obrigatorio || (f.Tipo=="senha"&&id==0))throw new ArgumentException("Informe "+f.Rotulo);if(f.Tipo!="senha")d[f.Nome]=null;continue;}object v=s;switch(f.Tipo){case "decimal":if(!decimal.TryParse(s,out var n)||n<0||n>9999999999.99m||decimal.Round(n,2)!=n)throw new ArgumentException("Valor inválido: "+f.Rotulo);v=n;break;case "categoria":if(!int.TryParse(s,out var k)||k<=0)throw new ArgumentException("Selecione a categoria.");v=k;break;case "data":if(!DateTime.TryParse(s,out var dt))throw new ArgumentException("Data inválida.");v=dt;break;case "senha":if(s.Length<8)throw new ArgumentException("Senha deve ter pelo menos 8 caracteres.");v=SenhaHelper.GerarHash(s);break;case "perfil":if(s!="ADMINISTRADOR"&&s!="OPERADOR")throw new ArgumentException("Perfil inválido.");break;}
        if(f.Nome is "cpf" or "cnpj" or "cep" && (s.Length!=f.Limite||!s.All(char.IsAsciiDigit)))throw new ArgumentException(f.Rotulo+": informe apenas os dígitos.");d[f.Nome]=v;}
        if(modulo=="Promoções" && ((decimal)d["percentual_desconto"]!<=0||(decimal)d["percentual_desconto"]!>100||(DateTime)d["data_fim"]!<(DateTime)d["data_inicio"]!))throw new ArgumentException("Desconto ou período inválido.");
        if(modulo=="Usuários"&&id==usuario.IdUsuario&&(string)d["perfil"]! != "ADMINISTRADOR")throw new ArgumentException("Não altere seu próprio perfil.");return dao.Salvar(Modelo,id,d);}
    public void Status(int id,bool ativo){Autorizar();if(id<=0)throw new ArgumentException("Selecione um registro.");if(modulo=="Usuários"&&id==usuario.IdUsuario&&!ativo)throw new ArgumentException("Não desative sua própria conta.");dao.Status(Modelo,id,ativo);}
}
