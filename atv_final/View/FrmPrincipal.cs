
using System;
using System.Drawing;
using System.Windows.Forms;
using atv_final.Model;

namespace atv_final.View
{
    public class FrmPrincipal : Form
    {
        // Usuário autenticado
        private readonly Usuario _usuario;

        // Componentes principais
        private readonly Panel pnlMenu = new();
        private readonly Panel pnlCabecalho = new();
        private readonly Panel pnlConteudo = new();

        private readonly Label lblTitulo = new();
        private readonly Label lblUsuario = new();

        private Button? btnSelecionado;

        // Paleta de cores
        private readonly Color azulEscuro =
            Color.FromArgb(20, 40, 63);

        private readonly Color azulPrincipal =
            Color.FromArgb(37, 99, 235);

        private readonly Color fundo =
            Color.FromArgb(241, 245, 249);

        private readonly Color cinzaTexto =
            Color.FromArgb(100, 116, 139);

        // Construtor
        public FrmPrincipal(Usuario usuario)
        {
            _usuario = usuario;

            ConfigurarFormulario();
            CriarMenu();
            CriarCabecalho();
            CriarAreaConteudo();
            ExibirDashboard();
        }

        // Configuração da janela
        private void ConfigurarFormulario()
        {
            Text = "Pg_Visual - Sistema de gerenciamento";

            ClientSize = new Size(1280, 800);
            MinimumSize = new Size(1000, 700);

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            BackColor = fundo;
            Font = new Font("Segoe UI", 10);

            AutoScaleMode = AutoScaleMode.Dpi;
        }

        // Menu lateral
        private void CriarMenu()
        {
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 230;
            pnlMenu.BackColor = azulEscuro;

            Panel pnlMarca = new()
            {
                Dock = DockStyle.Top,
                Height = 115
            };

            Label lblSistema = new()
            {
                Text = "Pg_Visual",
                Font = new Font(
                    "Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label lblDescricao = new()
            {
                Text = "Gestão de papelaria",
                ForeColor = Color.LightSteelBlue,
                AutoSize = true,
                Location = new Point(23, 65)
            };

            pnlMarca.Controls.Add(lblSistema);
            pnlMarca.Controls.Add(lblDescricao);

            // Área de navegação
            FlowLayoutPanel pnlNavegacao = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(8, 5, 8, 5)
            };

            string[] modulos =
            {
                "Dashboard",
                "Categorias",
                "Clientes",
                "Fornecedores",
                "Produtos",
                "Estoque",
                "Vendas",
                "Pedidos de compra",
                "Promoções",
                "Usuários",
                "Relatórios", "Vínculos"
            };

            foreach (string modulo in modulos)
            {
                // Restrição visual inicial
                if (modulo == "Usuários" &&
                    _usuario.Perfil != "ADMINISTRADOR")
                {
                    continue;
                }

                Button botao = CriarBotaoMenu(modulo);

                botao.Click += (sender, e) =>
                {
                    SelecionarBotao(botao);
                    Navegar(modulo);
                };

                pnlNavegacao.Controls.Add(botao);

                if (modulo == "Dashboard")
                {
                    SelecionarBotao(botao);
                }
            }

            // Botão de saída
            Button btnSair = CriarBotaoMenu(
                "Sair do sistema");

            btnSair.Dock = DockStyle.Bottom;
            btnSair.Height = 50;
            btnSair.ForeColor = Color.LightCoral;

            btnSair.Click += BtnSair_Click;

            pnlMenu.Controls.Add(pnlNavegacao);
            pnlMenu.Controls.Add(pnlMarca);
            pnlMenu.Controls.Add(btnSair);

            Controls.Add(pnlMenu);
        }

        // Criação reutilizável dos botões
        private Button CriarBotaoMenu(string texto)
        {
            Button botao = new()
            {
                Text = texto,
                Width = 195,
                Height = 40,

                BackColor = azulEscuro,
                ForeColor = Color.White,

                Font = new Font("Segoe UI", 10),

                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,

                Padding = new Padding(12, 0, 0, 0),
                Margin = new Padding(0, 2, 0, 2),

                Cursor = Cursors.Hand
            };

            botao.FlatAppearance.BorderSize = 0;

            botao.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(40, 65, 95);

            return botao;
        }

        // Destaca o módulo selecionado
        private void SelecionarBotao(Button botao)
        {
            if (btnSelecionado != null)
            {
                btnSelecionado.BackColor = azulEscuro;
            }

            btnSelecionado = botao;
            btnSelecionado.BackColor = azulPrincipal;
        }

        // Cabeçalho superior
        private void CriarCabecalho()
        {
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Height = 75;
            pnlCabecalho.BackColor = Color.White;

            lblTitulo.Text = "Dashboard";

            lblTitulo.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);

            lblTitulo.ForeColor = azulEscuro;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(25, 20);

            lblUsuario.Text =
                $"{_usuario.Nome}\n{_usuario.Perfil}";

            lblUsuario.Font = new Font("Segoe UI", 10);
            lblUsuario.ForeColor = azulEscuro;

            lblUsuario.Dock = DockStyle.Right;
            lblUsuario.Width = 280;

            lblUsuario.TextAlign =
                ContentAlignment.MiddleRight;

            lblUsuario.Padding =
                new Padding(0, 0, 25, 0);

            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Controls.Add(lblUsuario);

            Controls.Add(pnlCabecalho);
        }

