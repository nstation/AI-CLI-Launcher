# AI CLI Launcher & Uninstaller

A comprehensive GUI application suite for easy AI CLI tools management on Windows.

Windows向けの AI CLI ツールを簡単に利用するための包括的な GUI アプリケーションセットです。

## 🌟 Features / 特徴

### Core Features / コア機能

- **One-Click Environment Setup / ワンクリック環境構築**: Automatic installation of Node.js and AI CLI tools / Node.js と AI CLI ツールを自動インストール
- **Multi-Language Support / 多言語対応**: Japanese for Japanese locale, English for others / 日本語環境では日本語、それ以外では英語で表示
- **Selective Uninstallation / 選択制アンインストール**: Remove only necessary components / 必要なコンポーネントのみを削除可能
- **High DPI Support / 高解像度対応**: Per-Monitor DPI Awareness (PerMonitorV2) for crisp display on high-resolution displays / 高解像度ディスプレイでも鮮明に表示
- **Lightweight / 軽量**: Compact executables optimized for .NET Framework 4.8.1 / .NET Framework 4.8.1向けに最適化されたコンパクトな実行ファイル
- **Safe Design / 安全設計**: Confirmation dialogs and real-time logs for transparency / 確認ダイアログとリアルタイムログで透明性を確保

### Launcher-Specific Features / ランチャー固有機能

#### Antigravity CLI Launcher
- **Permission Check Skip Option**: `--dangerously-skip-permissions` flag (enabled by default) / 権限チェックスキップオプション（デフォルト有効）
- **Sandbox Option**: `--sandbox` flag (enabled by default) / サンドボックスオプション（デフォルト有効）
- **Continue Option**: `--continue` flag (enabled by default) / 会話継続オプション（デフォルト有効）

#### Claude Code Launcher
- **Permission Check Skip Option**: `--dangerously-skip-permissions` flag (enabled by default) / 権限チェックスキップオプション（デフォルト有効）

#### Codex Launcher
- **Execution Permission Dropdown / 実行権限ドロップダウン**: Choose one of three execution modes / 次の3つの実行モードから1つを選択
  - **Full Access / フルアクセス**: No approvals or sandbox (`--dangerously-bypass-approvals-and-sandbox`) / 承認とサンドボックスを無効化
  - **Approve on My Behalf / 代理で承認**: Auto-review approval requests while retaining workspace sandboxing / ワークスペースのサンドボックスを維持しつつ、承認要求を自動レビュー
  - **Ask for Approval / 承認を求める**: Ask before actions outside the workspace or requiring network access (recommended) / ワークスペース外の操作やネットワークアクセス時に承認を求める（推奨）

#### Gemini Launcher
- **YOLO Mode Option**: `--yolo` flag (can be set via command line or checkbox) / YOLOモードオプション（コマンドラインまたはチェックボックスで設定可能）

## 📦 Included Applications / 含まれるアプリケーション

| Tool / ツール | Launcher / ランチャー | Uninstaller / アンインストーラー | Purpose / 用途 |
|------|----------|-------------|---------|
| **Google Antigravity** | AntigravityLauncher.exe | AntigravityUninstaller.exe | Google's terminal-first AI agent suite / Google のターミナルファースト AI エージェントスイート |
| **Google Gemini** | GeminiLauncher.exe | GeminiUninstaller.exe | Google's AI CLI tool / Google の AI CLI ツール |
| **Anthropic Claude Code** | ClaudeCodeLauncher.exe | ClaudeCodeUninstaller.exe | Anthropic's AI coding assistant / Anthropic の AI コーディングアシスタント |
| **OpenAI Codex** | CodexLauncher.exe | CodexUninstaller.exe | OpenAI's AI coding tool / OpenAI の AI コーディングツール |

## 🚀 Quick Start / クイックスタート

### Using the Launchers / ランチャーの使用方法

