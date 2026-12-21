using MercadoDeepzDesktop.Repository;
using Microsoft.VisualBasic;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MercadoDeepzDesktop
{
    public partial class FrmEntregas : Form
    {
        public FrmEntregas()
        {
            InitializeComponent();

            cbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CarregarEntregas(string status = "Todos")
        {
            try
            {
                dgvEntregas.Rows.Clear();

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                    SELECT 
                        pf.id_pedido,
                        pf.origem,
                        pf.destino,
                        ISNULL(m.nome_completo, 'Não atribuído') AS motorista,
                        pf.valor_total,
                        pf.status_pedido,
                        pf.data_agendada,
                        pf.data_finalizacao,
                        pf.data_cancelamento
                    FROM pedidos_frete pf
                    LEFT JOIN motoristas m 
                        ON pf.id_motorista = m.id_motorista
                    WHERE (@status = 'Todos' OR pf.status_pedido = @status)
                    ORDER BY pf.data_agendada DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@status", status);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        decimal valor = reader["valor_total"] != DBNull.Value
                            ? Convert.ToDecimal(reader["valor_total"])
                            : 0;

                        string data = reader["data_agendada"] != DBNull.Value
                            ? Convert.ToDateTime(reader["data_agendada"])
                                .ToString("dd/MM/yyyy HH:mm")
                            : "-";

                        string dataFinalizacao = reader["data_finalizacao"] != DBNull.Value
                            ? Convert.ToDateTime(reader["data_finalizacao"])
                                .ToString("dd/MM/yyyy HH:mm")
                            : "-";

                        string dataCancelamento = reader["data_cancelamento"] != DBNull.Value
                            ? Convert.ToDateTime(reader["data_cancelamento"])
                                .ToString("dd/MM/yyyy HH:mm")
                            : "-";

                        dgvEntregas.Rows.Add(
                            reader["id_pedido"].ToString(),
                            reader["origem"].ToString(),
                            reader["destino"].ToString(),
                            reader["motorista"].ToString(),
                            "R$ " + valor.ToString("N2"),
                            reader["status_pedido"].ToString(),
                            data,
                            dataFinalizacao,
                            dataCancelamento
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar entregas: " + ex.Message);
            }
        }

        private void FrmEntregas_Load(object sender, EventArgs e)
        {
            CarregarEntregas();

            dgvEntregas.ThemeStyle.HeaderStyle.HeaightSizeMode =
    DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvEntregas.ColumnHeadersHeight = 45;

            dgvEntregas.CellFormatting +=DgvEntregas_CellFormatting;
        }

        private void DgvEntregas_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string status =
                dgvEntregas.Rows[e.RowIndex]
                .Cells["colStatus"]
                .Value?.ToString();

            if (string.IsNullOrEmpty(status))
                return;

            if (e.ColumnIndex ==
                dgvEntregas.Columns["colStatus"].Index)
            {
                switch (status)
                {
                    case "Finalizado":

                        e.CellStyle.ForeColor =
                            Color.LimeGreen;

                        break;

                    case "Cancelado":

                        e.CellStyle.ForeColor =
                            Color.Red;

                        break;

                    case "Pendente":

                        e.CellStyle.ForeColor =
                            Color.Gold;

                        break;

                    case "Em andamento":

                        e.CellStyle.ForeColor =
                            Color.DodgerBlue;

                        break;
                }
            }
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarEntregas(cbStatus.Text);
        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEntregas.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um pedido!");
                    return;
                }

                int idPedido = Convert.ToInt32(
                    dgvEntregas.CurrentRow.Cells["colId"].Value
                );

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                    SELECT 
                        pf.id_pedido,
                        pf.origem,
                        pf.destino,
                        pf.valor_total,
                        pf.status_pedido,
                        pf.data_agendada,
                        pf.data_finalizacao,
                        pf.data_cancelamento,
                        ISNULL(m.nome_completo, 'Não atribuído') AS motorista
                    FROM pedidos_frete pf
                    LEFT JOIN motoristas m 
                        ON pf.id_motorista = m.id_motorista
                    WHERE pf.id_pedido = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", idPedido);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string dataFinalizacao = reader["data_finalizacao"] != DBNull.Value
                            ? Convert.ToDateTime(reader["data_finalizacao"])
                                .ToString("dd/MM/yyyy HH:mm")
                            : "Não finalizado";

                        string dataCancelamento = reader["data_cancelamento"] != DBNull.Value
                            ? Convert.ToDateTime(reader["data_cancelamento"])
                                .ToString("dd/MM/yyyy HH:mm")
                            : "Não cancelado";

                        string info =
                            "🚚 PEDIDO #" + reader["id_pedido"] + "\n\n" +
                            "📍 Origem: " + reader["origem"] + "\n" +
                            "🏁 Destino: " + reader["destino"] + "\n" +
                            "👨‍✈️ Motorista: " + reader["motorista"] + "\n" +
                            "💰 Valor: R$ " + reader["valor_total"] + "\n" +
                            "📦 Status: " + reader["status_pedido"] + "\n" +
                            "📅 Agendado: " + reader["data_agendada"] + "\n" +
                            "✅ Finalizado em: " + dataFinalizacao + "\n" +
                            "❌ Cancelado em: " + dataCancelamento;

                        MessageBox.Show(info, "Detalhes do Pedido");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnAtualizarStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEntregas.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um pedido!");
                    return;
                }

                int idPedido = Convert.ToInt32(
                    dgvEntregas.CurrentRow.Cells["colId"].Value
                );

                string novoStatus = Interaction.InputBox(
                    "Digite o novo status:\n\nPendente\nEm andamento\nFinalizado\nCancelado",
                    "Atualizar Status",
                    "Em andamento"
                );

                if (string.IsNullOrWhiteSpace(novoStatus))
                {
                    return;
                }

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query;

                    if (novoStatus.Trim().ToLower() == "finalizado")
                    {
                        query = @"
                        UPDATE pedidos_frete
                        SET 
                            status_pedido = @status,
                            data_finalizacao = GETDATE()
                        WHERE id_pedido = @id";
                    }
                    else if (novoStatus.Trim().ToLower() == "cancelado")
                    {
                        query = @"
                        UPDATE pedidos_frete
                        SET 
                            status_pedido = @status,
                            data_cancelamento = GETDATE()
                        WHERE id_pedido = @id";
                    }
                    else
                    {
                        query = @"
                        UPDATE pedidos_frete
                        SET status_pedido = @status
                        WHERE id_pedido = @id";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@status", novoStatus);
                    cmd.Parameters.AddWithValue("@id", idPedido);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Status atualizado com sucesso!");

                CarregarEntregas(cbStatus.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEntregas.CurrentRow == null)
                {
                    MessageBox.Show("Selecione um pedido!");
                    return;
                }

                int idPedido = Convert.ToInt32(
                    dgvEntregas.CurrentRow.Cells["colId"].Value
                );

                string statusAtual =
                    dgvEntregas.CurrentRow.Cells["colStatus"]
                    .Value.ToString();

                if (statusAtual == "Cancelado")
                {
                    MessageBox.Show(
                        "Este pedido já está cancelado!"
                    );
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente cancelar este pedido?",
                    "Confirmar Cancelamento",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resposta == DialogResult.No)
                    return;

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
            UPDATE pedidos_frete
            SET
                status_pedido = 'Cancelado',
                data_cancelamento = GETDATE()
            WHERE id_pedido = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", idPedido);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Pedido cancelado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                CarregarEntregas(cbStatus.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao cancelar pedido: " + ex.Message
                );
            }
        }
    }
}