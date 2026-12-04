
using System;
using System.Drawing;
using System.Windows.Forms;
using atv_final.Controller;
using atv_final.Model;

namespace atv_final.View
{
    public class FrmLogin : Form
    {
        //Controller 
        private readonly UsuarioController _usuarioController = new();

        // Componentes da interface
        private Panel pnlIdentidade = new();
        private Panel pnlLogin = new();

        private Label lblSistema = new();
        private Label lblDescricao = new();
        private Label lblSlogan = new();
        private Label lblBemVindo = new();
        private Label lblSubtitulo = new();
        private Label lblUsuario = new();
        private Label lblSenha = new();
        private Label lblRodape = new();

        private TextBox txtUsuario = new();
        private TextBox txtSenha = new();

        private CheckBox chkMostrarSenha = new();
        private Button btnEntrar = new();

        // Paleta de cores
        private readonly Color azulEscuro =
            Color.FromArgb(20, 40, 63);

        private readonly Color azulPrincipal =
            Color.FromArgb(37, 99, 235);

        private readonly Color cinzaTexto =
            Color.FromArgb(51, 65, 85);

        private readonly Color cinzaSecundario =
            Color.FromArgb(100, 116, 139);

        private readonly Color cinzaClaro =
            Color.FromArgb(248, 250, 252);

        // Construtor
        public FrmLogin()
        {
            ConfigurarFormulario();
            CriarPainelIdentidade();
            CriarPainelLogin();
            ConfigurarEventos();
        }

        // Configuração da janela
        private void ConfigurarFormulario()
        {
            Text = "Pg_Visual - Login";

            ClientSize = new Size(900, 520);

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;
            MinimizeBox = false;

            BackColor = Color.White;

            Font = new Font("Segoe UI", 10);

            AutoScaleMode = AutoScaleMode.Dpi;

            AcceptButton = btnEntrar;
        }

        // Painel esquerdo
        private void CriarPainelIdentidade()
        {
            pnlIdentidade.Name = "pnlIdentidade";
            pnlIdentidade.Dock = DockStyle.Left;
            pnlIdentidade.Width = 380;
            pnlIdentidade.BackColor = azulEscuro;

            // Nome do sistema
            lblSistema.Text = "Pg_Visual";

            lblSistema.Font = new Font(
                "Segoe UI", 32, FontStyle.Bold);

            lblSistema.ForeColor = Color.White;
            lblSistema.Size = new Size(380, 70);
            lblSistema.Location = new Point(0, 150);

            lblSistema.TextAlign =
                ContentAlignment.MiddleCenter;

            // Descrição do sistema
            lblDescricao.Text =
                "Sistema de gerenciamento\n de papelaria";

            lblDescricao.Font =
                new Font("Segoe UI", 13);

            lblDescricao.ForeColor =
                Color.FromArgb(185, 202, 221);

            lblDescricao.Size = new Size(380, 70);
            lblDescricao.Location = new Point(0, 220);

            lblDescricao.TextAlign =
                ContentAlignment.MiddleCenter;

            // Linha decorativa
            Panel linha = new Panel
            {
                Size = new Size(80, 2),
                Location = new Point(150, 310),
                BackColor = Color.FromArgb(84, 132, 178)
            };

            // Slogan
            lblSlogan.Text =
                "Gestão • Organização • Eficiência";

            lblSlogan.Font =
                new Font("Segoe UI", 10);

            lblSlogan.ForeColor =
                Color.FromArgb(185, 202, 221);

            lblSlogan.Size = new Size(380, 30);
            lblSlogan.Location = new Point(0, 465);

            lblSlogan.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlIdentidade.Controls.Add(lblSistema);
            pnlIdentidade.Controls.Add(lblDescricao);
            pnlIdentidade.Controls.Add(linha);
            pnlIdentidade.Controls.Add(lblSlogan);

            Controls.Add(pnlIdentidade);
        }

