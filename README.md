# Ticky · 轻记

Windows 桌面待办工具，使用 C# 与 WPF。任务保存在本机，无需账号。AI 功能可选。

![卡片模式示例](preview0.png) ![极简模式示例](preview1.png)

## 从源码运行

在安装 .NET Framework 4.8 的 64 位 Windows 上，使用 PowerShell 进入项目目录。

```powershell
.\build.ps1
.\Ticky.exe
```

在底部输入内容按回车，也可以用 Alt + Q 呼出快速添加。试试输入「!! 明天下午3点 #工作 核对接口」。单击圆圈完成，双击标题编辑。拖动右下角缩放。更多操作见[使用说明](使用说明.txt)。

## 数据和隐私

任务正文以明文存储在本机 %LOCALAPPDATA%\Ticky 下。请勿公开该目录或包含个人任务的截图。AI 请求仅在手动发送时调用配置的服务，默认仅发送输入内容。选择任务范围后会一并发送对应记录，请仅配置可信接口。密钥用 Windows DPAPI 加密，历史备份仍可能含加密配置。

## 自测

在独立的构建目录运行以下命令。测试使用临时数据，会在当前目录重写示例图及 test.log。通过时日志首行为 PASS，测试不请求外部模型。

```powershell
Start-Process .\Ticky.exe -ArgumentList '--test' -Wait
Get-Content test.log
```

[改进清单](ROADMAP.md) · [MIT 许可证](LICENSE)
