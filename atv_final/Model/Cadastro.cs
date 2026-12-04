namespace atv_final.Model;
public record Campo(string Nome, string Rotulo, int Limite, bool Obrigatorio = false, string Tipo = "texto");
public record Cadastro(string Tabela, string Id, Campo[] Campos);
public static class Cadastros
{
    static Campo C(string n,string r,int l,bool o=false,string t="texto") => new(n,r,l,o,t);
    static Campo[] Endereco() => [C("telefone","Telefone",20),C("email","E-mail",150),C("endereco","Endereço",200),C("numero","Número",10),C("bairro","Bairro",100),C("cidade","Cidade",100),C("estado","UF",2),C("cep","CEP",8)];
    public static Cadastro Obter(string modulo) => modulo switch {
        "Categorias" => new("Categorias","id_categoria",[C("nome","Nome",100,true),C("descricao","Descrição",255)]),
        "Clientes" => new("Clientes","id_cliente",[C("nome","Nome",150,true),C("cpf","CPF (11 dígitos)",11),..Endereco()]),
        "Fornecedores" => new("Fornecedores","id_fornecedor",[C("razao_social","Razão social",150,true),C("nome_fantasia","Nome fantasia",150),C("cnpj","CNPJ (14 dígitos)",14,true),..Endereco()]),
        "Produtos" => new("Produtos","id_produto",[C("id_categoria","Categoria",10,true,"categoria"),C("codigo_barras","Código de barras",30),C("nome","Nome",150,true),C("descricao","Descrição",500),C("marca","Marca",100),C("preco_custo","Preço de custo",15,true,"decimal"),C("preco_venda","Preço de venda",15,true,"decimal"),C("unidade_medida","Unidade",10,true)]),
        "Usuários" => new("Usuarios","id_usuario",[C("nome","Nome",100,true),C("email","E-mail",150,true),C("login","Login",50,true),C("perfil","Perfil",20,true,"perfil"),C("senha_hash","Nova senha",128,false,"senha")]),
        "Promoções" => new("Promocoes","id_promocao",[C("nome","Nome",100,true),C("descricao","Descrição",255),C("percentual_desconto","Desconto (%)",8,true,"decimal"),C("data_inicio","Início",30,true,"data"),C("data_fim","Fim",30,true,"data")]),
        _ => throw new ArgumentException("Módulo inválido") };
}
