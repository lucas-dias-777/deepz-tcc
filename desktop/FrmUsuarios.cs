using MercadoDeepzDesktop.Repository;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;


namespace MercadoDeepzDesktop
{
    public partial class FrmUsuarios : Form
    {

        private int idUsuarioSelecionado = 0;
        public FrmUsuarios()
        {
            InitializeComponent();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            CarregarUsuarios();
            CarregarCards();

            // =========================
            // COMBO NIVEL
            // =========================

            cbNivel.Items.Clear();

            cbNivel.Items.Add("admin");
            cbNivel.Items.Add("operador");
            cbNivel.Items.Add("cliente");
            cbNivel.Items.Add("motorista");

            // =========================
            // COMBO STATUS
            // =========================

            cbStatus.Items.Clear();

            cbStatus.Items.Add("Ativo");
            cbStatus.Items.Add("Férias");
            cbStatus.Items.Add("Inativo");

            // =========================
            // ITEM PADRÃO
            // =========================

            cbNivel.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;

            // =========================
            // CARREGAR TABELA
            // =========================

            dgvUsuarios.CellBorderStyle =
    DataGridViewCellBorderStyle.Single;

            dgvUsuarios.GridColor =
                Color.FromArgb(55, 65, 95);

            CarregarUsuarios();
        }

        private void CarregarUsuarios()
        {
            try
            {
                dgvUsuarios.Rows.Clear();

                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        id_usuario,
                        nome,
                        email,
                        tipo_usuario,
                        status_cadastro,
                        data_criacao
                    FROM usuarios
                    ORDER BY id_usuario DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string dataCriacao =
                            Convert.ToDateTime(
                                reader["data_criacao"]
                            ).ToString("dd/MM/yyyy HH:mm");

                        dgvUsuarios.Rows.Add(
                            reader["id_usuario"].ToString(),
                            reader["nome"].ToString(),
                            reader["email"].ToString(),
                            reader["tipo_usuario"].ToString(),
                            reader["status_cadastro"].ToString(),
                            dataCriacao
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar usuários: "
                    + ex.Message
                );
            }
        }

        private void CarregarCards()
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    // Usuários ativos
                    string queryAtivos = @"
            SELECT COUNT(*)
            FROM usuarios
            WHERE LOWER(status_cadastro) = 'ativo'";

                    SqlCommand cmdAtivos =
                        new SqlCommand(queryAtivos, conn);

                    int ativos =
                        Convert.ToInt32(
                            cmdAtivos.ExecuteScalar()
                        );

                    // Administradores
                    string queryAdmin = @"
            SELECT COUNT(*)
            FROM usuarios
            WHERE LOWER(tipo_usuario) = 'admin'";

                    SqlCommand cmdAdmin =
                        new SqlCommand(queryAdmin, conn);

                    int admins =
                        Convert.ToInt32(
                            cmdAdmin.ExecuteScalar()
                        );

                    // Operadores
                    string queryOperadores = @"
            SELECT COUNT(*)
            FROM usuarios
            WHERE LOWER(tipo_usuario) = 'operador'";

                    SqlCommand cmdOperadores =
                        new SqlCommand(queryOperadores, conn);

                    int operadores =
                        Convert.ToInt32(
                            cmdOperadores.ExecuteScalar()
                        );

                    // Inativos
                    string queryInativos = @"
            SELECT COUNT(*)
            FROM usuarios
            WHERE LOWER(status_cadastro) = 'inativo'";

                    SqlCommand cmdInativos =
                        new SqlCommand(queryInativos, conn);

                    int inativos =
                        Convert.ToInt32(
                            cmdInativos.ExecuteScalar()
                        );

                    lblUsuariosAtivos.Text =
                        ativos.ToString();

                    lblAdministradores.Text =
                        admins.ToString();

                    lblOperadores.Text =
                        operadores.ToString();

