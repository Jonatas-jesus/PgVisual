using atv_final.Model;
using atv_final.Services;
using atv_final.DAO;
using System.Data;
namespace atv_final.Controller;
public class OperacoesController(Usuario usuario)
{
    public OperacoesService Service {get;}=new(usuario);
    public DataTable Estoque(bool baixo)=>DadosDAO.Consultar("SELECT p.id_produto,p.nome,e.quantidade,e.estoque_minimo FROM Produtos p JOIN Estoque e ON e.id_produto=p.id_produto WHERE p.ativo=1 AND (@p0=0 OR e.quantidade<=e.estoque_minimo) ORDER BY p.nome",baixo);
    public DataTable Historico(bool compra)=>DadosDAO.Consultar(compra?"SELECT * FROM PedidosCompra ORDER BY id_pedido DESC":"SELECT * FROM Vendas ORDER BY id_venda DESC");
    public DataTable Relatorio(DateTime inicio,DateTime fim)=>DadosDAO.Consultar("SELECT DATE(data_venda) dia,COUNT(*) vendas,SUM(valor_total) total FROM Vendas WHERE status='FINALIZADA' AND data_venda>=@p0 AND data_venda<@p1 GROUP BY DATE(data_venda) ORDER BY dia",inicio.Date,fim.Date.AddDays(1));
    public static string[] Indicadores(){var d=DadosDAO.Consultar("SELECT (SELECT COALESCE(SUM(valor_total),0) FROM Vendas WHERE status='FINALIZADA' AND data_venda>=CURDATE() AND data_venda<CURDATE()+INTERVAL 1 DAY),(SELECT COUNT(*) FROM Produtos WHERE ativo=1),(SELECT COUNT(*) FROM Clientes WHERE ativo=1),(SELECT COUNT(*) FROM vw_estoque_baixo)");return [Convert.ToDecimal(d.Rows[0][0]).ToString("C2",new System.Globalization.CultureInfo("pt-BR")),..Enumerable.Range(1,3).Select(i=>d.Rows[0][i].ToString()!)];}
}
