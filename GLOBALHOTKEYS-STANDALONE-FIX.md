# GlobalHotKeys standalone build fix

This source package no longer depends on the `v2rayN/GlobalHotKeys` Git submodule.

Changes:

- Removed `..\GlobalHotKeys\src\GlobalHotKeys\GlobalHotKeys.csproj` from `v2rayN.Desktop.csproj`.
- Vendored the required source files into `v2rayN/v2rayN.Desktop/GlobalHotKeys/`.
- Removed `.gitmodules` and the old submodule directory.

Required files in GitHub:

```
v2rayN/v2rayN.Desktop/GlobalHotKeys/HotKey.cs
v2rayN/v2rayN.Desktop/GlobalHotKeys/HotKeyManager.cs
v2rayN/v2rayN.Desktop/GlobalHotKeys/IRegistration.cs
v2rayN/v2rayN.Desktop/GlobalHotKeys/NativeFunctions.cs
v2rayN/v2rayN.Desktop/GlobalHotKeys/NativeTypes.cs
```

The GitHub Actions log should no longer show:

```
Skipping project ... GlobalHotKeys.csproj because it was not found
```