                    lblInativos.Text =
                        inativos.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar cards: "
                    + ex.Message
                );
    }
        }

        private void btnSalvar_Click(
            object sender,
            EventArgs e
        )
        {
            try
            {
                if (
                    txtEmail.Text.Trim() == "" ||
                    txtSenha.Text.Trim() == ""
                )
                {
                    MessageBox.Show(
                        "Preencha os campos!"
                    );

                    return;
                }

                Conexao db = new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                    INSERT INTO usuarios
                    (
                        email,
                        senha,
                        tipo_usuario,
                        status_cadastro
                    )
                    VALUES
                    (
                        @email,
                        @senha,
                        @tipo,
                        @status
                    )";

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
                    "Usuário cadastrado!"
                );

                txtEmail.Clear();

                txtSenha.Clear();

                cbNivel.SelectedIndex = 0;

                cbStatus.SelectedIndex = 0;

                CarregarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao salvar usuário: "
                    + ex.Message
                );
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Coloque seu email")
            {
                txtEmail.Text = "";

                txtEmail.ForeColor = Color.White;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                txtEmail.Text = "Coloque seu email";

                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void dgvUsuarios_CellClick(
    object sender,
    DataGridViewCellEventArgs e
)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha =
                    dgvUsuarios.Rows[e.RowIndex];

                idUsuarioSelecionado =
                    Convert.ToInt32(
                        linha.Cells[0].Value
                    );
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.SelectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Selecione um usuário!"
                    );

                    return;
                }

                DataGridViewRow linha =
                    dgvUsuarios.SelectedRows[0];

                FrmEditarUsuario frm =
                    new FrmEditarUsuario();

                frm.CarregarDados(
                    Convert.ToInt32(linha.Cells[0].Value), // ID
                    linha.Cells[1].Value.ToString(),       // Nome
                    linha.Cells[2].Value.ToString(),       // Email
                    linha.Cells[3].Value.ToString(),       // Tipo
                    linha.Cells[4].Value.ToString()        // Status
                );

                frm.ShowDialog();

                CarregarUsuarios();
                CarregarCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao abrir edição: "
                    + ex.Message
                );
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (idUsuarioSelecionado == 0)
                {
                    MessageBox.Show(
                        "Selecione um usuário!"
                    );

                    return;
                }

                DialogResult resultado =
                    MessageBox.Show(
                        "Deseja excluir este usuário?",
                        "Confirmação",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                if (resultado == DialogResult.No)
                {
                    return;
                }

                Conexao db = new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    // Primeiro tenta excluir da tabela motoristas

                    string excluirMotorista = @"
            DELETE FROM motoristas
            WHERE id_motorista = @id";

                    SqlCommand cmdMotorista =
                        new SqlCommand(
                            excluirMotorista,
                            conn
                        );

                    cmdMotorista.Parameters.AddWithValue(
                        "@id",
                        idUsuarioSelecionado
                    );

                    cmdMotorista.ExecuteNonQuery();

                    // Depois exclui o usuário

                    string excluirUsuario = @"
            DELETE FROM usuarios
            WHERE id_usuario = @id";

                    SqlCommand cmdUsuario =
                        new SqlCommand(
                            excluirUsuario,
                            conn
                        );

                    cmdUsuario.Parameters.AddWithValue(
                        "@id",
                        idUsuarioSelecionado
                    );

                    cmdUsuario.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Usuário excluído!"
                );

                idUsuarioSelecionado = 0;

                CarregarUsuarios();
                CarregarCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao excluir: " +
                    ex.Message
                );
            }
        }

        private void btnNovoUsuario_Click(
    object sender,
    EventArgs e
)
        {
            idUsuarioSelecionado = 0;

            txtNome.Clear();
            txtEmail.Clear();
            txtSenha.Clear();

            cbNivel.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;

            txtNome.Focus();
        }

        private void btnAtualizar_Click(
    object sender,
    EventArgs e
)
        {
            CarregarUsuarios();
            CarregarCards();

            MessageBox.Show(
                "Tabela atualizada!"
            );
        }

        private void txtPesquisar_TextChanged(
    object sender,
    EventArgs e
)
        {
            try
            {
                dgvUsuarios.Rows.Clear();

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
                tipo_usuario,
                status_cadastro,
                data_criacao
            FROM usuarios
            WHERE
                nome LIKE @busca
                OR email LIKE @busca
            ORDER BY id_usuario DESC";

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@busca",
                        "%" + txtPesquisar.Text + "%"
                    );

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvUsuarios.Rows.Add(
                            reader["id_usuario"].ToString(),
                            reader["nome"].ToString(),
                            reader["email"].ToString(),
                            reader["tipo_usuario"].ToString(),
                            reader["status_cadastro"].ToString(),
                            Convert.ToDateTime(
                                reader["data_criacao"]
                            ).ToString("dd/MM/yyyy")
                        );
                    }
                }
            }
            catch
            {

            }
        }

        private void cbFiltroStatus_SelectedIndexChanged(
    object sender,
    EventArgs e
)
        {
            try
            {
                dgvUsuarios.Rows.Clear();

                Conexao db = new Conexao();

                using (SqlConnection conn =
                    db.ObterConexao())
                {
                    conn.Open();

                    string query;

                    if (cbFiltroStatus.Text == "Todos")
                    {
                        query = @"
                SELECT *
                FROM usuarios
                ORDER BY id_usuario DESC";
                    }
                    else
                    {
                        query = @"
                SELECT *
                FROM usuarios
                WHERE status_cadastro = @status
                ORDER BY id_usuario DESC";
                    }

                    SqlCommand cmd =
                        new SqlCommand(query, conn);

                    if (cbFiltroStatus.Text != "Todos")
                    {
                        cmd.Parameters.AddWithValue(
                            "@status",
                            cbFiltroStatus.Text
                        );
                    }

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvUsuarios.Rows.Add(
                            reader["id_usuario"],
                            reader["nome"],
                            reader["email"],
                            reader["tipo_usuario"],
                            reader["status_cadastro"],
                            Convert.ToDateTime(
                                reader["data_criacao"]
                            ).ToString("dd/MM/yyyy")
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );
            }
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }

        private void lblReceita_Click(object sender, EventArgs e)
        {

        }

        private void lblR_Click(object sender, EventArgs e)
        {

        }
    }
}