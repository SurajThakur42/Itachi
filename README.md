# ITACHI

### Your Personal AI Assistant for Windows

**Talk to your computer. Give it commands. Let AI handle the work.**

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-blue?logo=windows" />
  <img src="https://img.shields.io/badge/.NET-10-purple?logo=dotnet" />
  <img src="https://img.shields.io/badge/License-MIT-green" />
  <img src="https://img.shields.io/badge/Project-Open%20Source-brightgreen" />
</p>

<p align="center">
  <a href="https://github.com/SurajThakur42/ITACHI/releases/latest">
    <img src="https://img.shields.io/github/v/release/SurajThakur42/ITACHI" />
  </a>
  <a href="https://github.com/SurajThakur42/ITACHI/actions/workflows/build.yml">
    <img src="https://github.com/SurajThakur42/ITACHI/actions/workflows/build.yml/badge.svg" />
  </a>
</p>

<p align="center">
  <a href="https://github.com/SurajThakur42/ITACHI/releases/latest">
    <strong>⬇ DOWNLOAD ITACHI</strong>
  </a>
  &nbsp; | &nbsp;
  <a href="https://github.com/SurajThakur42/ITACHI">
    <strong>VIEW SOURCE CODE</strong>
  </a>
</p>

---

<p align="center">
  <img src="docs/images/cockpit.jpg" alt="ITACHI desktop cockpit" width="90%" />
</p>

## What is ITACHI?

**ITACHI is a personal AI assistant for Windows that lets you control your computer using natural language.**

Instead of manually navigating through applications, searching for files, or performing repetitive tasks, you can simply talk to ITACHI or type a command.

ITACHI combines artificial intelligence, voice interaction, desktop automation, personal memory, and productivity tools in one desktop application.

It is designed to make your Windows experience more intelligent, interactive, and productive.

> Your computer. Your commands. Your AI assistant.

## ✨ Features

- **Voice Interaction:** Talk to ITACHI in English, Hindi, or Hinglish.
- **AI Intelligence:** Connect Gemini, OpenAI, Claude, OpenRouter, Groq, or compatible AI providers.
- **Desktop Automation:** Open applications, locate files, control media, and interact with other windows.
- **Personal Memory:** Remember information and preferences you explicitly provide.
- **Daily Planning:** Organize tasks, deadlines, and reminders.
- **AI Research:** Research topics and explain information with sources and pictures.
- **Visual Explanations:** Understand complex topics through visual explanations.
- **Glass Cockpit Interface:** An interactive assistant interface directly on your desktop.
- **Safety Controls:** Permission requests before irreversible actions, action history, and emergency stop.
- **Offline Support:** Optional local AI and speech capabilities using CPU-based models.

## 📥 Download and Installation

Getting started with ITACHI is straightforward.

### Step 1. Download ITACHI

Visit the official GitHub Releases page:

