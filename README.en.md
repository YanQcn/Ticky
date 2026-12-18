<p align="center">
  <img width="100%" src="docs/images/banner-en.png" alt="Ticky · 轻记 — Every checkmark deserves confetti.">
</p>

<p align="center">
  <b>A local-first Windows to-do widget. Add a task or check one off while the widget stays locked.</b>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases/latest/download/Ticky-Windows.zip"><img src="docs/images/download.svg" width="264" alt="Download Ticky for Windows (ZIP)"></a>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases/latest">Release notes &amp; SHA-256</a> ·
  <a href="#demo">Demos</a> ·
  <a href="README.md">简体中文</a>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases"><img alt="Version" src="https://img.shields.io/github/v/release/YanQcn/Ticky?color=16735d&amp;label=version"></a>
  <a href="https://github.com/YanQcn/Ticky/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/YanQcn/Ticky/total?color=336fa1"></a>
  <a href="https://github.com/YanQcn/Ticky/actions/workflows/windows.yml"><img alt="Windows build" src="https://github.com/YanQcn/Ticky/actions/workflows/windows.yml/badge.svg?branch=main"></a>
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-7356a3"></a>
</p>

![Ticky showing a shoot checklist, subtasks and countdown over a mountain lake wallpaper](docs/images/desktop.jpg)

*Actual WPF card rendered over an original AI-generated wallpaper with sample tasks.*

<a id="demo"></a>

## From a quick note to a checkmark

| Desktop lock | Confetti | Deadline countdown |
| --- | --- | --- |
| Add or complete tasks while clicks elsewhere pass through. | Ticky saves first, then strikes out the title and fades the row. System animation preferences apply. | Yellow within 24 hours, orange within an hour, red when overdue. |
| **Optional AI** | **Four views** | **Local storage** |
| Turn a sentence into several tasks. Review changes before applying them. | Card, compact, capsule and transparent views remember their sizes. | Export JSON, undo a deletion or restore from the recycle bin. |

### Check things off without unlocking

<p align="center"><img src="completion.gif" width="346" alt="A click strikes out a task, scatters confetti and fades the row"></p>

Click the padlock to turn off always-on-top and keep Ticky behind normal windows. Type in the bottom bar and press **Enter** or click **＋**. Click the circle beside a task to finish it. In capsule view, **＋** opens quick entry. Unlock via the green padlock or the system tray to move the window, resize it or edit a task. Desktop lock uses window stacking. It does not embed Ticky in the wallpaper process.

### Plan tomorrow in one sentence

> Print handouts at 9 am tomorrow, buy coffee beans at 3 pm and go running at 8 pm.

![The AI assistant previews three reminders from a single request, then adds them after confirmation](docs/images/ai.gif)

This demo runs the real client against a **local mock response**. No external model was contacted. To connect your own service, open **⋯ → AI 配置** and enter a trusted OpenAI-compatible base URL, model name and API key. The URL typically ends in `/v1`. Ticky appends `/chat/completions`. Click **✦**, choose what to send and enter your request. The assistant can add, edit, move tasks to the top and complete non-recurring tasks. Review the proposed changes before confirming.

## Quick start

1. [Download Ticky-Windows.zip](https://github.com/YanQcn/Ticky/releases/latest/download/Ticky-Windows.zip), **extract all files** and run `Ticky.exe`. Requires 64-bit Windows with .NET Framework 4.8 or later. The executable is unsigned. A SHA-256 file is available on the [release page](https://github.com/YanQcn/Ticky/releases/latest).
2. The **interface and date shortcuts are in Chinese**. Task titles can be in English. Press **Alt + Q**, type `!! 明天下午3点 #Work Check the API` and press Enter for a high-priority task in Work with a reminder tomorrow at 3 pm. If the shortcut is taken, double-click the tray icon.
3. **截止** sets an optional deadline. A date alone defaults to 23:59. Reminder times are separate and default to 09:00 when only a reminder date is given. Notifications require Ticky to be running with Windows notifications enabled.
4. Double-click a title to edit. Open **已完成** to restore a completed task. Drag the header to move and the lower-right corner to resize. **⋯ → 外观与启动** controls theme, opacity, font size, shortcut and launch at sign-in.

<details>
<summary><b>Filters, recurring tasks, subtasks and migration</b></summary>

- **Search** via 筛选 for a title, project or subtask. Today, tomorrow and this week use the deadline first, then the reminder date. Weeks start on Monday. Only unfinished tasks with a deadline can be overdue.
- **Subtasks and projects.** Add one subtask per line in the editor. Click the progress ratio to check them off. Tasks sharing a project name share its color.
- **Recurrence.** Set the first reminder, then choose 每天 (daily), 每周 (weekly) or 每月 (monthly). Try `每周 18:00 Review notes`. Completing an occurrence creates the next one with reset subtasks. Short months use the last available day and the original day returns when possible. Restoring a completed occurrence leaves the next one in place.
- **Sorting and recovery.** Automatic sorting puts high priority first, then the earliest deadlines, with undated tasks last within each priority. Turn it off to drag tasks manually. Undo a deletion or restore from 回收站.
- **Import and export.** The ⋯ menu exports plain JSON including tasks, history, subtasks and project colors. AI settings and deleted items are excluded. Import skips IDs already in the list or recycle bin.
- **Upgrade.** Exit Ticky from the tray, back up `%LOCALAPPDATA%\Ticky` and replace the application files. To uninstall, disable launch at sign-in, exit and delete the program folder. Local data remains on your PC.

</details>

## Privacy

Tasks are stored as plain text in `%LOCALAPPDATA%\Ticky\tasks.json`. The previous copy is `tasks.json.bak`. Keep the data directory and exports private. AI sends your input by default. Broader scopes also send the selected task records. Windows DPAPI protects the API key. Older backups may retain encrypted settings.

## Build from source

Open PowerShell in the repository root on a Windows machine meeting the requirements above.

```powershell
.\scripts\package.ps1
```

The script builds in a temporary directory and runs `--test` without contacting a model or changing personal tasks. It verifies the extracted package and writes the ZIP and SHA-256 file to `bin`. To compile only, exit any copy running from the repository and run `.\build.ps1`.

The [Windows workflow](.github/workflows/windows.yml) builds, tests and packages pushes and pull requests to main. Pushing a release tag such as `v1.3.2` publishes a GitHub Release only after those checks pass.

[Quick start](QuickStart.txt) · [Roadmap (Chinese)](ROADMAP.md) · [Report an issue](https://github.com/YanQcn/Ticky/issues) · [MIT license](LICENSE)
