using MercadoDeepzDesktop.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MercadoDeepzDesktop
{
    public partial class FrmDashboardHome : Form
    {
        public FrmDashboardHome()
        {
            InitializeComponent();
        }

        private void FrmDashboardHome_Load(object sender, EventArgs e)
        {
            {
                lblTitulo.Text = "Olá, " + SessaoUsuario.Nome;

                CarregarPedidosGrid();

                CarregarResumoFinanceiro();

                CarregarIndicadores();

                CarregarAlertas();
            }
        }

        private void CarregarPedidosGrid()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                                    SELECT TOP 10
                                    origem,
                                    destino,
                                    valor_total,
                                    status_pedido,
                                    data_agendada
                                    FROM pedidos_frete
                                    ORDER BY data_agendada DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    dgvPedidos.Rows.Clear();

                    while (reader.Read())
                    {
                        string origem =
    reader["origem"] == DBNull.Value
    ? "-"
    : reader["origem"].ToString();

                        string destino =
                            reader["destino"] == DBNull.Value
                            ? "-"
                            : reader["destino"].ToString();

                        decimal valor =
                            reader["valor_total"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(reader["valor_total"]);

                        string status =
                            reader["status_pedido"] == DBNull.Value
                            ? "-"
                            : reader["status_pedido"].ToString();

                        string dataPedido =
                            reader["data_agendada"] == DBNull.Value
                            ? "-"
                            : Convert.ToDateTime(reader["data_agendada"])
                              .ToString("dd/MM/yyyy");

                        dgvPedidos.Rows.Add(
                            origem,
                            destino,
                            "R$ " + valor.ToString("N2"),
                            status,
                            dataPedido
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar pedidos: " + ex.Message);
            }
        }

        private void CarregarIndicadores()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    // ENTREGAS HOJE

                    string sqlEntregas = @"
            SELECT COUNT(*)
            FROM pedidos_frete
            WHERE CAST(data_agendada AS DATE) =
                  CAST(GETDATE() AS DATE)";

                    SqlCommand cmdEntregas =
                        new SqlCommand(sqlEntregas, conn);

                    int entregasHoje =
                        Convert.ToInt32(
                            cmdEntregas.ExecuteScalar());

                    lblEntregasHoje.Text =
                        entregasHoje.ToString();

                    // FATURAMENTO HOJE

                    string sqlFaturamento = @"
            SELECT ISNULL(SUM(valor_total),0)
            FROM pedidos_frete
            WHERE status_pedido = 'Finalizado'
            AND CAST(data_agendada AS DATE) =
                CAST(GETDATE() AS DATE)";

                    SqlCommand cmdFat =
                        new SqlCommand(sqlFaturamento, conn);

                    decimal faturamentoHoje =
                        Convert.ToDecimal(
                            cmdFat.ExecuteScalar());

                    lblFaturamento.Text =
                        "R$ " +
                        faturamentoHoje.ToString("N0");

                    // PEDIDOS PENDENTES

                    string sqlPendentes = @"
            SELECT COUNT(*)
            FROM pedidos_frete
            WHERE status_pedido = 'Pendente'";

                    SqlCommand cmdPendentes =
                        new SqlCommand(sqlPendentes, conn);

                    int pendentes =
                        Convert.ToInt32(
                            cmdPendentes.ExecuteScalar());

                    lblPendentes.Text =
                        pendentes.ToString();

                    // MOTORISTAS

                    string sqlMotoristas = @"
            SELECT COUNT(*)
            FROM motoristas";

                    SqlCommand cmdMotoristas =
                        new SqlCommand(sqlMotoristas, conn);

                    int motoristas =
                        Convert.ToInt32(
                            cmdMotoristas.ExecuteScalar());

                    lblMotoristas.Text =
                        motoristas.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar indicadores: "
                    + ex.Message);
            }
        }
        private void CarregarResumoFinanceiro()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    // RECEITAS

                    string sqlReceitas = @"
            SELECT ISNULL(SUM(valor),0)
            FROM movimentacoes_financeiras
            WHERE tipo_movimentacao = 'Receita'";

                    decimal receitas =
                        Convert.ToDecimal(
                            new SqlCommand(sqlReceitas, conn)
                            .ExecuteScalar());

                    // DESPESAS / CANCELAMENTOS

                    string sqlDespesas = @"
            SELECT ISNULL(SUM(valor),0)
            FROM movimentacoes_financeiras
            WHERE tipo_movimentacao = 'Cancelamento'";

                    decimal despesas =
                        Convert.ToDecimal(
                            new SqlCommand(sqlDespesas, conn)
                            .ExecuteScalar());

                    // GARANTE VALOR POSITIVO

                    despesas = Math.Abs(despesas);

                    decimal lucroLiquido =
                        receitas - despesas;

                    lblFaturamentoMes.Text =
                        "R$ " + receitas.ToString("N2");

                    lblDespesas.Text =
                        "R$ " + despesas.ToString("N2");

                    lblLucroLiquido.Text =
                        "R$ " + lucroLiquido.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar resumo financeiro: "
                    + ex.Message);
            }
        }


        private void ArredondarControle(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(control.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(control.Width - radius, control.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, control.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);

        }

        private void dgvPedidos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPedidos.Columns[e.ColumnIndex].Name == "colStatus")
            {
                if (e.Value == null) return;

                string status = e.Value.ToString();

                if (status == "Pendente")
                    e.CellStyle.ForeColor = Color.Yellow;

                if (status == "Finalizado")
                    e.CellStyle.ForeColor = Color.Lime;

                if (status == "Em andamento")
                    e.CellStyle.ForeColor = Color.Cyan;
            }
        }

        private void CarregarAlertas()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
            SELECT COUNT(*)
            FROM pedidos_frete
            WHERE status_pedido = 'Pendente'";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    int pendentes =
                        (int)cmd.ExecuteScalar();

                    if (pendentes == 0)
                    {
                        lblAlertas.ForeColor =
                            Color.LimeGreen;

                        lblAlertas.Text =
                            "✓ Nenhum alerta encontrado";
                    }
                    else
                    {
                        lblAlertas.ForeColor =
                            Color.Gold;

                        lblAlertas.Text =
                            "⚠ Existem "
                            + pendentes +
                            " pedidos pendentes";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro alertas: "
                    + ex.Message);
            }
        }
        private void lnkVerTodos_LinkClicked(
    object sender,
    LinkLabelLinkClickedEventArgs e)
        {
            FrmCadastrarPedido principal =
                this.ParentForm as FrmCadastrarPedido;

            if (principal != null)
            {
                principal.AbrirTelaEntregas();
            }
        }

        private void btnCadastrarMotorista_Click(object sender, EventArgs e)
        {
            FrmNovoMotorista tela = new FrmNovoMotorista();
            tela.ShowDialog();
        }

        private void lnkVerPedidos_LinkClicked(
    object sender,
    LinkLabelLinkClickedEventArgs e)
        {
            FrmCadastrarPedido principal =
                Application.OpenForms["FrmCadastrarPedido"]
                as FrmCadastrarPedido;

            if (principal != null)
            {
                principal.AbrirTelaEntregas();
            }
        }

        private void btnRelatorios_Click(
    object sender,
    EventArgs e)
        {
            FrmCadastrarPedido principal =
                Application.OpenForms["FrmCadastrarPedido"]
                as FrmCadastrarPedido;

            if (principal != null)
            {
                principal.AbrirTelaFinancas();
            }
        }

        private void btnNovoUsuario_Click(
    object sender,
    EventArgs e)
        {
            FrmCadastrarPedido principal =
                Application.OpenForms["FrmCadastrarPedido"]
                as FrmCadastrarPedido;

            if (principal != null)
            {
                principal.AbrirTelaUsuarios();
            }
        }

        private void btnEntregas_Click(
    object sender,
    EventArgs e)
        {
            FrmCadastrarPedido principal =
                Application.OpenForms["FrmCadastrarPedido"]
                as FrmCadastrarPedido;

            if (principal != null)
            {
                principal.AbrirTelaEntregas();
            }
        }
    }
}