        // Área dinâmica dos módulos
        private void CriarAreaConteudo()
        {
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.BackColor = fundo;
            pnlConteudo.Padding = new Padding(25);
            pnlConteudo.AutoScroll = true;

            Controls.Add(pnlConteudo);

            // Organiza a ordem dos painéis
            pnlConteudo.BringToFront();
        }

        // Navegação entre módulos
        private void Navegar(string modulo)
        {
            lblTitulo.Text = modulo;

            if (modulo == "Dashboard")
            {
                ExibirDashboard();
                return;
            }

            LimparConteudo();

            try
            {
                Control tela = modulo is "Estoque" or "Vendas" or "Pedidos de compra" or "Relatórios" or "Vínculos"
                    ? new FrmOperacoes(modulo, _usuario)
                    : new FrmCadastros(modulo, _usuario);
                pnlConteudo.Controls.Add(tela);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro ao abrir módulo"); }

        }

        // Remove os componentes anteriores
        private void LimparConteudo()
        {
            while (pnlConteudo.Controls.Count > 0)
            {
                pnlConteudo.Controls[0].Dispose();
            }
        }

        // Dashboard inicial
        private void ExibirDashboard()
        {
            LimparConteudo();

            lblTitulo.Text = "Dashboard";

            TableLayoutPanel layout = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Apresentação do Dashboard
            Panel pnlApresentacao = new()
            {
                Dock = DockStyle.Fill
            };

            Label lblVisaoGeral = new()
            {
                Text = "Visão geral",

                Font = new Font(
                    "Segoe UI", 24, FontStyle.Bold),

                ForeColor = azulEscuro,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            Label lblSubtitulo = new()
            {
                Text =
                    "Acompanhe os indicadores da sua papelaria.",

                Font = new Font("Segoe UI", 11),
                ForeColor = cinzaTexto,
                AutoSize = true,
                Location = new Point(3, 48)
            };

            pnlApresentacao.Controls.Add(lblVisaoGeral);
            pnlApresentacao.Controls.Add(lblSubtitulo);

            string[] valores = ["—", "—", "—", "—"];
            try { valores = atv_final.Controller.OperacoesController.Indicadores(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
            // Indicadores
            TableLayoutPanel pnlIndicadores = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1
            };

            for (int i = 0; i < 4; i++)
            {
                pnlIndicadores.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 25));
            }

            pnlIndicadores.Controls.Add(
                CriarCard("Vendas de hoje", valores[0],
                    azulPrincipal), 0, 0);

            pnlIndicadores.Controls.Add(
                CriarCard("Produtos", valores[1],
                    Color.FromArgb(13, 148, 136)), 1, 0);

            pnlIndicadores.Controls.Add(
                CriarCard("Clientes", valores[2],
                    Color.FromArgb(139, 92, 246)), 2, 0);

            pnlIndicadores.Controls.Add(
                CriarCard("Estoque baixo", valores[3],
                    Color.FromArgb(217, 119, 6)), 3, 0);

            // Área inferior
            TableLayoutPanel pnlInferior = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            pnlInferior.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 65));