1. **Launch / 起動**: Double-click any launcher executable (e.g., `AntigravityLauncher.exe`) / 任意のランチャー実行ファイル（例：`AntigravityLauncher.exe`）をダブルクリック
2. **Set Work Directory / 作業フォルダ設定**: Use Browse button to select folder (default: Desktop) / Browseボタンでフォルダを選択（デフォルト: デスクトップ）
3. **Configure Options / オプション設定**: 
   - Antigravity CLI: Toggle permission skip, sandbox, and continue options / 権限スキップ、サンドボックス、セッション継続オプションを切り替え
   - Claude Code: Toggle permission check skip option / 権限チェックスキップオプションを切り替え
   - Codex: Select Full Access, Approve on My Behalf, or Ask for Approval from the execution permission dropdown / 実行権限ドロップダウンから「フルアクセス」「代理で承認」「承認を求める」を選択
   - Gemini: Toggle YOLO mode option / YOLOモードオプションを切り替え
4. **Start / 起動**: Click "Start" button to begin / 「Start」ボタンをクリックして開始

#### First-time Execution Auto-Process / 初回実行時の自動処理
- ✅ Node.js verification and auto-installation (using winget) (Note: Antigravity CLI does not require Node.js and skips this step) / Node.js の確認・自動インストール（winget使用）（注意：Antigravity CLIはNode.js不要のためこのステップをスキップします）
- ✅ AI CLI tool verification and auto-installation (using npm or official script) / AI CLI ツールの確認・自動インストール（npmまたは公式スクリプト使用）
- ✅ Automatic restart after 3 seconds to update environment variables / 環境変数更新のため3秒後に自動再起動
- ✅ Launch AI CLI in specified work folder / 指定した作業フォルダで AI CLI 起動

### Using the Uninstallers / アンインストーラーの使用方法

1. **Launch / 起動**: Double-click any uninstaller executable / 任意のアンインストーラー実行ファイルをダブルクリック
2. **Select Options / オプション選択**:
   - 🔸 **Uninstall AI CLI only / AI CLI のみアンインストール** (recommended / 推奨)
   - 🔸 **Uninstall AI CLI and Node.js / AI CLI と Node.js をアンインストール**
   - *(Note: AntigravityUninstaller does not require Node.js, so it runs the uninstallation directly without options / 注意: AntigravityUninstallerはNode.js不要のため、オプション選択画面はなく直接アンインストールを実行します)*
3. **Execute / 実行**: Click "Execute Uninstall" button / `アンインストール実行` ボタンをクリック
4. **Confirm / 確認**: Select "Yes" in confirmation dialog / 確認ダイアログで「はい」を選択

#### Uninstallation Process / アンインストール処理
- ✅ NPM package uninstallation (or directory removal for Antigravity) / NPMパッケージのアンインストール（Antigravityの場合はディレクトリ削除）
- ✅ Command file removal (`.cmd`, `.ps1`, etc.) / コマンドファイルの削除（`.cmd`、`.ps1`など）
- ✅ Configuration folder cleanup (`.antigravity`, `.claude`, etc.) / 設定フォルダのクリーンアップ（`.antigravity`、`.claude`など）
- ✅ Optional Node.js removal via winget (excluding Antigravity) / winget経由でのNode.js削除（オプション、Antigravityを除く）

## 💻 System Requirements / システム要件

### Operating Environment / 動作環境
- **OS**: Windows 10 / Windows 11
- **Architecture**: x64
- **Runtime**: .NET Framework 4.8.1 Runtime required (framework-dependent) / .NET Framework 4.8.1 Runtime必要（フレームワーク依存）
- **Internet**: Required only for initial installation / 初回インストール時のみ必要
- **Display**: High DPI displays fully supported / 高解像度ディスプレイ完全対応

### Required Permissions / 必要な権限
- **Standard User Rights / 標準ユーザー権限**: Basic operations / 基本動作
- **Administrator Rights / 管理者権限**: When running winget (automatic elevation prompt as needed) / winget実行時（必要に応じて自動で昇格要求）

## 🛠️ Technical Specifications / 技術仕様

