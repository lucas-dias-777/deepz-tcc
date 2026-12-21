using MercadoDeepzDesktop.Repository;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;


namespace MercadoDeepzDesktop
{
    public partial class FrmMotoristas : Form
    {
        public FrmMotoristas()
        {
            InitializeComponent();

            dgvMotoristas.CellFormatting += dgvMotoristas_CellFormatting;

            CarregarMotoristas();
        }

        private void dgvMotoristas_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMotoristas.Columns[e.ColumnIndex].Name != "colStatus")
                return;

            if (e.Value == null)
                return;

            string status = e.Value.ToString();

            switch (status)
            {
                case "Ativo":
                    e.CellStyle.ForeColor = Color.LimeGreen;
                    break;

                case "Pendente":
                    e.CellStyle.ForeColor = Color.Gold;
                    break;

                case "Bloqueado":
                    e.CellStyle.ForeColor = Color.Red;
                    break;

                case "Inativo":
                    e.CellStyle.ForeColor = Color.Gray;
                    break;

                case "Férias":
                    e.CellStyle.ForeColor = Color.DeepSkyBlue;
                    break;
            }

            e.CellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private void CarregarMotoristas()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
SELECT
    m.id_motorista,
    m.nome_completo,
    m.telefone,
    m.cnh_categoria,
    m.cnh_validade,
    m.num_corridas,
    m.nota_media,
    u.email,
    u.status_cadastro
FROM motoristas m
INNER JOIN usuarios u
    ON m.id_motorista = u.id_usuario
";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvMotoristas.DataSource = dt;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }

        }
        private void btnNovoMotorista_Click(object sender, EventArgs e)
        {
            FrmNovoMotorista tela = new FrmNovoMotorista();
            tela.ShowDialog();

            CarregarMotoristas(); // 🔥 atualiza tabela depois de fechar
        }
        private int ObterIdSelecionado()
        {
            if (dgvMotoristas.CurrentRow == null)
                return 0;

            if (dgvMotoristas.CurrentRow.Cells["colId"].Value == null)
                return 0;

            return Convert.ToInt32(
                dgvMotoristas.CurrentRow.Cells["colId"].Value
            );
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int id = ObterIdSelecionado();

            if (id == 0)
            {
                MessageBox.Show("Selecione um motorista!");
                return;
            }

            var confirm = MessageBox.Show(
                "Deseja excluir este motorista?",
                "Confirmação",
                MessageBoxButtons.YesNo);

            if (confirm == DialogResult.No)
                return;

            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"

                        DELETE FROM movimentacoes_financeiras
                        WHERE id_pedido IN
                        (
                            SELECT id_pedido
                            FROM pedidos_frete
                            WHERE id_motorista = @id
                        );

                        DELETE FROM pedidos_frete
                        WHERE id_motorista = @id;

                        DELETE FROM motoristas
                        WHERE id_motorista = @id;

                        DELETE FROM usuarios
                        WHERE id_usuario = @id;

                        ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Motorista excluído!");

                CarregarMotoristas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int id = ObterIdSelecionado();

            if (id == 0)
            {
                MessageBox.Show("Selecione um motorista!");
                return;
            }

            FrmNovoMotorista tela = new FrmNovoMotorista(id);
            tela.ShowDialog();

            CarregarMotoristas(); // 🔥 atualiza
        }

        private void btnAprovar_Click(object sender, EventArgs e)
        {
            int id = ObterIdSelecionado();

            string statusAtual =
    dgvMotoristas.CurrentRow
    .Cells["colStatus"]
    .Value
    .ToString();

            if (statusAtual != "Pendente")
            {
                MessageBox.Show(
                    "Somente motoristas pendentes podem ser aprovados.");

                return;
            }

            if (id == 0)
            {
                MessageBox.Show("Selecione um motorista.");
                return;
            }

            DialogResult resposta =
                MessageBox.Show(
                    "Deseja aprovar este motorista?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                UPDATE usuarios
                SET status_cadastro = 'Ativo'
                WHERE id_usuario = @id";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Motorista aprovado com sucesso!");

                CarregarMotoristas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void txtPesquisar_TextChanged(
    object sender,
    EventArgs e)
        {
            string pesquisa =
                txtPesquisar.Text
                .Trim()
                .ToLower();

            CurrencyManager cm =
                (CurrencyManager)BindingContext[dgvMotoristas.DataSource];

            cm.SuspendBinding();

            foreach (DataGridViewRow row in dgvMotoristas.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool encontrou = false;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null)
                    {
                        string texto =
                            cell.Value
                            .ToString()
                            .ToLower();

                        if (texto.Contains(pesquisa))
                        {
                            encontrou = true;
                            break;
                        }
                    }
                }

                row.Visible = encontrou;
            }

            cm.ResumeBinding();
        }
    }
    }
