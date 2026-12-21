using MercadoDeepzDesktop.Repository;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MercadoDeepzDesktop
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            this.AcceptButton = btnEntrar;
        }

        private void btnEntrar_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        id_usuario,
                        nome,
                        email,
                        tipo_usuario
                    FROM usuarios
                    WHERE
                        email = @email
                        AND senha = @senha
                        AND tipo_usuario IN ('admin', 'operador')";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@email",
                        txtEmail.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@senha",
                        txtSenha.Text
                    );

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // =========================
                        // SALVAR SESSÃO
                        // =========================

                        SessaoUsuario.IdUsuario =
                            Convert.ToInt32(
                                reader["id_usuario"]
                            );

                        SessaoUsuario.Nome =
                        reader["nome"].ToString();

                        SessaoUsuario.Email =
                            reader["email"].ToString();

                        SessaoUsuario.TipoUsuario =
                            reader["tipo_usuario"].ToString();

                        MessageBox.Show(
                            "Login realizado com sucesso!"
                        );

                        // =========================
                        // ABRIR MENU PRINCIPAL
                        // =========================

                        FrmCadastrarPedido tela =
                            new FrmCadastrarPedido();

                        tela.Show();

                        this.Hide();

                        tela.FormClosed +=
                            (s, args) => this.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Acesso negado!\n\nSomente administradores e operadores podem acessar o painel."
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro: " + ex.Message
                );
            }
        }

        private void linkLabel1_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e
        )
        {
            string numero =
                "5511950950615";

            string mensagem =
                "Olá, esqueci minha senha do sistema Deepz Transportes. Pode me ajudar?";

            string url =
                $"https://wa.me/{numero}?text={Uri.EscapeDataString(mensagem)}";

            System.Diagnostics.Process.Start(url);
        }
    }
}