            pnlInferior.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 35));

            pnlInferior.Controls.Add(
                CriarPainelDesempenho(), 0, 0);

            pnlInferior.Controls.Add(
                CriarPainelAcessoRapido(), 1, 0);

            layout.Controls.Add(pnlApresentacao, 0, 0);
            layout.Controls.Add(pnlIndicadores, 0, 1);
            layout.Controls.Add(pnlInferior, 0, 2);

            pnlConteudo.Controls.Add(layout);
        }

        // Criação dos cards
        private Panel CriarCard(
            string titulo, string valor, Color cor)
        {
            Panel card = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5, 5, 10, 15)
            };

            Panel faixa = new()
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = cor
            };

            Label lblCardTitulo = new()
            {
                Text = titulo,
                Font = new Font("Segoe UI", 11),
                ForeColor = cinzaTexto,
                AutoSize = true,
                Location = new Point(15, 20)
            };

            Label lblValor = new()
            {
                Text = valor,

                Font = new Font(
                    "Segoe UI", 28, FontStyle.Bold),

                ForeColor = azulEscuro,
                AutoSize = true,
                Location = new Point(12, 48)
            };

            card.Controls.Add(lblCardTitulo);
            card.Controls.Add(lblValor);
            card.Controls.Add(faixa);

            return card;
        }

        // Painel de desempenho
        private Panel CriarPainelDesempenho()
        {
            Panel painel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5, 5, 10, 5)
            };

            Label titulo = new()
            {
                Text = "Desempenho de vendas",

                Font = new Font(
                    "Segoe UI", 14, FontStyle.Bold),

                ForeColor = azulEscuro,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            Label mensagem = new()
            {
                Text = "Aguardando integração com o banco.",
                Dock = DockStyle.Fill,
                ForeColor = cinzaTexto,
                TextAlign = ContentAlignment.MiddleCenter
            };

            painel.Controls.Add(mensagem);
            painel.Controls.Add(titulo);

            titulo.BringToFront();

            return painel;
        }

        // Painel de acesso rápido
        private Panel CriarPainelAcessoRapido()
        {
            Panel painel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(20)
            };

            FlowLayoutPanel lista = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            Label titulo = new()
            {
                Text = "Acesso rápido",

                Font = new Font(
                    "Segoe UI", 14, FontStyle.Bold),

                ForeColor = azulEscuro,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            };

            lista.Controls.Add(titulo);

            string[] atalhos =
            {
                "Nova venda",
                "Cadastrar produto",
                "Cadastrar cliente",
                "Consultar estoque"
            };

            string[] destinos =
            {
                "Vendas",
                "Produtos",
                "Clientes",
                "Estoque"
            };

            for (int i = 0; i < atalhos.Length; i++)
            {
                string destino = destinos[i];

                Button botao = new()
                {
                    Text = atalhos[i],
                    Width = 210,
                    Height = 42,

                    BackColor = i == 0
                        ? azulPrincipal : fundo,

                    ForeColor = i == 0
                        ? Color.White : azulEscuro,

                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,

                    Margin = new Padding(0, 0, 0, 10)
                };

                botao.FlatAppearance.BorderSize = 0;

                botao.Click += (sender, e) =>
                {
                    NavegarPeloAtalho(destino);
                };

                lista.Controls.Add(botao);
            }

            painel.Controls.Add(lista);

            return painel;
        }

        // Sincroniza os atalhos com o menu
        private void NavegarPeloAtalho(string modulo)
        {
            foreach (Control controle in pnlMenu.Controls)
            {
                if (controle is FlowLayoutPanel lista)
                {
                    foreach (Control item in lista.Controls)
                    {
                        if (item is Button botao &&
                            botao.Text == modulo)
                        {
                            botao.PerformClick();
                            return;
                        }
                    }
                }
            }
        }

        // Encerramento da sessão
        private void BtnSair_Click(
            object? sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
                "Deseja encerrar sua sessão?",
                "Sair do sistema",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