### Development Technologies / 開発技術
- **.NET Framework 4.8.1** - Latest .NET Framework platform / 最新の.NET Frameworkプラットフォーム
- **Windows Forms** - Native Windows UI / ネイティブWindowsUI
- **C# 8.0** - Modern language features / モダンな言語機能
- **Framework-Dependent Deployment** - Requires .NET Framework 4.8.1 Runtime / .NET Framework 4.8.1 Runtime が必要
- **High DPI Awareness** - PerMonitorV2 DPI awareness via application manifest / アプリケーションマニフェストによるPerMonitorV2 DPI認識

### External Tools / 外部ツール
- **winget** - Node.js automatic installation / Node.js自動インストール
- **npm** - AI CLI tools automatic installation / AI CLI ツール自動インストール

### Installation Targets / インストール対象
- **Node.js**: `OpenJS.NodeJS` (Latest LTS) / 最新LTS
- **Google Antigravity CLI**: `agy` (Installed via official script) / 公式スクリプト経由でインストール
- **Google Gemini CLI**: `@google/gemini-cli` (Latest) / 最新版
- **Anthropic Claude Code**: `@anthropic-ai/claude-code` (Latest) / 最新版
- **OpenAI Codex**: `@openai/codex` (Latest) / 最新版

### High DPI Support / 高解像度対応
- **DPI Awareness Mode**: PerMonitorV2 (Windows 10/11)
- **Manifest Configuration**: Each application includes `app.manifest` with DPI awareness settings
- **Benefits**: 
  - Crisp text and UI elements on high-resolution displays / 高解像度ディスプレイでの鮮明なテキストとUI要素
  - Proper scaling across multiple monitors with different DPI settings / 異なるDPI設定の複数モニター間での適切なスケーリング
  - No blurry text or controls / ぼやけたテキストやコントロールなし

## 📁 Project Structure / プロジェクト構成

```
📁 Project Root/ プロジェクトルート/
├── 📄 README.md                    # This file / このファイル
├── 📁 AntigravityLauncher/
│   ├── 💻 AntigravityLauncher.cs        
│   ├── ⚙️ AntigravityLauncher.csproj   
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 AntigravityUninstaller/
│   ├── 💻 AntigravityUninstaller.cs     
│   ├── ⚙️ AntigravityUninstaller.csproj
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 GeminiLauncher/
│   ├── 💻 GeminiLauncher.cs        
│   ├── ⚙️ GeminiLauncher.csproj   
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 GeminiUninstaller/
│   ├── 💻 GeminiUninstaller.cs     
│   ├── ⚙️ GeminiUninstaller.csproj
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 ClaudeCodeLauncher/
│   ├── 💻 ClaudeCodeLauncher.cs    
│   ├── ⚙️ ClaudeCodeLauncher.csproj
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 ClaudeCodeUninstaller/
│   ├── 💻 ClaudeCodeUninstaller.cs 
│   ├── ⚙️ ClaudeCodeUninstaller.csproj
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
├── 📁 CodexLauncher/
│   ├── 💻 CodexLauncher.cs         
│   ├── ⚙️ CodexLauncher.csproj    
│   └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
└── 📁 CodexUninstaller/
    ├── 💻 CodexUninstaller.cs       
    ├── ⚙️ CodexUninstaller.csproj
    └── 📋 app.manifest              # DPI awareness manifest / DPI認識マニフェスト
```

## 🔧 Developer Information / 開発者向け情報

### Build Requirements / ビルド要件
- [.NET Framework 4.8.1 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net481) or Visual Studio 2019/2022 with .NET Framework 4.8.1 support

### Build Commands / ビルドコマンド

**Development Build / 開発用ビルド:**
```bash
dotnet build "AntigravityLauncher/AntigravityLauncher.csproj"
dotnet build "AntigravityUninstaller/AntigravityUninstaller.csproj"
dotnet build "GeminiLauncher/GeminiLauncher.csproj"
dotnet build "GeminiUninstaller/GeminiUninstaller.csproj"
dotnet build "ClaudeCodeLauncher/ClaudeCodeLauncher.csproj"
dotnet build "ClaudeCodeUninstaller/ClaudeCodeUninstaller.csproj"
dotnet build "CodexLauncher/CodexLauncher.csproj"
dotnet build "CodexUninstaller/CodexUninstaller.csproj"
```

