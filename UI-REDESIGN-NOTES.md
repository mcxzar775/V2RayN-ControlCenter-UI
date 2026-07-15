# v2rayN Control Center UI 改版说明

本分支基于用户提供的 v2rayN 7.23.4 源码进行界面重排，保留原有 GPL-3.0 许可及原项目全部核心功能。

## 已完成

- Windows WPF 主界面重新设计
- Avalonia 跨平台主界面同步重新设计
- 左侧功能导航：节点、订阅、网络设置、工具、帮助、核心重载与退出
- 顶部快捷操作：粘贴导入、更新订阅、重载核心、版本更新、主题切换
- 节点列表、运行日志、代理组、活动连接三套原布局模式全部保留
- 原有 VMess、VLESS、Shadowsocks、Trojan、Hysteria2、WireGuard、SOCKS、HTTP、TUIC、AnyTLS、NaiveProxy、自定义配置、策略组和代理链入口全部保留
- 订阅分组、更新订阅、代理更新、路由、DNS、完整配置模板、热键、TUN/系统代理状态、区域预设、备份恢复等原功能保持原命令与原业务逻辑

## 新增 IP 检测面板

主界面新增以下实时信息：

- 直连公网 IP
- 直连国家/地区
- 直连访问延迟
- 本地 SOCKS 代理出口 IP
- 代理出口国家/地区
- 代理访问延迟
- 直连与代理出口是否发生变化
- 代理不可用、出口未变化、代理已生效等状态提示
- 手动重新检测
- 程序启动后自动检测
- 核心重载成功后自动重新检测

IP 检测复用 v2rayN 原有设置中的 `IPAPIUrl` 与测速 URL，不额外写死新的第三方接口。代理检测通过当前配置的本地 SOCKS 入站端口执行。

## 主要修改文件

- `v2rayN/ServiceLib/ViewModels/IpCheckViewModel.cs`
- `v2rayN/ServiceLib/ViewModels/MainWindowViewModel.cs`
- `v2rayN/v2rayN/Views/MainWindow.xaml`
- `v2rayN/v2rayN/Views/MainWindow.xaml.cs`
- `v2rayN/v2rayN.Desktop/Views/MainWindow.axaml`
- `v2rayN/v2rayN.Desktop/Views/MainWindow.axaml.cs`

## Windows 编译

项目目标框架为 .NET 10。可直接使用仓库现有 GitHub Actions：

- `.github/workflows/build-windows.yml`
- `.github/workflows/build-windows-desktop.yml`
- `.github/workflows/build-all.yml`

本地编译示例：

```powershell
cd v2rayN
dotnet restore v2rayN.sln
dotnet build v2rayN/v2rayN.csproj -c Release
```

跨平台 Avalonia 编译示例：

```bash
cd v2rayN
dotnet restore v2rayN.sln
dotnet build v2rayN.Desktop/v2rayN.Desktop.csproj -c Release
```

## 说明

当前改版主要重构主窗口信息架构与 IP 检测模块，底层节点处理、核心启动、订阅解析、路由、DNS、测速、配置存储等业务代码未替换，从而最大限度降低功能回归风险。

## GlobalHotKeys 编译依赖修复

已补齐 `v2rayN/GlobalHotKeys/src/GlobalHotKeys/` 官方源码，修复 GitHub 上传源码 ZIP 后子模块内容缺失导致的 `CS0246` 和 `MSB9008` 编译错误。
