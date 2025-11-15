using System;
using System.Windows.Forms;
using CreatorHub.Launcher.Forms;
using CreatorHub.Launcher.Security;

namespace CreatorHub.Launcher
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

            // Inicializar sistema anti-cheat
            AntiCheatSystem.Initialize();

            // Verificar integridade do launcher
            if (!AntiCheatSystem.VerifyLauncherIntegrity())
            {
                MessageBox.Show(
                    "Erro: Integridade do launcher comprometida!\n\n" +
                    "O arquivo foi modificado ou corrompido.\n" +
                    "Por favor, baixe novamente o launcher oficial.",
                    "Erro de Segurança",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Verificar processos suspeitos
            if (AntiCheatSystem.DetectSuspiciousProcesses())
            {
                MessageBox.Show(
                    "Aviso: Processos suspeitos detectados!\n\n" +
                    "Ferramentas de modificação de memória ou trapaça foram detectadas.\n" +
                    "Por favor, feche esses programas antes de continuar.",
                    "Anti-Cheat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                // Continuar mesmo assim, mas registrar o evento
                AntiCheatSystem.LogSecurityEvent("Suspicious processes detected but user continued");
            }

            // Iniciar monitoramento contínuo
            AntiCheatSystem.StartMonitoring();

            // Abrir formulário principal
            Application.Run(new MainForm());
        }
    }
}