**Release Build / リリース用ビルド:**

個別にビルドする場合 / Individual build:
```bash
dotnet build "AntigravityLauncher/AntigravityLauncher.csproj" -c Release
dotnet build "AntigravityUninstaller/AntigravityUninstaller.csproj" -c Release
dotnet build "GeminiLauncher/GeminiLauncher.csproj" -c Release
dotnet build "GeminiUninstaller/GeminiUninstaller.csproj" -c Release
dotnet build "ClaudeCodeLauncher/ClaudeCodeLauncher.csproj" -c Release
dotnet build "ClaudeCodeUninstaller/ClaudeCodeUninstaller.csproj" -c Release
dotnet build "CodexLauncher/CodexLauncher.csproj" -c Release
dotnet build "CodexUninstaller/CodexUninstaller.csproj" -c Release
```

すべてのプロジェクトを一度にリリースビルドする場合 / Build all projects in Release mode at once:
```bash
cd AntigravityLauncher && dotnet build -c Release && cd ..
cd AntigravityUninstaller && dotnet build -c Release && cd ..
cd GeminiLauncher && dotnet build -c Release && cd ..
cd GeminiUninstaller && dotnet build -c Release && cd ..
cd ClaudeCodeLauncher && dotnet build -c Release && cd ..
cd ClaudeCodeUninstaller && dotnet build -c Release && cd ..
cd CodexLauncher && dotnet build -c Release && cd ..
cd CodexUninstaller && dotnet build -c Release && cd ..
```

**Release Publication / リリース用発行:**
```bash
dotnet publish AntigravityLauncher -c Release
dotnet publish AntigravityUninstaller -c Release
dotnet publish GeminiLauncher -c Release
dotnet publish GeminiUninstaller -c Release
dotnet publish ClaudeCodeLauncher -c Release
dotnet publish ClaudeCodeUninstaller -c Release
dotnet publish CodexLauncher -c Release
dotnet publish CodexUninstaller -c Release
```

### Build Output / ビルド出力

