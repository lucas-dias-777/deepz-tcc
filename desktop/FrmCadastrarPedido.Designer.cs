using System;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace MercadoDeepzDesktop
{
    partial class FrmCadastrarPedido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastrarPedido));
            this.SideMenuPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.BtnSair = new Guna.UI2.WinForms.Guna2Button();
            this.BtnHome = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.BtnUsuarios = new Guna.UI2.WinForms.Guna2Button();
            this.BtnFinancas = new Guna.UI2.WinForms.Guna2Button();
            this.BtnEntregas = new Guna.UI2.WinForms.Guna2Button();
            this.BtnMotoristas = new Guna.UI2.WinForms.Guna2Button();
            this.guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2TextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelConteudo = new Guna.UI2.WinForms.Guna2Panel();
            this.SideMenuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // SideMenuPanel
            // 
            this.SideMenuPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SideMenuPanel.BackColor = System.Drawing.Color.Transparent;
            this.SideMenuPanel.BorderColor = System.Drawing.Color.Transparent;
            this.SideMenuPanel.Controls.Add(this.BtnSair);
            this.SideMenuPanel.Controls.Add(this.BtnHome);
            this.SideMenuPanel.Controls.Add(this.guna2Button1);
            this.SideMenuPanel.Controls.Add(this.BtnUsuarios);
            this.SideMenuPanel.Controls.Add(this.BtnFinancas);
            this.SideMenuPanel.Controls.Add(this.BtnEntregas);
            this.SideMenuPanel.Controls.Add(this.BtnMotoristas);
            this.SideMenuPanel.Controls.Add(this.guna2TextBox1);
            this.SideMenuPanel.Controls.Add(this.guna2TextBox2);
            this.SideMenuPanel.CustomBorderColor = System.Drawing.Color.Transparent;
            this.SideMenuPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.SideMenuPanel.ForeColor = System.Drawing.Color.Transparent;
            this.SideMenuPanel.Location = new System.Drawing.Point(12, 12);
            this.SideMenuPanel.Name = "SideMenuPanel";
            this.SideMenuPanel.Size = new System.Drawing.Size(155, 637);
            this.SideMenuPanel.TabIndex = 0;
            // 
            // BtnSair
            // 
            this.BtnSair.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnSair.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnSair.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnSair.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnSair.FillColor = System.Drawing.Color.Transparent;
            this.BtnSair.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSair.ForeColor = System.Drawing.Color.White;
            this.BtnSair.Image = global::MercadoDeepzDesktop.Properties.Resources.leave;
            this.BtnSair.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnSair.Location = new System.Drawing.Point(3, 586);
            this.BtnSair.Name = "BtnSair";
            this.BtnSair.PressedColor = System.Drawing.Color.White;
            this.BtnSair.Size = new System.Drawing.Size(149, 37);
            this.BtnSair.TabIndex = 7;
            this.BtnSair.Text = "Sair";
            this.BtnSair.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnSair.Click += new System.EventHandler(this.BtnSair_Click);
            // 
            // BtnHome
            // 
            this.BtnHome.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnHome.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnHome.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnHome.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnHome.FillColor = System.Drawing.Color.Transparent;
            this.BtnHome.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnHome.ForeColor = System.Drawing.Color.White;
            this.BtnHome.Image = global::MercadoDeepzDesktop.Properties.Resources.homr;
            this.BtnHome.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnHome.Location = new System.Drawing.Point(3, 110);
            this.BtnHome.Name = "BtnHome";
            this.BtnHome.PressedColor = System.Drawing.Color.White;
            this.BtnHome.Size = new System.Drawing.Size(149, 37);
            this.BtnHome.TabIndex = 6;
            this.BtnHome.Text = "Home";
            this.BtnHome.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnHome.Click += new System.EventHandler(this.BtnHome_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Image = global::MercadoDeepzDesktop.Properties.Resources.loc1;
            this.guna2Button1.ImageSize = new System.Drawing.Size(70, 70);
            this.guna2Button1.Location = new System.Drawing.Point(14, 27);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.PressedColor = System.Drawing.Color.White;
            this.guna2Button1.Size = new System.Drawing.Size(62, 54);
            this.guna2Button1.TabIndex = 4;
            this.guna2Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // BtnUsuarios
            // 
            this.BtnUsuarios.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnUsuarios.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnUsuarios.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnUsuarios.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnUsuarios.FillColor = System.Drawing.Color.Transparent;
            this.BtnUsuarios.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUsuarios.ForeColor = System.Drawing.Color.White;
            this.BtnUsuarios.Image = global::MercadoDeepzDesktop.Properties.Resources.reduce_capacity_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.BtnUsuarios.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnUsuarios.Location = new System.Drawing.Point(3, 282);
            this.BtnUsuarios.Name = "BtnUsuarios";
            this.BtnUsuarios.PressedColor = System.Drawing.Color.White;
            this.BtnUsuarios.Size = new System.Drawing.Size(149, 37);
            this.BtnUsuarios.TabIndex = 3;
            this.BtnUsuarios.Text = "Usuarios";
            this.BtnUsuarios.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnUsuarios.Click += new System.EventHandler(this.BtnUsuarios_Click);
            // 
            // BtnFinancas
            // 
            this.BtnFinancas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnFinancas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnFinancas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnFinancas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnFinancas.FillColor = System.Drawing.Color.Transparent;
            this.BtnFinancas.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnFinancas.ForeColor = System.Drawing.Color.White;
            this.BtnFinancas.Image = global::MercadoDeepzDesktop.Properties.Resources.finance_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24__1_;
            this.BtnFinancas.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnFinancas.Location = new System.Drawing.Point(3, 239);
            this.BtnFinancas.Name = "BtnFinancas";
            this.BtnFinancas.PressedColor = System.Drawing.Color.White;
            this.BtnFinancas.Size = new System.Drawing.Size(149, 37);
            this.BtnFinancas.TabIndex = 2;
            this.BtnFinancas.Text = "Finanças";
            this.BtnFinancas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnFinancas.Click += new System.EventHandler(this.BtnFinancas_Click);
            // 
            // BtnEntregas
            // 
            this.BtnEntregas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnEntregas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnEntregas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnEntregas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnEntregas.FillColor = System.Drawing.Color.Transparent;
            this.BtnEntregas.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEntregas.ForeColor = System.Drawing.Color.White;
            this.BtnEntregas.Image = global::MercadoDeepzDesktop.Properties.Resources.package_2_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.BtnEntregas.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnEntregas.Location = new System.Drawing.Point(3, 196);
            this.BtnEntregas.Name = "BtnEntregas";
            this.BtnEntregas.PressedColor = System.Drawing.Color.White;
            this.BtnEntregas.Size = new System.Drawing.Size(149, 37);
            this.BtnEntregas.TabIndex = 1;
            this.BtnEntregas.Text = "Entregas";
            this.BtnEntregas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnEntregas.Click += new System.EventHandler(this.BtnEntregas_Click);
            // 
            // BtnMotoristas
            // 
            this.BtnMotoristas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnMotoristas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnMotoristas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnMotoristas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnMotoristas.FillColor = System.Drawing.Color.Transparent;
            this.BtnMotoristas.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnMotoristas.ForeColor = System.Drawing.Color.White;
            this.BtnMotoristas.Image = global::MercadoDeepzDesktop.Properties.Resources.person_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.BtnMotoristas.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnMotoristas.Location = new System.Drawing.Point(3, 153);
            this.BtnMotoristas.Name = "BtnMotoristas";
            this.BtnMotoristas.PressedColor = System.Drawing.Color.White;
            this.BtnMotoristas.Size = new System.Drawing.Size(149, 37);
            this.BtnMotoristas.TabIndex = 0;
            this.BtnMotoristas.Text = "Motoristas";
            this.BtnMotoristas.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.BtnMotoristas.Click += new System.EventHandler(this.BtnMotoristas_Click);
            // 
            // guna2TextBox1
            // 
            this.guna2TextBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1.BorderColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1.BorderThickness = 0;
            this.guna2TextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.guna2TextBox1.DefaultText = "Deepz";
            this.guna2TextBox1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.guna2TextBox1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2TextBox1.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox1.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1.Location = new System.Drawing.Point(64, 27);
            this.guna2TextBox1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.guna2TextBox1.Name = "guna2TextBox1";
            this.guna2TextBox1.PlaceholderText = "";
            this.guna2TextBox1.SelectedText = "";
            this.guna2TextBox1.Size = new System.Drawing.Size(81, 36);
            this.guna2TextBox1.TabIndex = 1;
            this.guna2TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // guna2TextBox2
            // 
            this.guna2TextBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox2.BorderColor = System.Drawing.Color.Transparent;
            this.guna2TextBox2.BorderThickness = 0;
            this.guna2TextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.guna2TextBox2.DefaultText = "Transportes";
            this.guna2TextBox2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.guna2TextBox2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2TextBox2.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox2.Location = new System.Drawing.Point(64, 60);
            this.guna2TextBox2.Name = "guna2TextBox2";
            this.guna2TextBox2.PlaceholderText = "";
            this.guna2TextBox2.SelectedText = "";
            this.guna2TextBox2.Size = new System.Drawing.Size(97, 21);
            this.guna2TextBox2.TabIndex = 5;
            this.guna2TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panelConteudo
            // 
            this.panelConteudo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelConteudo.BorderRadius = 15;
            this.panelConteudo.Location = new System.Drawing.Point(205, 12);
            this.panelConteudo.Name = "panelConteudo";
            this.panelConteudo.Size = new System.Drawing.Size(940, 637);
            this.panelConteudo.TabIndex = 1;
            // 
            // FrmCadastrarPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.SideMenuPanel);
            this.Controls.Add(this.panelConteudo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmCadastrarPedido";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Deepz";
            this.Load += new System.EventHandler(this.FrmCadastrarPedido_Load);
            this.SideMenuPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel SideMenuPanel;
        private Guna.UI2.WinForms.Guna2Button BtnMotoristas;
        private Guna.UI2.WinForms.Guna2Button BtnEntregas;
        private Guna.UI2.WinForms.Guna2Button BtnFinancas;
        private Guna.UI2.WinForms.Guna2Button BtnUsuarios;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox2;
        private Guna.UI2.WinForms.Guna2Panel panelConteudo;
        private Guna.UI2.WinForms.Guna2Button BtnHome;
        private Guna.UI2.WinForms.Guna2Button BtnSair;
    }
}