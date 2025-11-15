using System;
using System.Drawing;
using System.Windows.Forms;
using CreatorHub.Launcher.Security;

namespace CreatorHub.Launcher.Forms
{
    public class MainForm : Form
    {
        private Button? btnLaunch;
        private Button? btnSettings;
        private Label? lblTitle;
        private Label? lblVersion;
        private Label? lblStatus;
        private Panel? panelMain;

        public MainForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "Creator Hub - Launcher";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(26, 26, 26);
            this.ForeColor = Color.White;

            // Main Panel
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(26, 26, 26),
                Padding = new Padding(20)
            };

            // Title Label
            lblTitle = new Label
            {
                Text = "CREATOR HUB",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = Color.FromArgb(183, 28, 124),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Version Label
            lblVersion = new Label
            {
                Text = "Versão 1.0.0",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 80)
            };

            // Status Label
            lblStatus = new Label
            {
                Text = "Sistema Anti-Cheat: Ativo ✓",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(76, 175, 80),
                AutoSize = true,
                Location = new Point(20, 120)
            };

            // Launch Button
            btnLaunch = new Button
            {
                Text = "INICIAR JOGO",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Size = new Size(300, 60),
                Location = new Point(250, 300),
                BackColor = Color.FromArgb(183, 28, 124),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLaunch.FlatAppearance.BorderSize = 0;
            btnLaunch.Click += BtnLaunch_Click;

            // Settings Button
            btnSettings = new Button
            {
                Text = "Configurações",
                Font = new Font("Segoe UI", 10),
                Size = new Size(150, 40),
                Location = new Point(325, 380),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.Click += BtnSettings_Click;

            // Add controls to panel
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblVersion);
            panelMain.Controls.Add(lblStatus);
            panelMain.Controls.Add(btnLaunch);
            panelMain.Controls.Add(btnSettings);

            // Add panel to form
            this.Controls.Add(panelMain);

            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // Atualizar status do anti-cheat
            UpdateAntiCheatStatus();
        }

        private void UpdateAntiCheatStatus()
        {
            bool hasSuspicious = AntiCheatSystem.DetectSuspiciousProcesses();
            
            if (lblStatus == null) return;
            
            if (hasSuspicious)
            {
                lblStatus.Text = "Sistema Anti-Cheat: Aviso ⚠";
                lblStatus.ForeColor = Color.Orange;
            }
            else
            {
                lblStatus.Text = "Sistema Anti-Cheat: Ativo ✓";
                lblStatus.ForeColor = Color.FromArgb(76, 175, 80);
            }
        }

        private void BtnLaunch_Click(object? sender, EventArgs e)
        {
            // Verificar integridade antes de iniciar
            if (!AntiCheatSystem.VerifyLauncherIntegrity())
            {
                MessageBox.Show(
                    "Erro: O launcher foi modificado!\n\n" +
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
                DialogResult result = MessageBox.Show(
                    "Aviso: Ferramentas de trapaça detectadas!\n\n" +
                    "Por favor, feche esses programas antes de iniciar o jogo.\n\n" +
                    "Deseja continuar mesmo assim?",
                    "Anti-Cheat",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    return;
                }

                AntiCheatSystem.LogSecurityEvent("User launched game with suspicious processes running");
            }

            // Aqui você iniciaria o jogo
            MessageBox.Show(
                "Jogo iniciado!\n\n" +
                "O sistema anti-cheat continuará monitorando durante a execução.",
                "Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            AntiCheatSystem.LogSecurityEvent("Game launched successfully");
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            string systemInfo = $"Sistema Anti-Cheat\n\n" +
                              $"Fingerprint: {AntiCheatSystem.GetSystemFingerprint()}\n" +
                              $"Status: Ativo\n" +
                              $"Monitoramento: Em execução";

            MessageBox.Show(
                systemInfo,
                "Configurações",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            AntiCheatSystem.StopMonitoring();
            AntiCheatSystem.LogSecurityEvent("Launcher closed");
            base.OnFormClosing(e);
        }
    }
}

