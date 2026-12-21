using MercadoDeepzDesktop.Repository;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace MercadoDeepzDesktop
{
    public partial class FrmFinancas : Form
    {
        public FrmFinancas()
        {
            InitializeComponent();
        }

        private void CarregarFinancas()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    // =========================
                    // RECEITA TOTAL
                    // =========================

                    string queryReceita = @"
            SELECT ISNULL(SUM(valor),0)
            FROM movimentacoes_financeiras
            WHERE tipo_movimentacao = 'Receita'";

                    SqlCommand cmdReceita =
                        new SqlCommand(queryReceita, conn);

                    decimal receita =
                        Convert.ToDecimal(
                            cmdReceita.ExecuteScalar()
                        );

                    lblReceita.Text =
                        "R$ " + receita.ToString("N2");

                    // =========================
                    // GANHOS HOJE
                    // =========================

                    string queryHoje = @"
            SELECT ISNULL(SUM(valor),0)
            FROM movimentacoes_financeiras
            WHERE
                tipo_movimentacao = 'Receita'
                AND CAST(data_movimentacao AS DATE)
                = CAST(GETDATE() AS DATE)";

                    SqlCommand cmdHoje =
                        new SqlCommand(queryHoje, conn);

                    decimal ganhosHoje =
                        Convert.ToDecimal(
                            cmdHoje.ExecuteScalar()
                        );

                    lblHoje.Text =
                        "R$ " + ganhosHoje.ToString("N2");

                    // =========================
                    // CANCELAMENTOS
                    // =========================

                    string queryCancelamentos = @"
            SELECT COUNT(*)
            FROM movimentacoes_financeiras
            WHERE tipo_movimentacao = 'Cancelamento'";

                    SqlCommand cmdCancelamentos =
                        new SqlCommand(
                            queryCancelamentos,
                            conn
                        );

                    int cancelamentos =
                        Convert.ToInt32(
                            cmdCancelamentos.ExecuteScalar()
                        );

                    lblCancelamentos.Text =
                        cancelamentos.ToString();

                    // =========================
                    // TOTAL MOVIMENTAÇÕES
                    // =========================

                    string queryMovimentacoes = @"
            SELECT COUNT(*)
            FROM movimentacoes_financeiras";

                    SqlCommand cmdMovimentacoes =
                        new SqlCommand(
                            queryMovimentacoes,
                            conn
                        );

                    int movimentacoes =
                        Convert.ToInt32(
                            cmdMovimentacoes.ExecuteScalar()
                        );

                    lblFinalizados.Text =
                        movimentacoes.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar financeiro: "
                    + ex.Message
                );
            }
        }

        private void FrmFinancas_Load(
    object sender,
    EventArgs e
)
        {
            CarregarFinancas();

            CarregarMovimentacoes();

            dgvMovimentacoes.CellFormatting += DgvMovimentacoes_CellFormatting;

            dgvMovimentacoes.ThemeStyle.RowsStyle.BackColor =
    Color.FromArgb(17, 28, 52);

            dgvMovimentacoes.ThemeStyle.RowsStyle.ForeColor =
                Color.White;

            dgvMovimentacoes.CellBorderStyle =
    DataGridViewCellBorderStyle.Single;

            dgvMovimentacoes.GridColor =
                Color.FromArgb(55, 65, 95);

            dgvMovimentacoes.Columns["colId"].Width = 50;
            dgvMovimentacoes.Columns["colPedido"].Width = 80;
            dgvMovimentacoes.Columns["colTIpo"].Width = 120;
            dgvMovimentacoes.Columns["colValor"].Width = 120;
            dgvMovimentacoes.Columns["colPagamento"].Width = 150;

            dgvMovimentacoes.Columns["colDescricao"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvMovimentacoes.Columns["colData"].Width = 140;
        }


        private void CarregarMovimentacoes()
        {
            try
            {
                dgvMovimentacoes.Rows.Clear();

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
            SELECT
                id_movimentacao,
                id_pedido,
                tipo_movimentacao,
                valor,
                forma_pagamento,
                descricao,
                data_movimentacao
            FROM movimentacoes_financeiras
            ORDER BY data_movimentacao DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        decimal valor =
                            Convert.ToDecimal(reader["valor"]);

                        string data =
                            Convert.ToDateTime(
                                reader["data_movimentacao"]
                            ).ToString("dd/MM/yyyy HH:mm");

                        dgvMovimentacoes.Rows.Add(
                            reader["id_movimentacao"],
                            reader["id_pedido"],
                            reader["tipo_movimentacao"],
                            "R$ " + valor.ToString("N2"),
                            reader["forma_pagamento"],
                            reader["descricao"],
                            data
                        );

                        // CORES

                        string tipo =
    reader["tipo_movimentacao"].ToString();

                        int ultimaLinha =
                            dgvMovimentacoes.Rows.Count - 1;

                        DataGridViewRow row =
                            dgvMovimentacoes.Rows[ultimaLinha];

                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar movimentações: "
                    + ex.Message
                );
            }
        }

        private void DgvMovimentacoes_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string tipo =
                dgvMovimentacoes.Rows[e.RowIndex]
                .Cells["colTIpo"]
                .Value?.ToString();

            if (string.IsNullOrEmpty(tipo))
                return;

            if (tipo == "Receita")
            {
                if (e.ColumnIndex == 2 || e.ColumnIndex == 3)
                {
                    e.CellStyle.ForeColor =
                        Color.LimeGreen;
                }
            }
            else if (tipo == "Cancelamento")
            {
                if (e.ColumnIndex == 2 || e.ColumnIndex == 3)
                {
                    e.CellStyle.ForeColor =
                        Color.Red;
                }
            }
        }

        private void CarregarMovimentacoesPorData()
        {
            try
            {
                dgvMovimentacoes.Rows.Clear();

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
            SELECT
                id_movimentacao,
                id_pedido,
                tipo_movimentacao,
                valor,
                forma_pagamento,
                descricao,
                data_movimentacao
            FROM movimentacoes_financeiras
            WHERE CAST(data_movimentacao AS DATE) =
                  CAST(@dataFiltro AS DATE)
            ORDER BY data_movimentacao DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@dataFiltro",
                        dtpDataFiltro.Value.Date
                    );

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        decimal valor =
                            Convert.ToDecimal(reader["valor"]);

                        string data =
                            Convert.ToDateTime(
                                reader["data_movimentacao"]
                            ).ToString("dd/MM/yyyy HH:mm");

                        dgvMovimentacoes.Rows.Add(
                            reader["id_movimentacao"],
                            reader["id_pedido"],
                            reader["tipo_movimentacao"],
                            "R$ " + valor.ToString("N2"),
                            reader["forma_pagamento"],
                            reader["descricao"],
                            data
                        );

                        string tipo =
    reader["tipo_movimentacao"].ToString();
                        MessageBox.Show(tipo);

                        int ultimaLinha =
                            dgvMovimentacoes.Rows.Count - 1;

                        DataGridViewRow row =
                            dgvMovimentacoes.Rows[ultimaLinha];

                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao filtrar movimentações: "
                    + ex.Message
                );
            }
        }

        private void btnAtualizar_Click(
    object sender,
    EventArgs e
)
        {
            CarregarFinancas();

            CarregarMovimentacoes();

            MessageBox.Show(
                "Dados atualizados com sucesso!"
            );
        }

        private void btnExportar_Click(
    object sender,
    EventArgs e
)
        {
            try
            {
                SaveFileDialog salvar =
                    new SaveFileDialog();

                salvar.Filter =
                    "PDF (*.pdf)|*.pdf";

                salvar.FileName =
    "RelatorioFinanceiro_" +
    DateTime.Now.ToString("dd-MM-yyyy") +
    ".pdf";

                if (salvar.ShowDialog() == DialogResult.OK)
                {
                    Document documento =
                        new Document(PageSize.A4);

                    PdfWriter.GetInstance(
                        documento,
                        new FileStream(
                            salvar.FileName,
                            FileMode.Create
                        )
                    );

                    documento.Open();

                    // ===================================
                    // LOGO
                    // ===================================

                    string caminhoLogo =
                        Path.Combine(
                            Application.StartupPath,
                            "Resources",
                            "logo_deepz.png"
                        );

                    if (File.Exists(caminhoLogo))
                    {
                        iTextSharp.text.Image logo =
                            iTextSharp.text.Image.GetInstance(
                                caminhoLogo
                            );

                        logo.ScaleToFit(120f, 120f);

                        logo.Alignment =
                            Element.ALIGN_CENTER;

                        documento.Add(logo);
                    }

                    // ===================================
                    // TÍTULO
                    // ===================================

                    iTextSharp.text.Font fonteTitulo =
    FontFactory.GetFont(
        FontFactory.HELVETICA_BOLD,
        22
    );

                    Paragraph titulo =
                        new Paragraph( "RELATÓRIO FINANCEIRO",
                            fonteTitulo
                        );

                    titulo.Alignment =
                        Element.ALIGN_CENTER;

                    documento.Add(titulo);

                    // ===================================
                    // DATA DE EMISSÃO
                    // ===================================

                    Paragraph dataRelatorio =
                        new Paragraph(
                            "\nEmitido em: "
                            + DateTime.Now.ToString(
                                "dd/MM/yyyy HH:mm"
                            )
                            + "\n\n"
                        );

                    dataRelatorio.Alignment =
                        Element.ALIGN_CENTER;

                    documento.Add(dataRelatorio);

                    // TABELA PDF

                    decimal totalReceitas = 0;
                    decimal totalCancelamentos = 0;

                    foreach (DataGridViewRow row
                        in dgvMovimentacoes.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string tipo =
                            row.Cells["colTIpo"]
                            .Value?.ToString();

                        string valorTexto =
                                row.Cells["colValor"].Value?.ToString().Replace("R$", "").Trim();

                        decimal valor;

                        if (
                            decimal.TryParse(
                                valorTexto,
                                out valor
                            )
                        )
                        {
                            if (tipo == "Receita")
                                totalReceitas += valor;

                            else if (tipo == "Cancelamento")
                                totalCancelamentos += valor;
                        }
                    }

                    Paragraph resumo =
                        new Paragraph(
                            "RESUMO FINANCEIRO\n\n" +
                            $"Receitas: R$ {totalReceitas:N2}\n" +
                            $"Cancelamentos: R$ {totalCancelamentos:N2}\n" +
                            $"Saldo Líquido: R$ {(totalReceitas - totalCancelamentos):N2}\n\n"
                        );

                    documento.Add(resumo);

                    PdfPTable tabela =
                        new PdfPTable(
                            dgvMovimentacoes.Columns.Count
                        );

                    tabela.WidthPercentage = 100;

                    // CABEÇALHOS

                    foreach (DataGridViewColumn coluna
    in dgvMovimentacoes.Columns)
                    {
                        PdfPCell cell =
                            new PdfPCell(
                                new Phrase(
                                    coluna.HeaderText,
                                    FontFactory.GetFont(
                                        FontFactory.HELVETICA_BOLD,
                                        10,
                                        BaseColor.WHITE
                                    )
                                )
                            );

                        cell.BackgroundColor =
                            new BaseColor(
                                32,
                                46,
                                84
                            );

                        cell.HorizontalAlignment =
                            Element.ALIGN_CENTER;

                        tabela.AddCell(cell);
                    }

                    // LINHAS

                    foreach (DataGridViewRow row
                        in dgvMovimentacoes.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell
                                in row.Cells)
                            {
                                tabela.AddCell(
                                    cell.Value?.ToString()
                                );
                            }
                        }
                    }

                    documento.Add(tabela);

                    documento.Close();

                    MessageBox.Show(
                        "PDF exportado com sucesso!"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao exportar PDF: "
                    + ex.Message
                );
            }
        }

        private void dtpFiltroData_ValueChanged(object sender, EventArgs e)
        {
            CarregarMovimentacoesPorData();
        }

        private void txtPesquisar_TextChanged(
    object sender,
    EventArgs e
)
        {
            string pesquisa =
                txtPesquisar.Text
                .ToLower()
                .Trim();

            foreach (DataGridViewRow row
                in dgvMovimentacoes.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool encontrou = false;

                foreach (DataGridViewCell cell
                    in row.Cells)
                {
                    if (
                        cell.Value != null &&
                        cell.Value
                            .ToString()
                            .ToLower()
                            .Contains(pesquisa)
                    )
                    {
                        encontrou = true;
                        break;
                    }
                }

                row.Visible = encontrou;
            }
        }
    }
}