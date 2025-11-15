using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CreatorHub.Launcher.Security
{
    /// <summary>
    /// Sistema de Anti-Cheat para o Launcher
    /// Detecta e previne trapaças, modificações de memória e ferramentas de hack
    /// </summary>
    public static class AntiCheatSystem
    {
        private static bool _isMonitoring = false;
        private static CancellationTokenSource? _monitoringCancellation;
        private static readonly List<string> SuspiciousProcessNames = new List<string>
        {
            // Ferramentas de modificação de memória
            "cheatengine",
            "cheat engine",
            "artmoney",
            "art money",
            "gameguardian",
            "game guardian",
            "gamecih",
            "game killer",
            "gamehacker",
            "game hacker",
            "speedhack",
            "speed hack",
            "wemod",
            "trainer",
            "fling",
            "x64dbg",
            "x32dbg",
            "ollydbg",
            "ida",
            "ida pro",
            "ghidra",
            "immunity",
            "windbg",
            "processhacker",
            "process hacker",
            "processexplorer",
            "process explorer",
            "hxd",
            "hex editor",
            "memory",
            "scan",
            "hack",
            "cheat",
            "inject",
            "dll inject",
            "dllinject",
            "injector",
            "hook",
            "bypass",
            "unlocker",
            "unlock",
            "mod",
            "modifier"
        };

        private static string _launcherHash = string.Empty;

        /// <summary>
        /// Inicializa o sistema anti-cheat
        /// </summary>
        public static void Initialize()
        {
            try
            {
                // Calcular hash do executável atual
                _launcherHash = CalculateFileHash(Application.ExecutablePath);
                
                // Criar arquivo de log de segurança
                EnsureSecurityLogExists();
                
                LogSecurityEvent("Anti-Cheat System initialized");
            }
            catch (Exception ex)
            {
                LogSecurityEvent($"Error initializing Anti-Cheat: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifica a integridade do launcher
        /// </summary>
        public static bool VerifyLauncherIntegrity()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                string currentHash = CalculateFileHash(exePath);
                
                // Na primeira execução, salvar o hash
                string hashFile = Path.Combine(
                    Path.GetDirectoryName(exePath) ?? "",
                    "launcher.hash"
                );

                if (!File.Exists(hashFile))
                {
                    File.WriteAllText(hashFile, currentHash);
                    return true;
                }

                // Verificar se o hash mudou
                string savedHash = File.ReadAllText(hashFile).Trim();
                bool isValid = currentHash == savedHash;

                if (!isValid)
                {
                    // Se o executável foi modificado recentemente (últimos 5 minutos),
                    // provavelmente foi recompilado - atualizar o hash automaticamente
                    FileInfo exeInfo = new FileInfo(exePath);
                    FileInfo hashInfo = new FileInfo(hashFile);
                    
                    TimeSpan timeDifference = exeInfo.LastWriteTime - hashInfo.LastWriteTime;
                    
                    // Se o executável foi modificado recentemente (últimas 2 horas),
                    // provavelmente foi recompilado ou reinstalado - atualizar o hash automaticamente
                    if (timeDifference.TotalMinutes > 0 && timeDifference.TotalMinutes < 120)
                    {
                        // Executável foi modificado recentemente - atualizar hash
                        File.WriteAllText(hashFile, currentHash);
                        LogSecurityEvent($"Launcher recompiled/reinstalled - hash updated automatically");
                        return true;
                    }
                    
                    // Se o arquivo de hash é muito antigo (mais de 1 dia), também atualizar
                    if (hashInfo.LastWriteTime < DateTime.Now.AddDays(-1))
                    {
                        File.WriteAllText(hashFile, currentHash);
                        LogSecurityEvent($"Hash file outdated - updated automatically");
                        return true;
                    }
                    
                    LogSecurityEvent($"Launcher integrity check failed! Expected: {savedHash}, Got: {currentHash}");
                }

                return isValid;
            }
            catch (Exception ex)
            {
                LogSecurityEvent($"Error verifying integrity: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Detecta processos suspeitos em execução
        /// </summary>
        public static bool DetectSuspiciousProcesses()
        {
            try
            {
                List<string> detectedProcesses = new List<string>();
                
                Process[] processes = Process.GetProcesses();
                
                foreach (Process process in processes)
                {
                    try
                    {
                        string processName = process.ProcessName.ToLower();
                        string processPath = process.MainModule?.FileName?.ToLower() ?? "";

                        // Verificar se o nome do processo contém palavras suspeitas
                        foreach (string suspiciousName in SuspiciousProcessNames)
                        {
                            if (processName.Contains(suspiciousName) || processPath.Contains(suspiciousName))
                            {
                                detectedProcesses.Add($"{process.ProcessName} ({processPath})");
                                break;
                            }
                        }
                    }
                    catch
                    {
                        // Ignorar processos que não podem ser acessados
                        continue;
                    }
                }

                if (detectedProcesses.Count > 0)
                {
                    LogSecurityEvent($"Suspicious processes detected: {string.Join(", ", detectedProcesses)}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                LogSecurityEvent($"Error detecting suspicious processes: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Inicia o monitoramento contínuo
        /// </summary>
        public static void StartMonitoring()
        {
            if (_isMonitoring) return;

            _isMonitoring = true;
            _monitoringCancellation = new CancellationTokenSource();
            var cancellationToken = _monitoringCancellation.Token;

            Task.Run(() => MonitoringLoop(cancellationToken));
            LogSecurityEvent("Continuous monitoring started");
        }

        /// <summary>
        /// Para o monitoramento
        /// </summary>
        public static void StopMonitoring()
        {
            if (!_isMonitoring) return;

            _monitoringCancellation?.Cancel();
            _isMonitoring = false;
            LogSecurityEvent("Continuous monitoring stopped");
        }

        /// <summary>
        /// Loop de monitoramento contínuo
        /// </summary>
        private static void MonitoringLoop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    // Verificar processos suspeitos a cada 5 segundos
                    if (DetectSuspiciousProcesses())
                    {
                        // Opcional: Fechar o launcher se detectar trapaças
                        // Application.Exit();
                    }

                    // Verificar integridade a cada 30 segundos
                    if (DateTime.Now.Second % 30 == 0)
                    {
                        if (!VerifyLauncherIntegrity())
                        {
                            LogSecurityEvent("Launcher integrity compromised during runtime!");
                            // Application.Exit();
                        }
                    }

                    Thread.Sleep(5000); // Verificar a cada 5 segundos
                }
                catch (Exception ex)
                {
                    LogSecurityEvent($"Monitoring error: {ex.Message}");
                    Thread.Sleep(5000);
                }
            }
        }

        /// <summary>
        /// Calcula o hash SHA256 de um arquivo
        /// </summary>
        private static string CalculateFileHash(string filePath)
        {
            try
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    using (FileStream stream = File.OpenRead(filePath))
                    {
                        byte[] hashBytes = sha256.ComputeHash(stream);
                        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Registra eventos de segurança
        /// </summary>
        public static void LogSecurityEvent(string message)
        {
            try
            {
                string logPath = GetSecurityLogPath();
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n";
                File.AppendAllText(logPath, logEntry);
            }
            catch
            {
                // Ignorar erros de log
            }
        }

        /// <summary>
        /// Obtém o caminho do arquivo de log de segurança
        /// </summary>
        private static string GetSecurityLogPath()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CreatorHub",
                "Launcher"
            );

            Directory.CreateDirectory(appDataPath);
            return Path.Combine(appDataPath, "security.log");
        }

        /// <summary>
        /// Garante que o arquivo de log existe
        /// </summary>
        private static void EnsureSecurityLogExists()
        {
            string logPath = GetSecurityLogPath();
            if (!File.Exists(logPath))
            {
                File.Create(logPath).Close();
            }
        }

        /// <summary>
        /// Obtém informações do sistema para validação
        /// </summary>
        public static string GetSystemFingerprint()
        {
            try
            {
                StringBuilder fingerprint = new StringBuilder();

                // CPU ID
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        fingerprint.Append(obj["ProcessorId"]?.ToString() ?? "");
                        break;
                    }
                }

                // Motherboard Serial
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        fingerprint.Append(obj["SerialNumber"]?.ToString() ?? "");
                        break;
                    }
                }

                // MAC Address
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT MACAddress FROM Win32_NetworkAdapter WHERE MACAddress IS NOT NULL"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        fingerprint.Append(obj["MACAddress"]?.ToString() ?? "");
                        break;
                    }
                }

                // Calcular hash do fingerprint
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(fingerprint.ToString()));
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                }
            }
            catch
            {
                return "unknown";
            }
        }
    }
}