**Release Build Output Location / リリースビルド出力場所:**
- 各プロジェクトの `bin\Release\net481\win-x64\` ディレクトリに実行ファイルが生成されます
- Executables are generated in each project's `bin\Release\net481\win-x64\` directory

**Output Files / 出力ファイル:**
- `AntigravityLauncher.exe` → `AntigravityLauncher/bin/Release/net481/win-x64/`
- `AntigravityUninstaller.exe` → `AntigravityUninstaller/bin/Release/net481/win-x64/`
- `GeminiLauncher.exe` → `GeminiLauncher/bin/Release/net481/win-x64/`
- `GeminiUninstaller.exe` → `GeminiUninstaller/bin/Release/net481/win-x64/`
- `ClaudeCodeLauncher.exe` → `ClaudeCodeLauncher/bin/Release/net481/win-x64/`
- `ClaudeCodeUninstaller.exe` → `ClaudeCodeUninstaller/bin/Release/net481/win-x64/`
- `CodexLauncher.exe` → `CodexLauncher/bin/Release/net481/win-x64/`
- `CodexUninstaller.exe` → `CodexUninstaller/bin/Release/net481/win-x64/`

### Code Quality / コード品質
- ✅ **Namespace Organization / 名前空間**: 適切な組織化
- ✅ **Asynchronous Processing / 非同期処理**: Task-based Asynchronous Pattern
- ✅ **Error Handling / エラーハンドリング**: 包括的な例外処理
- ✅ **Resource Management / リソース管理**: using文による確実な解放
- ✅ **Multi-Language Support / 多言語対応**: システムロケールに基づく自動言語切り替え
- ✅ **User Experience / ユーザビリティ**: 直感的UI・自動スクロール
- ✅ **High DPI Support / 高解像度対応**: アプリケーションマニフェストによるDPI認識

## 🔒 Security / セキュリティについて

### Safety Assurance / 安全性の確保
- ✅ **Transparency / 透明性**: ソースコード公開により動作内容を確認可能
- ✅ **Minimum Privileges / 最小権限**: 必要最小限の権限のみを要求
- ✅ **Local Processing / ローカル処理**: すべての処理はローカルマシン上で実行
- ✅ **Data Protection / データ保護**: 個人情報や設定情報の外部送信なし

### Digital Signature / 署名について
- ⚠️ **Unsigned / 未署名**: 個人開発のため、デジタル署名はありません
- 💡 **Workaround / 対策**: Windows Defenderで初回実行時に警告が表示される場合があります

## 🎯 Usage Notes / 使用上の注意

### Recommendations / 推奨事項
1. **First Run / 初回実行**: Wait for automatic restart after installation completion / インストール完了後は自動再起動を待つ
2. **Permissions / 権限**: Respond to administrator rights request when running winget / winget実行時の管理者権限要求に応じる
3. **Network / ネットワーク**: Ensure internet connection during installation / インストール時のインターネット接続を確保
4. **High DPI Displays / 高解像度ディスプレイ**: Applications automatically adapt to display scaling / アプリケーションは自動的にディスプレイスケーリングに適応します

### Limitations / 制限事項
1. **Platform / プラットフォーム**: Windows only (macOS/Linux not supported) / Windows専用（macOS/Linux非対応）
2. **Architecture / アーキテクチャ**: x64 only (x86/ARM not supported) / x64のみ（x86/ARM未対応）
3. **Language / 言語**: Japanese and English supported (other languages display in English) / 日本語・英語対応（その他の言語は英語で表示）
4. **Framework / フレームワーク**: Requires .NET Framework 4.8.1 Runtime / .NET Framework 4.8.1 Runtime が必要

### Japanese Input (IME) Notes / 日本語入力（IME）に関する注意点

一部環境で、ランチャーから起動したコマンドプロンプトに日本語が入力できないことがあります。以下の対策を実装・推奨しています。

- ランチャーは起動時にコードページを自動設定します（日本語OSでは `chcp 932`、それ以外では `chcp 65001`）。
- コマンドプロンプト（cmd.exe）を使用して起動します。
- もし解決しない場合は、次を確認してください：
  - コマンドプロンプトのプロパティで「旧バージョンのコンソールを使用する（レガシ）」が無効であること。
  - フォントを日本語対応の TrueType フォント（例: MS ゴシック）に変更。
  - Windows Terminal を既定のターミナル アプリケーションに設定。
  - 必要に応じて `reg add HKCU\\Console /v ForceV2 /t REG_DWORD /d 1 /f` を実行して新しいコンソールを強制。

## 📝 Version History / バージョン履歴

### Current Version / 現在のバージョン
- **Framework**: .NET Framework 4.8.1
- **High DPI Support**: PerMonitorV2 DPI awareness enabled
- **Language**: C# 8.0

### Key Features / 主要機能
- ✅ Automatic dependency installation / 依存関係の自動インストール
- ✅ Multi-language UI / 多言語UI
- ✅ High DPI display support / 高解像度ディスプレイ対応
- ✅ Selective uninstallation / 選択制アンインストール
- ✅ Real-time logging / リアルタイムログ
- ✅ Command-line argument support / コマンドライン引数サポート

## 📄 License / ライセンス

This project is provided as-is for personal and educational use.

このプロジェクトは個人利用および教育目的で提供されています。

## 🤝 Contributing / 貢献

Contributions, issues, and feature requests are welcome!

貢献、問題報告、機能リクエストを歓迎します！

---

**Note / 注意**: This application suite requires .NET Framework 4.8.1 Runtime to be installed on the target system. Please ensure the runtime is available before running the applications.

このアプリケーションセットは、対象システムに.NET Framework 4.8.1 Runtimeがインストールされている必要があります。アプリケーションを実行する前に、ランタイムが利用可能であることを確認してください。
