namespace atv_final.Model;
public record ItemOperacao(int Produto,int Quantidade,decimal Preco,decimal Desconto=0){public decimal Total=>Quantidade*(Preco-Desconto);}
