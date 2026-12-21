using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using MercadoDeepzDesktop.Repository;

namespace MercadoDeepzDesktop
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            TestarConexao();
        }

        private void TestarConexao()
        {
            try
            {
                Conexao conexao = new Conexao();

                using (SqlConnection conn = conexao.ObterConexao())
                {
                    conn.Open();
                    MessageBox.Show("Conectou com o banco deepz!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}
