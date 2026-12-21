using System;
using System.Drawing;
using System.Windows.Forms;

namespace MercadoDeepzDesktop
{
    public partial class FrmCadastrarPedido : Form
    {
        public FrmCadastrarPedido()
        {
            InitializeComponent();
        }

        // =========================
        // ABRIR FORM NO PANEL
        // =========================

        public void AbrirFormNoPanel(Form form)
        {
            panelConteudo.Controls.Clear();

            form.TopLevel = false;

            form.FormBorderStyle =
                FormBorderStyle.None;

            form.Dock = DockStyle.Fill;

            panelConteudo.Controls.Add(form);

            form.BringToFront();

            form.Show();
        }

        public void AbrirTelaEntregas()
        {
            ResetarBotoes();

            BtnEntregas.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmEntregas()
            );
        }

        public void AbrirTelaFinancas()
        {
            ResetarBotoes();

            BtnFinancas.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmFinancas()
            );
        }

        public void AbrirTelaUsuarios()
        {
            ResetarBotoes();

            BtnUsuarios.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmUsuarios()
            );
        }

        // =========================
        // RESETAR BOTÕES
        // =========================

        private void ResetarBotoes()
        {
            foreach (Control ctrl in SideMenuPanel.Controls)
            {
                if (
                    ctrl is
                    Guna.UI2.WinForms.Guna2Button btn
                )
                {
                    btn.FillColor =
                        Color.Transparent;
                }
            }
        }

        // =========================
        // HOME
        // =========================

        private void BtnHome_Click(
            object sender,
            EventArgs e
        )
        {
            ResetarBotoes();

            BtnHome.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmDashboardHome()
            );
        }

        // =========================
        // MOTORISTAS
        // =========================

        private void BtnMotoristas_Click(
            object sender,
            EventArgs e
        )
        {
            ResetarBotoes();

            BtnMotoristas.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmMotoristas()
            );
        }

        // =========================
        // ENTREGAS
        // =========================

        private void BtnEntregas_Click(
            object sender,
            EventArgs e
        )
        {
            ResetarBotoes();

            BtnEntregas.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmEntregas()
            );
        }

        // =========================
        // FINANÇAS
        // =========================

        private void BtnFinancas_Click(
            object sender,
            EventArgs e
        )
        {
            ResetarBotoes();

            BtnFinancas.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmFinancas()
            );
        }

        // =========================
        // USUÁRIOS
        // =========================

        private void BtnUsuarios_Click(
            object sender,
            EventArgs e
        )
        {
            ResetarBotoes();

            BtnUsuarios.FillColor =
                Color.FromArgb(30, 41, 59);

            AbrirFormNoPanel(
                new FrmUsuarios()
            );
        }

        // =========================
        // LOAD
        // =========================

        private void FrmCadastrarPedido_Load(
    object sender,
    EventArgs e
)
        {
            // =========================
            // CONTROLE DE ACESSO
            // =========================

            if (
                SessaoUsuario.TipoUsuario
                .ToLower()
                .Trim()
                == "operador"
            )
            {
                BtnUsuarios.Visible = false;

                BtnFinancas.Visible = false;
            }

            // =========================
            // ABRIR HOME
            // =========================

            BtnHome.PerformClick();
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado =
                MessageBox.Show(
                    "Deseja realmente sair do sistema?",
                    "Confirmar saída",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}