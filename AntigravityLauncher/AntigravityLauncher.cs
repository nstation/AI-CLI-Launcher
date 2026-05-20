using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AntigravityLauncher
{
    public class AntigravityLauncherForm : Form
    {
        private TextBox _workDirTextBox = null!;
        private Button _browseButton = null!;
        private CheckBox _skipPermissionsCheckBox = null!;
        private CheckBox _sandboxCheckBox = null!;
        private CheckBox _continueCheckBox = null!;
        private Button _startButton = null!;
        private TextBox _logTextBox = null!;

        // Constants
        private const int RESTART_DELAY_MS = 3000;
        private const int UI_DELAY_MS = 1000;
        private const int PATH_DISPLAY_LENGTH = 200;

        // Language detection
        private static readonly bool IsJapanese = CultureInfo.CurrentUICulture.Name.StartsWith("ja");

        private readonly bool _autoStart;
        private readonly string? _savedWorkDir;
        private readonly bool _skipPermissions;
        private readonly bool _sandbox;
        private readonly bool _continue;

        public AntigravityLauncherForm(bool autoStart = false, string? savedWorkDir = null, bool skipPermissions = true, bool sandbox = true, bool @continue = true)
        {
            _autoStart = autoStart;
            _savedWorkDir = savedWorkDir;
            _skipPermissions = skipPermissions;
            _sandbox = sandbox;
            _continue = @continue;

            InitializeComponent();
            _workDirTextBox.Text = _savedWorkDir ?? Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            _skipPermissionsCheckBox.Checked = _skipPermissions;
            _sandboxCheckBox.Checked = _sandbox;
            _continueCheckBox.Checked = _continue;
        }

        private void InitializeComponent()
        {
            Text = "Antigravity CLI Launcher";
            Size = new System.Drawing.Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Form global font setting
            Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            var mainTable = CreateMainLayout();
            Controls.Add(mainTable);

            // Work directory controls
            var workDirLabel = new Label
            {
                Text = IsJapanese ? "作業ディレクトリ:" : "Work Directory:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 0),
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            mainTable.Controls.Add(workDirLabel, 0, 0);

            _workDirTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            mainTable.Controls.Add(_workDirTextBox, 1, 0);

            _browseButton = new Button
            {
                Text = "Browse...",
                Anchor = AnchorStyles.Right,
                Width = 100,
                Height = 40,
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            _browseButton.Click += BrowseButton_Click;
            mainTable.Controls.Add(_browseButton, 2, 0);

            // Options flow panel
            var optionsFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 5, 0, 5)
            };
            mainTable.SetColumnSpan(optionsFlow, 3);
            mainTable.Controls.Add(optionsFlow, 0, 1);

            _skipPermissionsCheckBox = new CheckBox
            {
                Text = IsJapanese ? "権限チェックをスキップ (--dangerously-skip-permissions)" : "Skip permissions check (--dangerously-skip-permissions)",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(0, 5, 20, 5),
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            optionsFlow.Controls.Add(_skipPermissionsCheckBox);

            _sandboxCheckBox = new CheckBox
            {
                Text = IsJapanese ? "サンドボックスモード (--sandbox)" : "Sandbox mode (--sandbox)",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(0, 5, 20, 5),
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            optionsFlow.Controls.Add(_sandboxCheckBox);

            _continueCheckBox = new CheckBox
            {
                Text = IsJapanese ? "直前の会話を継続 (--continue)" : "Continue session (--continue)",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(0, 5, 20, 5),
                Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            optionsFlow.Controls.Add(_continueCheckBox);

            // Log text box
            _logTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point),
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248)
            };
            mainTable.SetColumnSpan(_logTextBox, 3);
            mainTable.Controls.Add(_logTextBox, 0, 2);

            // Start button
            _startButton = new Button
            {
                Text = "Start Antigravity CLI",
                Dock = DockStyle.Fill,
                Height = 40,
                Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            _startButton.Click += StartButton_Click;
            mainTable.SetColumnSpan(_startButton, 3);
            mainTable.Controls.Add(_startButton, 0, 3);
        }

        private TableLayoutPanel CreateMainLayout()
        {
            var mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 4,
                Padding = new Padding(10)
            };

            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            return mainTable;
        }

        private void BrowseButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _workDirTextBox.Text = dialog.SelectedPath;
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (_autoStart)
            {
                Log(IsJapanese ? "再起動後の自動実行を開始します..." : "Starting auto-execution after restart...");
                await Task.Delay(1000);
                await PerformStartOperation();
            }
        }

        private async void StartButton_Click(object? sender, EventArgs e)
        {
            await PerformStartOperation();
        }

        private async Task PerformStartOperation()
        {
            _startButton.Enabled = false;
            if (!_autoStart) _logTextBox.Clear();

            try
            {
                var workDir = _workDirTextBox.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(workDir))
                {
                    ShowError(IsJapanese ? "作業ディレクトリを選択してください。" : "Please select a working directory.");
                    return;
                }

                await EnsureWorkingDirectoryExists(workDir);
                Log(IsJapanese ? $"作業ディレクトリ: {workDir}" : $"Working directory: {workDir}");

                var installationResult = await CheckAndInstallDependencies(workDir);
                if (installationResult.ShouldRestart)
                {
                    await HandleApplicationRestart(workDir);
                    return;
                }

                await StartAgyCli(workDir);
            }
            catch (Exception ex)
            {
                Log(IsJapanese ? $"エラーが発生しました: {ex.Message}" : $"An error occurred: {ex.Message}");
            }
            finally
            {
                _startButton.Enabled = true;
            }
        }

        private static void ShowError(string message)
        {
            var title = IsJapanese ? "エラー" : "Error";
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private Task EnsureWorkingDirectoryExists(string workDir)
        {
            if (!Directory.Exists(workDir))
            {
                Log(IsJapanese ? "作業ディレクトリが存在しません。作成中..." : "Working directory does not exist. Creating...");
                Directory.CreateDirectory(workDir);
            }
            return Task.CompletedTask;
        }

        private async Task<(bool ShouldRestart, bool NodeInstalled, bool AgyInstalled)> CheckAndInstallDependencies(string workDir)
        {
            var agyInstalled = await CheckAndInstallAgyCliAsync(workDir);

            return (agyInstalled, false, agyInstalled);
        }

        private async Task HandleApplicationRestart(string workDir)
        {
            Log(IsJapanese ? "\n新しいインストールが完了しました。" : "\nNew installations completed.");
            Log(IsJapanese ? $"環境変数を更新するため、{RESTART_DELAY_MS / 1000}秒後にアプリケーションを自動再起動します..." : $"Restarting application in {RESTART_DELAY_MS / 1000} seconds to update environment variables...");
            await Task.Delay(RESTART_DELAY_MS);
            Log(IsJapanese ? "アプリケーションを再起動中..." : "Restarting application...");
            RestartApplication(workDir);
        }

        private async Task StartAgyCli(string workDir)
        {
            Log(IsJapanese ? "\nAntigravity CLIを起動中..." : "\nStarting Antigravity CLI...");
            LogCurrentPath();

            var workingCommand = await FindWorkingAgyCommand(workDir);
            if (workingCommand == null)
            {
                Log(IsJapanese ? "エラー: 利用可能なAntigravity CLIコマンドが見つかりません。" : "ERROR: No working Antigravity CLI command found.");
                return;
            }

            LaunchAgyInNewWindow(workDir, workingCommand);
            Log(IsJapanese ? "Antigravity CLIが正常に起動しました。ランチャーを終了します..." : "Antigravity CLI started successfully. Closing launcher...");
            await Task.Delay(UI_DELAY_MS);
            Application.Exit();
        }

        private void LogCurrentPath()
        {
            var currentPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            var displayPath = currentPath.Length > PATH_DISPLAY_LENGTH
                ? currentPath.Substring(0, PATH_DISPLAY_LENGTH) + "..."
                : currentPath;
            Log(IsJapanese ? $"現在のPATH: {displayPath}" : $"Current PATH: {displayPath}");
        }

        private async Task<string?> FindWorkingAgyCommand(string workDir)
        {
            string[] agyCommands = { "agy.exe", "agy" };

            foreach (var cmd in agyCommands)
            {
                Log(IsJapanese ? $"コマンドをテスト中: {cmd}" : $"Testing command: {cmd}");
                if (await IsCommandAvailableAsync(cmd, "--version", workDir))
                {
                    Log(IsJapanese ? $"動作するコマンドを発見: {cmd}" : $"Found working command: {cmd}");
                    return cmd;
                }
            }

            // Direct executable path check as ultimate fallback
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var agyPath = Path.Combine(localAppData, "agy", "bin", "agy.exe");
            if (File.Exists(agyPath))
            {
                Log(IsJapanese ? $"実行ファイル直下での動作を確認: {agyPath}" : $"Found working direct executable: {agyPath}");
                return agyPath;
            }

            return null;
        }

        private void LaunchAgyInNewWindow(string workDir, string command)
        {
            var codePage = IsJapanese ? 932 : 65001;
            
            // Build arguments
            var argsList = new System.Collections.Generic.List<string>();
            if (_skipPermissionsCheckBox.Checked) argsList.Add("--dangerously-skip-permissions");
            if (_sandboxCheckBox.Checked) argsList.Add("--sandbox");
            if (_continueCheckBox.Checked) argsList.Add("--continue");

            var agyArguments = string.Join(" ", argsList);
            var escapedCommand = $"\"{command}\"";
            var fullAgyCommand = string.IsNullOrEmpty(agyArguments) ? escapedCommand : $"{escapedCommand} {agyArguments}";

            var setupAndRun = $"chcp {codePage} >nul & cd /d \"{workDir}\" && {fullAgyCommand}";

            // Launch command in classic CMD window
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c start \"\" cmd.exe /k \"{setupAndRun}\"",
                UseShellExecute = true,
            });
        }



        private async Task<bool> CheckAndInstallAgyCliAsync(string workDir)
        {
            Log(IsJapanese ? "\nAntigravity CLIを確認中..." : "\nChecking for Antigravity CLI...");
            
            if (await IsCommandAvailableAsync("agy", "--version", workDir) || await IsCommandAvailableAsync("agy.exe", "--version", workDir))
            {
                Log(IsJapanese ? "Antigravity CLIは既にインストールされています。" : "Antigravity CLI is already installed.");
                return false;
            }

            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var agyPath = Path.Combine(localAppData, "agy", "bin", "agy.exe");
            if (File.Exists(agyPath))
            {
                Log(IsJapanese ? "Antigravity CLIの実行ファイルが既に存在します。" : "Antigravity CLI executable already exists.");
                return false;
            }

            return await InstallAgyCli(workDir);
        }

        private async Task<bool> InstallAgyCli(string workDir)
        {
            Log(IsJapanese ? "Antigravity CLIがインストールされていません。PowerShell経由でインストール中..." : "Antigravity CLI is not installed. Installing via PowerShell...");
            try
            {
                await RunProcessAsync("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"irm https://antigravity.google/cli/install.ps1 | iex\"", workDir);
                Log(IsJapanese ? "Antigravity CLIのインストールが完了しました。" : "Antigravity CLI installation completed.");

                return await VerifyAgyInstallation(workDir);
            }
            catch (Exception ex)
            {
                Log(IsJapanese ? $"Antigravity CLIのインストールに失敗しました: {ex.Message}" : $"Failed to install Antigravity CLI: {ex.Message}");
                Log(IsJapanese ? "手動で `irm https://antigravity.google/cli/install.ps1 | iex` を実行してインストールしてください。" : "Please manually install by running `irm https://antigravity.google/cli/install.ps1 | iex`.");
                return false;
            }
        }

        private async Task<bool> VerifyAgyInstallation(string workDir)
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var agyExePath = Path.Combine(localAppData, "agy", "bin", "agy.exe");
            if (File.Exists(agyExePath))
            {
                Log(IsJapanese ? "Antigravity CLIのインストールが正常に確認されました（実行ファイルを確認）。" : "Antigravity CLI installation verified successfully (verified executable).");
                return true;
            }

            if (await IsCommandAvailableAsync("agy", "--version", workDir))
            {
                Log(IsJapanese ? "Antigravity CLIのインストールが正常に確認されました。" : "Antigravity CLI installation verified successfully.");
                return true;
            }

            Log(IsJapanese ? "警告: Antigravity CLIのインストールを確認できませんでした。再起動または手動でのインストールが必要な場合があります。" : "WARNING: Antigravity CLI installation could not be verified. You may need to restart or install manually.");
            return true;
        }

        private async Task<bool> IsCommandAvailableAsync(string command, string args, string workDir)
        {
            try
            {
                using var process = new Process { StartInfo = CreateProcessStartInfo(command, args, workDir) };
                process.Start();
                await process.WaitForExitAsync();
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }

        private async Task RunProcessAsync(string fileName, string arguments, string workDir)
        {
            using var process = new Process
            {
                StartInfo = CreateProcessStartInfo(fileName, arguments, workDir),
                EnableRaisingEvents = true
            };

            process.OutputDataReceived += (_, e) => { if (e.Data != null) Log(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) Log((IsJapanese ? "エラー: " : "ERROR: ") + e.Data); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync();
        }

        private ProcessStartInfo CreateProcessStartInfo(string fileName, string arguments, string workDir)
        {
            if (fileName == "node" || fileName == "npm")
            {
                return CreateCmdProcessStartInfo(fileName, arguments, workDir);
            }

            var startInfo = CreateBasicProcessStartInfo(fileName, arguments, workDir);
            EnhanceProcessEnvironment(startInfo);
            return startInfo;
        }

        private static ProcessStartInfo CreateCmdProcessStartInfo(string fileName, string arguments, string workDir)
        {
            return new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c {fileName} {arguments}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
                StandardErrorEncoding = System.Text.Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workDir
            };
        }

        private static ProcessStartInfo CreateBasicProcessStartInfo(string fileName, string arguments, string workDir)
        {
            return new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
                StandardErrorEncoding = System.Text.Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workDir
            };
        }

        private static void EnhanceProcessEnvironment(ProcessStartInfo startInfo)
        {
            var currentPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            var enhancedPath = BuildEnhancedPath(currentPath);
            startInfo.EnvironmentVariables["PATH"] = enhancedPath;
        }

        private static string BuildEnhancedPath(string currentPath)
        {
            var pathBuilder = new System.Text.StringBuilder(currentPath);

            AddAgyPath(pathBuilder);
            AddNodeJsPath(pathBuilder);
            AddNpmPaths(pathBuilder);

            return pathBuilder.ToString();
        }

        private static void AddAgyPath(System.Text.StringBuilder pathBuilder)
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(localAppData))
            {
                var agyPath = Path.Combine(localAppData, "agy", "bin");
                if (Directory.Exists(agyPath))
                {
                    pathBuilder.Insert(0, agyPath + Path.PathSeparator);
                }
            }
        }

        private static void AddNodeJsPath(System.Text.StringBuilder pathBuilder)
        {
            var programFiles = Environment.GetEnvironmentVariable("ProgramFiles");
            if (programFiles != null)
            {
                var nodeJsPath = Path.Combine(programFiles, "nodejs");
                if (Directory.Exists(nodeJsPath))
                {
                    pathBuilder.Insert(0, nodeJsPath + Path.PathSeparator);
                }
            }
        }

        private static void AddNpmPaths(System.Text.StringBuilder pathBuilder)
        {
            var appData = Environment.GetEnvironmentVariable("APPDATA");
            var userProfile = Environment.GetEnvironmentVariable("USERPROFILE");

            if (appData != null)
            {
                var npmPath = Path.Combine(appData, "npm");
                if (Directory.Exists(npmPath))
                {
                    pathBuilder.Insert(0, npmPath + Path.PathSeparator);
                }
            }

            if (userProfile != null)
            {
                var npmGlobalPath = Path.Combine(userProfile, "AppData", "Roaming", "npm");
                if (Directory.Exists(npmGlobalPath))
                {
                    pathBuilder.Insert(0, npmGlobalPath + Path.PathSeparator);
                }
            }
        }

        private void Log(string message)
        {
            if (_logTextBox.InvokeRequired)
            {
                _logTextBox.Invoke(new Action<string>(Log), message);
            }
            else
            {
                _logTextBox.AppendText(message + Environment.NewLine);
                _logTextBox.ScrollToCaret();
            }
        }

        private void RestartApplication(string? workDir = null)
        {
            try
            {
                RefreshEnvironmentVariables();

                var currentExePath = Application.ExecutablePath;
                var arguments = string.Empty;

                if (!string.IsNullOrEmpty(workDir))
                {
                    arguments = $"--auto-start --work-dir \"{workDir}\"";
                    if (!_skipPermissionsCheckBox.Checked) arguments += " --skip-permissions-false";
                    if (!_sandboxCheckBox.Checked) arguments += " --sandbox-false";
                    if (!_continueCheckBox.Checked) arguments += " --continue-false";
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = currentExePath,
                    Arguments = arguments,
                    UseShellExecute = true
                });
                Application.Exit();
            }
            catch (Exception ex)
            {
                Log(IsJapanese ? $"アプリケーションの再起動に失敗しました: {ex.Message}" : $"Failed to restart application: {ex.Message}");
            }
        }

        private static void RefreshEnvironmentVariables()
        {
            try
            {
                TryRefreshenvCommand();
                TryRegistryRefresh();
            }
            catch
            {
                // If all methods fail, continue anyway
            }
        }

        private static void TryRefreshenvCommand()
        {
            try
            {
                using var refreshProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = "/c refreshenv",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };
                refreshProcess.Start();
                refreshProcess.WaitForExit();
            }
            catch { /* Continue to next method */ }
        }

        private static void TryRegistryRefresh()
        {
            try
            {
                RefreshSystemPath();
                RefreshUserPath();
            }
            catch { /* Registry access might fail */ }
        }

        private static void RefreshSystemPath()
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\Environment");
            var systemPath = key?.GetValue("PATH")?.ToString();
            if (!string.IsNullOrEmpty(systemPath))
            {
                Environment.SetEnvironmentVariable("PATH", systemPath, EnvironmentVariableTarget.Process);
            }
        }

        private static void RefreshUserPath()
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Environment");
            var userPath = key?.GetValue("PATH")?.ToString();
            if (!string.IsNullOrEmpty(userPath))
            {
                var currentPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process) ?? "";
                Environment.SetEnvironmentVariable("PATH", currentPath + Path.PathSeparator + userPath, EnvironmentVariableTarget.Process);
            }
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var (autoStart, workDir, skipPermissions, sandbox, @continue) = ParseCommandLineArgs(args);
            Application.Run(new AntigravityLauncherForm(autoStart, workDir, skipPermissions, sandbox, @continue));
        }

        private static (bool AutoStart, string? WorkDir, bool SkipPermissions, bool Sandbox, bool Continue) ParseCommandLineArgs(string[] args)
        {
            var autoStart = false;
            string? workDir = null;
            var skipPermissions = true;
            var sandbox = true;
            var @continue = true;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLower())
                {
                    case "--auto-start":
                        autoStart = true;
                        break;
                    case "--work-dir":
                        if (i + 1 < args.Length)
                        {
                            workDir = args[i + 1];
                            i++;
                        }
                        break;
                    case "--skip-permissions-false":
                        skipPermissions = false;
                        break;
                    case "--sandbox-false":
                        sandbox = false;
                        break;
                    case "--continue-false":
                        @continue = false;
                        break;
                }
            }

            return (autoStart, workDir, skipPermissions, sandbox, @continue);
        }
    }

    public static class ProcessExtensions
    {
        public static Task<int> WaitForExitAsync(this Process process)
        {
            var tcs = new TaskCompletionSource<int>();
            process.EnableRaisingEvents = true;
            process.Exited += (object sender, EventArgs e) => tcs.TrySetResult(process.ExitCode);

            if (process.HasExited)
            {
                tcs.TrySetResult(process.ExitCode);
            }

            return tcs.Task;
        }
    }
}
