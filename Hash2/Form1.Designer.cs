using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using static Hash2.Form1;


namespace Hash2
{
    partial class Form1
    {

        private string GerarHash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2")); // hexadecimal
                return sb.ToString();
            }
        }
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabRegistro;
        private System.Windows.Forms.TabPage tabAlterar;

        // LOGIN
        private System.Windows.Forms.TextBox txtUsuarioLogin;
        private System.Windows.Forms.TextBox txtSenhaLogin;
        private System.Windows.Forms.Button btnLogin;

        // REGISTRO
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.TextBox txtConfirmarSenha;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnRegistrar;

        // ALTERAR
        private System.Windows.Forms.TextBox txtUsuarioAlterar;
        private System.Windows.Forms.TextBox txtSenhaAtual;
        private System.Windows.Forms.TextBox txtNovaSenha;
        private System.Windows.Forms.Button btnAlterarSenha;
        private List<Usuario> usuarios = new List<Usuario>();
        private string usuario;
        private string senha;
        private Usuario u;
        private bool encontrado;
        private object senhaHash;
        private object usuarioLocal;
        private string caminho;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.tabRegistro = new System.Windows.Forms.TabPage();
            this.tabAlterar = new System.Windows.Forms.TabPage();

            // ===== LOGIN =====
            this.txtUsuarioLogin = new System.Windows.Forms.TextBox();
            this.txtSenhaLogin = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();

            // ===== REGISTRO =====
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.txtConfirmarSenha = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();

            // ===== ALTERAR =====
            this.txtUsuarioAlterar = new System.Windows.Forms.TextBox();
            this.txtSenhaAtual = new System.Windows.Forms.TextBox();
            this.txtNovaSenha = new System.Windows.Forms.TextBox();
            this.btnAlterarSenha = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // TABCONTROL
            this.tabControl1.Controls.Add(this.tabLogin);
            this.tabControl1.Controls.Add(this.tabRegistro);
            this.tabControl1.Controls.Add(this.tabAlterar);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;

            // ================= LOGIN =================
            this.tabLogin.Text = "Login";

            this.txtUsuarioLogin.Location = new System.Drawing.Point(40, 30);
            this.txtUsuarioLogin.Width = 200;
            this.txtUsuarioLogin.PlaceholderText = "Usuário";

            this.txtSenhaLogin.Location = new System.Drawing.Point(40, 70);
            this.txtSenhaLogin.Width = 200;
            this.txtSenhaLogin.PasswordChar = '*';
            this.txtSenhaLogin.MaxLength = 8;
            this.txtSenhaLogin.PlaceholderText = "Senha";

            this.btnLogin.Text = "Entrar";
            this.btnLogin.Location = new System.Drawing.Point(80, 110);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.tabLogin.Controls.Add(this.txtUsuarioLogin);
            this.tabLogin.Controls.Add(this.txtSenhaLogin);
            this.tabLogin.Controls.Add(this.btnLogin);

            // ================= REGISTRO =================
            this.tabRegistro.Text = "Registro";

            this.txtUsuario.Location = new System.Drawing.Point(40, 20);
            this.txtUsuario.Width = 200;
            this.txtUsuario.PlaceholderText = "Usuário";

            this.txtEmail.Location = new System.Drawing.Point(40, 60);
            this.txtEmail.Width = 200;
            this.txtEmail.PlaceholderText = "Email";

            this.txtSenha.Location = new System.Drawing.Point(40, 100);
            this.txtSenha.Width = 200;
            this.txtSenha.PasswordChar = '*';
            this.txtSenha.PlaceholderText = "Senha";
            this.txtSenha.MaxLength = 8;

            this.txtConfirmarSenha.Location = new System.Drawing.Point(40, 140);
            this.txtConfirmarSenha.Width = 200;
            this.txtConfirmarSenha.PasswordChar = '*';
            this.txtConfirmarSenha.PlaceholderText = "Confirmar senha";
            this.txtConfirmarSenha.MaxLength = 8;

            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Location = new System.Drawing.Point(80, 180);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.tabRegistro.Controls.Add(this.txtUsuario);
            this.tabRegistro.Controls.Add(this.txtEmail);
            this.tabRegistro.Controls.Add(this.txtSenha);
            this.tabRegistro.Controls.Add(this.txtConfirmarSenha);
            this.tabRegistro.Controls.Add(this.btnRegistrar);

            // ================= ALTERAR =================
            this.tabAlterar.Text = "Alterar Senha";

            this.txtUsuarioAlterar.Location = new System.Drawing.Point(40, 30);
            this.txtUsuarioAlterar.Width = 200;
            this.txtUsuarioAlterar.PlaceholderText = "Usuário";

            this.txtSenhaAtual.Location = new System.Drawing.Point(40, 70);
            this.txtSenhaAtual.Width = 200;
            this.txtSenhaAtual.PasswordChar = '*';
            this.txtSenhaAtual.MaxLength = 8;

            this.txtSenhaAtual.PlaceholderText = "Senha atual";

            this.txtNovaSenha.Location = new System.Drawing.Point(40, 110);
            this.txtNovaSenha.Width = 200;
            this.txtNovaSenha.PasswordChar = '*';
            this.txtNovaSenha.MaxLength = 8;
            this.txtNovaSenha.PlaceholderText = "Nova senha";

            this.btnAlterarSenha.Text = "Alterar";
            this.btnAlterarSenha.Location = new System.Drawing.Point(80, 150);
            this.btnAlterarSenha.Click += new System.EventHandler(this.btnAlterarSenha_Click);


            this.tabAlterar.Controls.Add(this.txtUsuarioAlterar);
            this.tabAlterar.Controls.Add(this.txtSenhaAtual);
            this.tabAlterar.Controls.Add(this.txtNovaSenha);
            this.tabAlterar.Controls.Add(this.btnAlterarSenha);

            // FORM
            this.ClientSize = new System.Drawing.Size(320, 260);
            this.Controls.Add(this.tabControl1);
            this.Text = "Sistema";

            this.ResumeLayout(false);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuarioLogin = txtUsuarioLogin.Text.Trim();
            string senhaLogin = txtSenhaLogin.Text.Trim();

            // Busca o usuário na lista
            Usuario u = usuarios.FirstOrDefault(us => us.Nome == usuarioLogin);

            if (u != null && u.Senha == GerarHash(senhaLogin)) // comparar hash
            {
                MessageBox.Show("Login realizado com sucesso!");
            }
            else
            {
                MessageBox.Show("Usuário ou senha inválidos!");
                this.txtSenhaLogin.MaxLength = 8; // já tinha, só confirma
            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string usuarioLocal = txtUsuario.Text.Trim();
            string senhaLocal = txtSenha.Text.Trim();
            string confirmar = txtConfirmarSenha.Text.Trim();

            if (usuarioLocal == "" || senhaLocal == "" || confirmar == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            // 🔴 VERIFICA SE JÁ EXISTE
            if (usuarios.Any(u => u.Nome == usuarioLocal))
            {
                MessageBox.Show("Usuário já existe!");
                return;
            }

            if (senhaLocal != confirmar)
            {
                MessageBox.Show("Senha e confirmação não conferem!");
                return;
            }

            if (senhaLocal.Length > 8)
            {
                MessageBox.Show("A senha deve ter no máximo 8 dígitos!");
                return;
            }

            string senhaHash = GerarHash(senhaLocal);

            usuarios.Add(new Usuario { Nome = usuarioLocal, Senha = senhaHash });

            // ✅ SALVA NO TXT
            SalvarOuAtualizarHash(usuarioLocal, senhaHash);

            MessageBox.Show("Registrado com sucesso!\nHash salvo no arquivo!");

            txtUsuario.Text = "";
            txtEmail.Text = "";
            txtSenha.Text = "";
            txtConfirmarSenha.Text = "";
            SalvarOuAtualizarHash(usuarioLocal, senhaHash);
        }

        private void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            string usuarioAlterar = txtUsuarioAlterar.Text.Trim();
            string senhaAtual = txtSenhaAtual.Text.Trim();
            string novaSenha = txtNovaSenha.Text.Trim();

            Usuario u = usuarios.FirstOrDefault(us => us.Nome == usuarioAlterar);

            if (u == null)
            {
                MessageBox.Show("Usuário não existe!");
                return;
            }

            if (u.Senha != GerarHash(senhaAtual))
            {
                MessageBox.Show("Senha atual incorreta!");
                return;
            }

            if (novaSenha.Length > 8)
            {
                MessageBox.Show("Nova senha deve ter no máximo 8 caracteres!");
                return;
            }

            string novoHash = GerarHash(novaSenha);
            u.Senha = novoHash;

            // ✅ SALVA ALTERAÇÃO NO TXT
            SalvarOuAtualizarHash(usuarioAlterar, novoHash);

            MessageBox.Show("Senha alterada com sucesso!");
            SalvarOuAtualizarHash(usuarioAlterar, novoHash);
        }

        private void SalvarOuAtualizarHash(string usuario, string hash)
        {
            try
            {
                string pasta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads",
                    "hash"
                );

                if (!Directory.Exists(pasta))
                    Directory.CreateDirectory(pasta);

                string caminho = Path.Combine(pasta, "usuarios.txt");

                List<string> linhas = new List<string>();

                // Se o arquivo existir, lê tudo
                if (File.Exists(caminho))
                    linhas = File.ReadAllLines(caminho).ToList();

                bool atualizado = false;

                for (int i = 0; i < linhas.Count; i++)
                {
                    if (linhas[i].StartsWith($"Usuario: {usuario} |"))
                    {
                        linhas[i] = $"Usuario: {usuario} | Hash: {hash}";
                        atualizado = true;
                        break;
                    }
                }

                // Se não encontrou, adiciona novo
                if (!atualizado)
                {
                    linhas.Add($"Usuario: {usuario} | Hash: {hash}");
                }

                // Reescreve o arquivo
                File.WriteAllLines(caminho, linhas);

                // Abre no bloco de notas
                System.Diagnostics.Process.Start("notepad.exe", caminho);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}

internal class Usuario
{
    public string Nome { get; internal set; }
    public string Senha { get; internal set; }
}