        // Painel direito
        private void CriarPainelLogin()
        {
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.BackColor = Color.White;

            // Título
            lblBemVindo.Text = "Bem-vindo!";

            lblBemVindo.Font = new Font(
                "Segoe UI", 24, FontStyle.Bold);

            lblBemVindo.ForeColor = azulEscuro;
            lblBemVindo.AutoSize = true;
            lblBemVindo.Location = new Point(70, 55);

            // Subtítulo
            lblSubtitulo.Text =
                "Acesse sua conta para continuar.";

            lblSubtitulo.Font =
                new Font("Segoe UI", 11);

            lblSubtitulo.ForeColor = cinzaSecundario;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(70, 105);

            // Label usuário
            lblUsuario.Text = "Usuário";

            lblUsuario.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblUsuario.ForeColor = cinzaTexto;
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(70, 155);

            // Campo usuário
            txtUsuario.Name = "txtUsuario";

            txtUsuario.Font =
                new Font("Segoe UI", 14);

            txtUsuario.Location = new Point(70, 185);
            txtUsuario.Width = 380;
            txtUsuario.MaxLength = 50;
            txtUsuario.BackColor = cinzaClaro;

            txtUsuario.PlaceholderText =
                "Digite seu usuário";

            txtUsuario.TabIndex = 0;

            // Label senha
            lblSenha.Text = "Senha";

            lblSenha.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblSenha.ForeColor = cinzaTexto;
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(70, 240);

            // Campo senha
            txtSenha.Name = "txtSenha";

            txtSenha.Font =
                new Font("Segoe UI", 14);

            txtSenha.Location = new Point(70, 270);
            txtSenha.Width = 380;
            txtSenha.MaxLength = 128;
            txtSenha.BackColor = cinzaClaro;

            txtSenha.PlaceholderText =
                "Digite sua senha";

            txtSenha.UseSystemPasswordChar = true;
            txtSenha.TabIndex = 1;

            // Mostrar senha
            chkMostrarSenha.Name = "chkMostrarSenha";
            chkMostrarSenha.Text = "Mostrar senha";

            chkMostrarSenha.Font =
                new Font("Segoe UI", 10);

            chkMostrarSenha.ForeColor = cinzaTexto;
            chkMostrarSenha.AutoSize = true;

            chkMostrarSenha.Location =
                new Point(70, 320);

            chkMostrarSenha.Cursor = Cursors.Hand;
            chkMostrarSenha.TabIndex = 2;

            // Botão Entrar
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Text = "Entrar";

            btnEntrar.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            btnEntrar.Size = new Size(380, 45);
            btnEntrar.Location = new Point(70, 365);

            btnEntrar.BackColor = azulPrincipal;
            btnEntrar.ForeColor = Color.White;

            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.FlatAppearance.BorderSize = 0;

            btnEntrar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(29, 78, 216);

            btnEntrar.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(30, 64, 175);

            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.TabIndex = 3;

            // Rodapé
            lblRodape.Text =
                "Pg_Visual © 2026 | Versão 1.0";

            lblRodape.Font =
                new Font("Segoe UI", 9);

            lblRodape.ForeColor = cinzaSecundario;
            lblRodape.Size = new Size(380, 30);
            lblRodape.Location = new Point(70, 465);

            lblRodape.TextAlign =
                ContentAlignment.MiddleCenter;

            // Adicionando componentes ao painel
            pnlLogin.Controls.Add(lblBemVindo);
            pnlLogin.Controls.Add(lblSubtitulo);
            pnlLogin.Controls.Add(lblUsuario);
            pnlLogin.Controls.Add(txtUsuario);
            pnlLogin.Controls.Add(lblSenha);
            pnlLogin.Controls.Add(txtSenha);
            pnlLogin.Controls.Add(chkMostrarSenha);
            pnlLogin.Controls.Add(btnEntrar);
            pnlLogin.Controls.Add(lblRodape);

            Controls.Add(pnlLogin);

            pnlLogin.BringToFront();
        }

        // Eventos da interface
        private void ConfigurarEventos()
        {
            chkMostrarSenha.CheckedChanged +=
                ChkMostrarSenha_CheckedChanged;

            btnEntrar.Click += BtnEntrar_Click;
        }

        // Exibir ou ocultar senha
        private void ChkMostrarSenha_CheckedChanged(
            object? sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar =
                !chkMostrarSenha.Checked;
        }


        private void BtnEntrar_Click(object? sender, EventArgs e)
        {
            try
            {
                string login = txtUsuario.Text.Trim();
                string senha = txtSenha.Text;

                Usuario? usuario =
                    _usuarioController.Autenticar(login, senha);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "Login ou senha inválidos.",
                        "Acesso negado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSenha.Clear();
                    txtSenha.Focus();

                    return;
                }

                // Limpa os campos de autenticação
                txtUsuario.Clear();
                txtSenha.Clear();
                chkMostrarSenha.Checked = false;

                // Cria a tela principal
                using FrmPrincipal principal = new(usuario);

                // Oculta a tela de login
                Hide();

                try
                {
                    // Abre a tela principal
                    principal.ShowDialog();
                }
                finally
                {
                    // Retorna ao login após encerrar a sessão
                    Show();
                    txtUsuario.Focus();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                MessageBox.Show(
                    "Não foi possível concluir a operação.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


    }
}
