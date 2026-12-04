using System.Data;
using atv_final.Model;
using static atv_final.DAO.DadosDAO;
namespace atv_final.DAO;
public class CadastroDAO
{
    public DataTable Listar(Cadastro m,string busca,bool inativos,int categoria=0){var campos=m.Campos.Where(x=>x.Tipo!="senha").Select(x=>x.Nome);string filtro=string.Join(" OR ",campos.Select(x=>$"CAST({x} AS CHAR) LIKE @p0"));return Consultar($"SELECT {m.Id},{string.Join(",",campos)},ativo FROM {m.Tabela} WHERE ({filtro}) AND (@p1=1 OR ativo=1)"+(m.Tabela=="Produtos"?" AND (@p2=0 OR id_categoria=@p2)":"")+$" ORDER BY {m.Id}","%"+busca+"%",inativos,categoria);}
    public int Salvar(Cadastro m,int id,Dictionary<string,object?> dados)=>Transacao((c,t)=>{
        if(m.Tabela=="Produtos" && Convert.ToInt32(Escalar(c,t,"SELECT COUNT(*) FROM Categorias WHERE id_categoria=@p0 AND ativo=1",dados["id_categoria"]))==0)throw new InvalidOperationException("Categoria inativa ou inexistente.");
        var keys=dados.Keys.ToArray();var vals=dados.Values.ToArray();
        if(id==0){using var cmd=Comando(c,t,$"INSERT INTO {m.Tabela} ({string.Join(",",keys)}) VALUES ({string.Join(",",keys.Select((_,i)=>"@p"+i))})",vals);cmd.ExecuteNonQuery();id=checked((int)cmd.LastInsertedId);if(m.Tabela=="Produtos")Executar(c,t,"INSERT INTO Estoque(id_produto) VALUES (@p0)",id);}
        else {Executar(c,t,$"UPDATE {m.Tabela} SET {string.Join(",",keys.Select((k,i)=>k+"=@p"+i))} WHERE {m.Id}=@p{keys.Length} AND ativo=1",[..vals,id]);}
        return id;});
    public void Status(Cadastro m,int id,bool ativo)=>Transacao((c,t)=>{if(!ativo && m.Tabela=="Categorias" && Convert.ToInt32(Escalar(c,t,"SELECT COUNT(*) FROM Produtos WHERE id_categoria=@p0 AND ativo=1",id))>0)throw new InvalidOperationException("Categoria possui produtos ativos.");Executar(c,t,$"UPDATE {m.Tabela} SET ativo=@p0 WHERE {m.Id}=@p1",ativo,id);return 0;});
}
