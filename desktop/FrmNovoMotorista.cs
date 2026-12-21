using MercadoDeepzDesktop.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MercadoDeepzDesktop
{
    public partial class FrmNovoMotorista : Form
    {
        public int IdMotorista = 0;

        public FrmNovoMotorista(int id = 0)
        {
            InitializeComponent();
            this.Shown += (s, e) =>
            {
                this.AutoScrollPosition = new Point(0, 0);
            };
            this.MaximumSize = Screen.FromControl(this).WorkingArea.Size;
            IdMotorista = id;
            CarregarDados();

            this.AcceptButton = btnSalvar;
        }

        private void CarregarDados()
        {

            if (IdMotorista == 0) return;

            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    conn.Open();

                    string query = @"
                                    SELECT
                                        u.nome,
                                        u.email,
                                        u.senha,
                                        u.status_cadastro,

                                        m.nome_completo,
                                        m.cpf,
                                        m.data_nascimento,
                                        m.telefone,
                                        m.cnh_numero,
                                        m.cnh_categoria,
                                        m.cnh_validade,
                                        m.exame_toxico_validade

                                    FROM usuarios u

                                    INNER JOIN motoristas m
                                    ON u.id_usuario = m.id_motorista

                                    WHERE u.id_usuario = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", IdMotorista);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtNome.Text =
                            reader["nome_completo"].ToString();

                        txtCpf.Text =
                            reader["cpf"].ToString();

                        txtTelefone.Text =
                            reader["telefone"].ToString();

                        txtCnhNumero.Text =
                            reader["cnh_numero"].ToString();

                        txtEmail.Text =
                            reader["email"].ToString();

                        txtSenha.Text =
                            reader["senha"].ToString();

                        cmbCategoria.Text =
                            reader["cnh_categoria"].ToString();

                        cmbStatus.Text =
                            reader["status_cadastro"].ToString();

                        if (reader["data_nascimento"] != DBNull.Value)
                            dtpNascimento.Value =
                                Convert.ToDateTime(
                                    reader["data_nascimento"]);

                        if (reader["cnh_validade"] != DBNull.Value)
                            dtpValidadeCnh.Value =
                                Convert.ToDateTime(
                                    reader["cnh_validade"]);

                        if (reader["exame_toxico_validade"] != DBNull.Value)
                            dtpExameToxico.Value =
                                Convert.ToDateTime(
                                    reader["exame_toxico_validade"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            try
            {
                Conexao db = new Conexao();

                using (SqlConnection conn = db.ObterConexao())
                {
                    string senha = txtSenha.Text.Trim();
                    string email = txtEmail.Text.Trim().ToLower();
                    string nome = txtNome.Text.Trim();
                    string status = cmbStatus.Text;

                    // 🔒 VALIDAÇÃO EMAIL
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        MessageBox.Show("Digite um email!");
                        return;
                    }

                    string padraoEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                    if (!Regex.IsMatch(email, padraoEmail))
                    {
                        MessageBox.Show("Digite um email válido!");
                        return;
                    }
                    if (txtNome.Text.Trim() == "")
                    {
                        MessageBox.Show("Informe o nome.");
                        txtNome.Focus();
                        return;
                    }

                    if (txtCpf.Text.Trim() == "")
                    {
                        MessageBox.Show("Informe o CPF.");
                        txtCpf.Focus();
                        return;
                    }

                    if (txtTelefone.Text.Trim() == "")
                    {
                        MessageBox.Show("Informe o telefone.");
                        txtTelefone.Focus();
                        return;
                    }

                    conn.Open();

                    // 🔥 VERIFICAR EMAIL DUPLICADO
                    string queryVerifica = @"SELECT COUNT(*) FROM usuarios 
                    WHERE email = @email AND id_usuario <> @id";

                    SqlCommand cmdVerifica = new SqlCommand(queryVerifica, conn);

                    cmdVerifica.Parameters.AddWithValue("@email", email);
                    cmdVerifica.Parameters.AddWithValue("@id", IdMotorista);

                    int existe = (int)cmdVerifica.ExecuteScalar();

                    if (existe > 0)
                    {
                        MessageBox.Show("Este email já está cadastrado!");
                        return;
                    }

                    string cpfLimpo = Regex.Replace(txtCpf.Text, @"\D", "");

                    if (cpfLimpo.Length != 11)
                    {
                        MessageBox.Show("CPF deve conter 11 dígitos.");
                        txtCpf.Focus();
                        return;
                    }

                    string telefoneLimpo =
    Regex.Replace(txtTelefone.Text, @"\D", "");

                    if (telefoneLimpo.Length != 11)
                    {
                        MessageBox.Show("Telefone inválido.");
                        txtTelefone.Focus();
                        return;
                    }

                    string cnhLimpa =
    Regex.Replace(txtCnhNumero.Text, @"\D", "");

                    if (cnhLimpa.Length != 11)
                    {
                        MessageBox.Show("CNH deve conter 11 dígitos.");
                        txtCnhNumero.Focus();
                        return;
                    }

                    SqlCommand cmd;

                    if (IdMotorista == 0)
                    {
                        // INSERT
                        cmd = new SqlCommand(@"
                        INSERT INTO usuarios
                        (
                            nome,
                            email,
                            senha,
                            tipo_usuario,
                            status_cadastro
                        )
                        VALUES
                        (
                            @nome,
                            @email,
                            @senha,
                            'motorista',
                            @status
                        );

                        SELECT SCOPE_IDENTITY();", conn);
                    }
                    else
                    {
                        // UPDATE
                        cmd = new SqlCommand(@"UPDATE usuarios SET
                                nome = @nome,
                                email = @email,
                                senha = @senha,
                                status_cadastro = @status
                            WHERE id_usuario = @id", conn);

                        cmd.Parameters.AddWithValue("@id", IdMotorista);
                    }
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@senha", senha);
                    cmd.Parameters.AddWithValue("@status", status);

                    if (IdMotorista == 0)
                    {
                        int novoId =
                            Convert.ToInt32(cmd.ExecuteScalar());

                        SqlCommand cmdMotorista =
                            new SqlCommand(@"
        INSERT INTO motoristas
        (
            id_motorista,
            nome_completo,
            cpf,
            data_nascimento,
            telefone,
            cnh_numero,
            cnh_categoria,
            cnh_validade,
            exame_toxico_validade
        )
        VALUES
        (
            @id,
            @nome,
            @cpf,
            @nascimento,
            @telefone,
            @cnh,
            @categoria,
            @validade,
            @toxico
        )", conn);

                        cmdMotorista.Parameters.AddWithValue("@id", novoId);
                        cmdMotorista.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@cpf", txtCpf.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@nascimento", dtpNascimento.Value);
                        cmdMotorista.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@cnh", txtCnhNumero.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@categoria", cmbCategoria.Text);
                        cmdMotorista.Parameters.AddWithValue("@validade", dtpValidadeCnh.Value);
                        cmdMotorista.Parameters.AddWithValue("@toxico", dtpExameToxico.Value);

                        cmdMotorista.ExecuteNonQuery();
                    }
                    else
                    {
                        cmd.ExecuteNonQuery();

                        SqlCommand cmdMotorista =
                            new SqlCommand(@"
        UPDATE motoristas
        SET
            nome_completo = @nome,
            cpf = @cpf,
            data_nascimento = @nascimento,
            telefone = @telefone,
            cnh_numero = @cnh,
            cnh_categoria = @categoria,
            cnh_validade = @validade,
            exame_toxico_validade = @toxico
        WHERE id_motorista = @id", conn);

                        cmdMotorista.Parameters.AddWithValue("@id", IdMotorista);
                        cmdMotorista.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@cpf", txtCpf.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@nascimento", dtpNascimento.Value);
                        cmdMotorista.Parameters.AddWithValue("@telefone", txtTelefone.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@cnh", txtCnhNumero.Text.Trim());
                        cmdMotorista.Parameters.AddWithValue("@categoria", cmbCategoria.Text);
                        cmdMotorista.Parameters.AddWithValue("@validade", dtpValidadeCnh.Value);
                        cmdMotorista.Parameters.AddWithValue("@toxico", dtpExameToxico.Value);

                        cmdMotorista.ExecuteNonQuery();
                    }

                    MessageBox.Show(IdMotorista == 0
                        ? "Motorista cadastrado com sucesso!"
                        : "Motorista atualizado com sucesso!");

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}
