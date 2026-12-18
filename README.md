<p align="center">
  <img width="100%" src="docs/images/banner.png" alt="Ticky · 轻记 — 让每一次完成，都值得庆祝。">
</p>

<p align="center">
  <b>把待办锁在 Windows 桌面上，随手记、随手勾。无需登录，离线也能用。</b>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases/latest/download/Ticky-Windows.zip"><img src="docs/images/download.svg" width="264" alt="下载 Windows 免安装版 ZIP"></a>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases/latest">版本说明与校验文件</a> ·
  <a href="#demo">功能演示</a> ·
  <a href="README.en.md">English</a>
</p>
<p align="center">
  <a href="https://github.com/YanQcn/Ticky/releases"><img alt="Version" src="https://img.shields.io/github/v/release/YanQcn/Ticky?color=16735d&amp;label=version"></a>
  <a href="https://github.com/YanQcn/Ticky/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/YanQcn/Ticky/total?color=336fa1"></a>
  <a href="https://github.com/YanQcn/Ticky/actions/workflows/windows.yml"><img alt="Windows build" src="https://github.com/YanQcn/Ticky/actions/workflows/windows.yml/badge.svg?branch=main"></a>
  <a href="LICENSE"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-7356a3"></a>
</p>

![山湖壁纸上的 Ticky 卡片，显示拍摄计划、子任务和截止倒计时](docs/images/desktop.jpg)

*桌面效果图使用 Ticky 实际渲染的卡片、示例任务和 AI 生成的原创壁纸。*

<a id="demo"></a>

## 从记下第一件事到办结

| 锁定桌面 | 办结礼炮 | 截止倒计时 |
| --- | --- | --- |
| 锁定后仍能输入、保存和打勾，其余区域允许鼠标穿透。 | 先保存，再划线、撒彩纸、淡出。尊重系统动画设置。 | 24 小时内变黄，1 小时内变橙，逾期标红。 |
| **可选 AI 助手** | **四种视图** | **本地存储** |
| 用一句话创建多项待办，预览后再确认。 | 卡片、极简、胶囊、透明，分别记住大小。 | 支持 JSON 导入导出、撤销删除和回收站。 |

### 桌面上直接打勾

<p align="center"><img src="completion.gif" width="346" alt="点击左侧圆圈，标题被划掉，彩纸散开，任务淡出"></p>

点击左上角的锁，Ticky 会关闭置顶，退到普通窗口后面。在底部输入标题，按回车或点 **＋** 保存，点左侧圆圈办结。胶囊模式点 **＋** 快速添加。要挪动、缩放或编辑时，点绿色锁或从系统托盘解锁。锁定采用窗口层级控制，未嵌入壁纸进程。

### 一句话安排明天

> 明天早上 9 点打印讲义，下午 3 点买咖啡豆，晚上 8 点跑步。

![AI 助手接收一句话，预览三条带提醒的任务，用户确认后写入列表](docs/images/ai.gif)

演示使用真实客户端与**本机模拟回复**，展示从输入、预览到保存的流程，未连接外部模型。使用时打开 **⋯ → AI 配置**，填写可信的 OpenAI 兼容服务地址、模型名和密钥。地址一般以 `/v1` 结尾，程序会追加 `/chat/completions`。点 **✦** 选择发送范围并输入指令。支持新增、编辑、移动到首位和完成普通任务，涉及更改时请核对预览再确认。

## 快速开始

1. [下载 Ticky-Windows.zip](https://github.com/YanQcn/Ticky/releases/latest/download/Ticky-Windows.zip)，**解压整个压缩包**，双击 `Ticky.exe`。适用于装有 .NET Framework 4.8 或更高版本的 64 位 Windows。程序未做代码签名，校验文件见 [Releases](https://github.com/YanQcn/Ticky/releases/latest)。
2. 按 **Alt + Q**，输入 `!! 明天下午3点 #工作 核对接口` 并回车。你会得到一条高优先级任务，项目为「工作」，明天 15:00 提醒。快捷键冲突时可双击托盘图标。
3. **截止** 可以留空，选日期后默认 23:59。提醒时间独立设置，只填提醒日期默认 09:00。收到提醒需要程序在运行并允许系统通知。
4. 双击标题编辑，点 **已完成** 可恢复。拖动顶部移动，右下角缩放。打开 **⋯ → 外观与启动** 可调整主题、透明度、字号、快捷键和开机启动。

<details>
<summary><b>查询、循环、子任务和数据迁移</b></summary>

- **筛选** 支持搜索标题、项目和子任务。今日、明日、本周优先按截止时间，没有截止时按提醒时间。本周从周一开始。逾期仅统计未完成且有截止时间的任务。
- **子任务与项目** 在编辑窗口每行添加一个子任务，点列表中的比例逐项勾选。同名项目共享颜色。
- **重复提醒** 先填首次提醒，再选每天、每周或每月。也可输入 `每周 18:00 整理笔记`。办结后生成下一次并重置子任务。遇到短月取月末，之后恢复原日期。恢复旧任务时，已生成的下一次记录仍保留。
- **排序和恢复** 开启自动排序后，高优先级在前，同级按截止时间从早到晚，无期限排最后。关闭后可手动拖动。误删可撤销或从回收站恢复。
- **导入导出** 菜单可导出明文 JSON，包括任务、历史、子任务和项目颜色，不含回收站和 AI 配置。导入会跳过当前列表和回收站中已有的 ID。
- **更新** 从托盘退出 Ticky，备份 `%LOCALAPPDATA%\Ticky`，再替换程序文件。卸载时先关闭开机启动，退出并删除程序目录，本地数据仍会保留。

</details>

## 隐私

任务明文存放在 `%LOCALAPPDATA%\Ticky\tasks.json`，上一次保存的副本是 `tasks.json.bak`。请勿公开数据目录和个人导出文件。AI 默认仅发送输入内容，选用其他范围时还会发送相应任务。密钥使用 Windows DPAPI 加密，旧备份可能保留加密配置。

## 从源码构建

在上述 Windows 环境下，用 PowerShell 进入仓库根目录。

```powershell
.\scripts\package.ps1
```

脚本在临时目录编译并运行 `--test`，不会连接模型或覆盖个人任务。通过后在 `bin` 生成 ZIP 和 SHA-256 文件，并验证解压内容。仅编译可运行 `.\build.ps1`，请先退出同目录的 Ticky。

[Windows 工作流](.github/workflows/windows.yml) 对主分支推送和合并请求执行构建、自测与打包。维护者推送形如 `v1.3.2` 的正式版本标签后，测试通过才会发布到 GitHub Releases。

[使用说明](使用说明.txt) · [改进清单](ROADMAP.md) · [反馈问题](https://github.com/YanQcn/Ticky/issues) · [MIT 许可证](LICENSE)
