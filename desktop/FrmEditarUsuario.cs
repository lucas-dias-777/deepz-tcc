using MercadoDeepzDesktop.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MercadoDeepzDesktop
{
    public partial class FrmEditarUsuario : Form
    {
               public FrmEditarUsuario()
        {
            InitializeComponent();
        }

        public int IdUsuario;

        public void CarregarDados(
    int id,
    string nome,
    string email,
    string tipo,
    string status
)
        {
            IdUsuario = id;

            txtNome.Text = nome;

            txtEmail.Text = email;

            cbNivel.Text = tipo;

            cbStatus.Text = status;
        }

        private void btnSalvarAlteracoes_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao db =
                    new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
        UPDATE usuarios
        SET
            nome = @nome,
            email = @email,
            tipo_usuario = @tipo,
            status_cadastro = @status
        WHERE
            id_usuario = @id";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@id",
                        IdUsuario
                    );

                    cmd.Parameters.AddWithValue(
                        "@nome",
                        txtNome.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@email",
                        txtEmail.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@tipo",
                        cbNivel.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@status",
                        cbStatus.Text
                    );

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Usuário atualizado!"
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );
            }
        }
    }

}






