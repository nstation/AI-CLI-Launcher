using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AntigravityUninstaller
{
    public class UninstallerForm : Form
    {
        private Button _uninstallButton = null!;
        private TextBox _logTextBox = null!;


        // Language detection
        private static readonly bool IsJapanese = CultureInfo.CurrentUICulture.Name.StartsWith("ja");

        public UninstallerForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Antigravity CLI Uninstaller";
            Size = new System.Drawing.Size(900, 675);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            var mainTable = CreateMainLayout();
            Controls.Add(mainTable);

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
            mainTable.Controls.Add(_logTextBox, 0, 0);

            // Uninstall button
            _uninstallButton = new Button 
            { 
                Text = IsJapanese ? "アンインストール実行" : "Execute Uninstall", 
                Dock = DockStyle.Fill, 
                Height = 40,
                Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
            };
            _uninstallButton.Click += UninstallButton_Click;
            mainTable.Controls.Add(_uninstallButton, 0, 1);
        }

        private TableLayoutPanel CreateMainLayout()
        {
            var mainTable = new TableLayoutPanel 
            { 
                Dock = DockStyle.Fill, 
                RowCount = 2, 
                Padding = new Padding(10) 
            };

            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            return mainTable;
        }

        private async void UninstallButton_Click(object? sender, EventArgs e)
        {
            _uninstallButton.Enabled = false;
            _logTextBox.Clear();

            try
            {
                if (!ConfirmUninstallation())
                {
                    Log(IsJapanese ? "アンインストールがキャンセルされました。" : "Uninstall cancelled.");
                    return;
                }

                await PerformUninstallation();
                ShowCompletionMessage();
            }
            catch (Exception ex)
            {
                Log(IsJapanese ? $"\nエラーが発生しました: {ex.Message}" : $"\nAn error occurred: {ex.Message}");
            }
            finally
            {
                _uninstallButton.Enabled = true;
            }
        }

        private bool ConfirmUninstallation()
        {
            var confirmMessage = IsJapanese ? "Antigravity CLIをアンインストールします。よろしいですか？" : "Are you sure you want to uninstall Antigravity CLI?";

            var title = IsJapanese ? "確認" : "Confirmation";
            var result = MessageBox.Show(confirmMessage, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return result == DialogResult.Yes;
        }

        private async Task PerformUninstallation()
        {
            await UninstallAgyCliAsync();

            Log(IsJapanese ? "\nアンインストール処理が完了しました。" : "\nUninstallation process finished.");
        }

        private static void ShowCompletionMessage()
        {
            var message = IsJapanese ? "アンインストール処理が完了しました。" : "Uninstallation process completed.";
            var title = IsJapanese ? "完了" : "Completed";
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task UninstallAgyCliAsync()
        {
            Log(IsJapanese ? "Antigravity CLIの確認中..." : "Checking Antigravity CLI installation...");
            
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var agyDirPath = Path.Combine(localAppData, "agy");

            if (!Directory.Exists(agyDirPath))
            {
                Log(IsJapanese ? "Antigravity CLIのディレクトリが見つかりませんでした。" : "Antigravity CLI directory not found.");
            }
            else
            {
                Log(IsJapanese ? "Antigravity CLIのディレクトリを削除中..." : "Deleting Antigravity CLI directory...");
                try
                {
                    Directory.Delete(agyDirPath, true);
                    Log(IsJapanese ? "Antigravity CLIのバイナリが削除されました。" : "Antigravity CLI binary successfully removed.");
                }
                catch (Exception ex)
                {
                    Log(IsJapanese ? $"ディレクトリ削除中にエラーが発生しました: {ex.Message}" : $"Error while deleting directory: {ex.Message}");
                }
            }

            RemoveAgyFromUserPath();
            RemoveConfigFolders();
        }

        private void RemoveAgyFromUserPath()
        {
            Log(IsJapanese ? "ユーザーのPATH環境変数からパスをクリーンアップ中..." : "Cleaning path from user PATH environment variable...");
            try
            {
                var userPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? "";
                var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var pathToRemove = Path.Combine(localAppData, "agy", "bin");

                var paths = userPath.Split(new[] { Path.PathSeparator }, StringSplitOptions.RemoveEmptyEntries);
                var updatedPaths = new System.Collections.Generic.List<string>();
                var found = false;

                foreach (var p in paths)
                {
                    var trimmed = p.Trim();
                    if (string.Equals(trimmed, pathToRemove, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                    }
                    else
                    {
                        updatedPaths.Add(trimmed);
                    }
                }

                if (found)
                {
                    var newUserPath = string.Join(Path.PathSeparator.ToString(), updatedPaths);
                    Environment.SetEnvironmentVariable("PATH", newUserPath, EnvironmentVariableTarget.User);
                    Log(IsJapanese ? "PATH環境変数を更新しました。" : "Updated PATH environment variable.");
                }
                else
                {
                    Log(IsJapanese ? "PATH環境変数に該当するエントリはありませんでした。" : "No matching entry found in PATH environment variable.");
                }
            }
            catch (Exception ex)
            {
                Log(IsJapanese ? $"PATH環境変数のクリーンアップに失敗しました: {ex.Message}" : $"Failed to clean up PATH environment variable: {ex.Message}");
            }
        }

        private void RemoveConfigFolders()
        {
            Log(IsJapanese ? "設定フォルダとキャッシュファイルをクリーンアップ中..." : "Cleaning up configuration folders and cache files...");
            var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrEmpty(userProfile))
            {
                string[] folders = { ".antigravity", ".antigravitycli" };
                foreach (var folder in folders)
                {
                    var fullPath = Path.Combine(userProfile, folder);
                    if (Directory.Exists(fullPath))
                    {
                        try
                        {
                            Directory.Delete(fullPath, true);
                            Log(IsJapanese ? $"設定フォルダ削除成功: {folder}" : $"Successfully deleted config folder: {folder}");
                        }
                        catch (Exception ex)
                        {
                            Log(IsJapanese ? $"フォルダ {folder} の削除に失敗しました: {ex.Message}" : $"Failed to delete folder {folder}: {ex.Message}");
                        }
                    }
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
    }

    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UninstallerForm());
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