**[Download the Latest ITACHI Release](https://github.com/SurajThakur42/ITACHI/releases/latest)**

Download the Windows installer:

`ITACHI-Setup-0.9.0.exe`

Always download the installer from the official repository's Releases page.

### Step 2. Check System Requirements

Before installing, make sure your computer meets the following requirements.

| Requirement | Minimum |
|---|---|
| Operating System | Windows 11 64-bit or Windows 10 version 2004+ |
| Architecture | x64 |
| Storage | Approximately 300 MB for the application |
| Administrator Rights | Not required |
| Internet | Required for cloud AI providers |
| .NET SDK | Not required for the packaged installer |

**Note:** Optional offline AI models and speech components require additional storage and system memory.

### Step 3. Install ITACHI

1. Locate the downloaded `ITACHI-Setup-0.9.0.exe` file.
2. Double-click the installer.
3. Follow the installation instructions.
4. Launch ITACHI after installation.
5. Complete the initial setup.

**Windows SmartScreen Warning**

Windows may display a message saying:

`Windows protected your PC`

This can happen because the installer does not have a paid code-signing certificate.

Before proceeding:

1. Verify the installer's SHA-256 hash against `SHA256.txt` provided with the release.
2. If the hashes match, review the warning and make an informed decision.
3. If the hashes do not match, do not run the installer.

You can check the file hash using PowerShell:

```powershell
Get-FileHash .\ITACHI-Setup-0.9.0.exe -Algorithm SHA256
```

### Step 4. Configure Your AI Provider

When ITACHI launches for the first time, open:

**Settings → AI**

Choose an AI provider and configure your API key.

| AI Provider | API Key |
|---|---|
| Google Gemini | https://aistudio.google.com/apikey |
| OpenAI | https://platform.openai.com/api-keys |
| Anthropic Claude | https://platform.claude.com/settings/keys |
| OpenRouter | https://openrouter.ai/settings/keys |
| Groq | https://console.groq.com/keys |
| Ollama / LM Studio | Local server configuration |

Some providers offer free usage tiers, while others charge according to usage.

After entering your API key, ITACHI validates the connection and allows you to select an available model.

**Security:** API keys are encrypted for your Windows account. Never share your API keys publicly or upload them to GitHub.

### Step 5. Start Using ITACHI

Once configured, ITACHI is ready to use.

Try commands such as:

- "Hey ITACHI, what's my plan today?"
- "Open Notepad."
- "Find my invoice."
- "Explain black holes visually."
- "Add a task: Complete my project by Friday."
- "Remember that I work on my projects every Sunday."

ITACHI supports English, Hindi, and Hinglish.

---

## 🎮 Keyboard Shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl + Alt + V` | Start or stop voice interaction |
| `Ctrl + Alt + Space` | Open text input |
| `Ctrl + Alt + I` | Alternative text input shortcut |
| `Ctrl + Alt + H` | Open or close cockpit |
| `Ctrl + Alt + X` | Dismiss interface and stop speaking |
| `Ctrl + Alt + Y` | Approve an action |
| `Ctrl + Alt + N` | Reject an action |
| `Ctrl + Alt + End` | Emergency stop |

To resume after an emergency stop, type:

`resume`

## 🧠 AI and Offline Capabilities

ITACHI supports both cloud-based and local AI.

### Cloud AI

Connect your preferred provider through the AI settings.

Supported providers include:

- Google Gemini
- OpenAI
- Anthropic Claude
- OpenRouter
- Groq
- OpenAI-compatible APIs

### Local AI

ITACHI also supports optional CPU-based local AI.

Through **Settings → Offline**, you can download:

- Local speech recognition.
- English and Hindi voice support.
- Gemma 4 E2B local model.

Recommended system memory:

| Component | Recommended RAM |
|---|---|
| Local speech | 4 GB |
| Local AI | 8 GB |

Local inference may be slower than cloud-based AI.

An NVIDIA GPU or CUDA is not required.

Optional local programs require the Microsoft Visual C++ runtime:

https://aka.ms/vs/17/release/vc_redist.x64.exe

## 🖥️ Interface Preview

### ITACHI Cockpit

<img src="docs/images/cockpit.jpg" alt="ITACHI Cockpit" width="100%" />

### AI Research

<img src="docs/images/research.jpg" alt="ITACHI Research Interface" width="100%" />

### Deep Focus Mode

<img src="docs/images/deep-focus.jpg" alt="ITACHI Deep Focus Mode" width="100%" />

### First-Time Setup

<img src="docs/images/first-steps.jpg" alt="ITACHI Initial Setup" width="100%" />

## 🔒 Privacy and Security

Privacy is an important part of ITACHI's design.

- Personal memory, tasks, and API keys are stored locally.
- Application data is stored in `%LOCALAPPDATA%\Itachi`.
- Your prompts are sent to the AI provider you configure.
- Mail, memory, and previous chats are not automatically shared with cloud AI.
- No user account is required.
- The application does not implement user tracking.

Read the complete security documentation:

[Security Documentation](docs/SECURITY.md)

## 🛠️ Build from Source

Developers can clone the repository and build ITACHI locally.

### Prerequisites

- Windows 10 or Windows 11 (64-bit).
- .NET 10 SDK.
- Git for Windows.
- PowerShell.

Download the prerequisites:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Git for Windows](https://git-scm.com/download/win)

### Clone the Repository

```powershell
git clone https://github.com/SurajThakur42/ITACHI.git

cd ITACHI
```

### Build and Run

```powershell
.\setup.ps1
```

After the setup completes:

```powershell
& ".\Start ITACHI.cmd"
```

### Run Tests

From Git Bash:

```bash
bash ./test.sh
```

### Download Optional Local Models

```bash
bash scripts/get-models.sh all
```

The local AI model download is approximately 3.35 GB. Speech and voice components are downloaded separately.

### Package the Installer

Using PowerShell 7:

```powershell
./scripts/package.ps1
```

## ⚠️ Known Limitations

ITACHI is an evolving open-source project.

- Desktop automation may occasionally miss controls in other applications.
- Local CPU-based AI inference can be slower than cloud inference.
- Local AI and speech performance have not yet been verified across a wide range of hardware.
- FFmpeg is required for silence removal and subtitle generation and is not bundled.
- The modified development checkout has not yet been built or executed because the development machine is missing the required .NET SDK.

Features and compatibility may improve with future releases.

## 🗺️ Project Documentation

Explore the project's technical documentation:

| Document | Description |
|---|---|
| [Architecture](docs/ARCHITECTURE.md) | Internal architecture |
| [Security](docs/SECURITY.md) | Privacy and security |
| [Integrations](docs/INTEGRATIONS.md) | External integrations |
| [Hardware Compatibility](docs/HARDWARE_COMPATIBILITY.md) | Hardware requirements |
| [Feature Verification](docs/FEATURE_VERIFICATION.md) | Feature verification |
| [Changelog](CHANGELOG.md) | Version history |
| [Third-Party Licences](docs/THIRD_PARTY_LICENSES.md) | Third-party acknowledgements |

## 🤝 Contributing

Contributions, suggestions, bug reports, and improvements are welcome!

If you want to contribute:

1. Fork the repository.
2. Create a new branch.
3. Make your changes.
4. Test your changes.
5. Submit a pull request.

Please read [CONTRIBUTING.md](CONTRIBUTING.md) before contributing.

For security-related issues, use the private reporting process described in the repository's security policy rather than opening a public issue.

## 📜 Licence

ITACHI's source code is licensed under the **MIT License**.

See [LICENSE](LICENSE) for complete details.

Third-party components retain their respective licences.

The ITACHI name and eye design refer to an existing fictional character and are not covered by the MIT licence. Please read [NOTICE.md](NOTICE.md) before reusing these elements.

An original eye design can be selected in Settings under Behaviour.

---

## ⭐ Support the Project

If you find ITACHI useful, consider supporting its development.

- ⭐ Star this repository.
- 🍴 Fork the project.
- 🐛 Report bugs and issues.
- 💡 Suggest new features.
- 🔧 Contribute improvements.
- 📢 Share ITACHI with other developers.

Every contribution helps make ITACHI better.

<p align="center">
  <strong>ITACHI — Your Personal AI Assistant.</strong>
  <br />
  Built for productivity. Designed for intelligence.
</p>

<p align="center">
  <a href="https://github.com/SurajThakur42/ITACHI/releases/latest">
    Download ITACHI
  </a>
  ·
  <a href="https://github.com/SurajThakur42/ITACHI">
    GitHub Repository
  </a>
</p>