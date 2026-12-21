using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MercadoDeepzDesktop.Repository; 
using System.Data;
using System.Data.SqlClient;


namespace MercadoDeepzDesktop
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // --- TESTE DE CONEXÃO AO INICIAR ---
            try
            {
                Conexao db = new Conexao();
                using (var sql = db.ObterConexao())
                {
                    sql.Open();
                    // Se quiser confirmar que deu certo, descomente a linha abaixo:
                    MessageBox.Show("Conexão com o banco deepz realizada!", "Sucesso");
                }
            }
            catch (Exception ex)
            {
                // Se der erro no banco, ele avisa e nem abre o FrmPedidos
                MessageBox.Show("Não foi possível conectar ao banco de dados:\n\n" + ex.Message,
                                "Erro de Inicialização",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return; // Encerra a aplicação
            }
            // --- FIM DO TESTE ---

            Application.Run(new FrmLogin());
        }
    }
}