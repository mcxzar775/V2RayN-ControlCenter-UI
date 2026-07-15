# GlobalHotKeys 编译依赖修复

## 问题原因

`v2rayN.Desktop.csproj` 引用了：

`v2rayN/GlobalHotKeys/src/GlobalHotKeys/GlobalHotKeys.csproj`

原始 v2rayN 仓库通过 Git submodule 保存该依赖。直接下载或上传 GitHub 源码 ZIP 时，submodule 的实际文件不会自动包含，因此 GitHub Actions 会出现：

- `GlobalHotKeys.csproj does not exist`
- `CS0246: GlobalHotKeys could not be found`
- `CS0246: HotKey could not be found`

## 本修复包内容

已将官方 `2dust/GlobalHotKeys` 所需源码直接放入：

`v2rayN/GlobalHotKeys/src/GlobalHotKeys/`

不需要修改 `v2rayN.Desktop.csproj`，原有 ProjectReference 可以正常解析。

## 使用方法

将修复包解压到仓库根目录并覆盖，然后把新增的 `v2rayN/GlobalHotKeys` 目录提交到 GitHub，再重新运行：

`release Windows desktop (Avalonia UI)`

建议使用 x64 架构。
