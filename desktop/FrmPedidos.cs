using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MercadoDeepzDesktop.Repository;

namespace MercadoDeepzDesktop
{
    public partial class FrmPedidos : Form
    {
        public FrmPedidos()
        {
            InitializeComponent();

            // 🎨 ESTILO DO GRID
            dgvPedidos.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvPedidos.DefaultCellStyle.BackColor = Color.FromArgb(20, 30, 60);
            dgvPedidos.DefaultCellStyle.ForeColor = Color.White;
            dgvPedidos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 102, 0);
            dgvPedidos.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvPedidos.EnableHeadersVisualStyles = false;
            dgvPedidos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 15, 30);
            dgvPedidos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = "SELECT * FROM pedidos_frete";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPedidos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados:\n\n" + ex.Message);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            FrmCadastrarPedido tela = new FrmCadastrarPedido();
            tela.ShowDialog();
        }

    }
}

