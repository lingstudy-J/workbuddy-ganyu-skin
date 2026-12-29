# WorkBuddy 甘雨皮肤

**简体中文** | [English](#english) | [下载 CloudNap.exe](https://github.com/lingstudy-J/workbuddy-ganyu-skin/releases/latest/download/CloudNap.exe) | [MIT](LICENSE)

**CloudNap · 绵云** 给 Windows 版 **WorkBuddy AI** 换上一整套「甘雨 · 绵云」外观的小工具：一张壁纸通铺整个窗口，左侧栏、会话区、输入框、气泡和代码块统一成淡紫奶蓝配色，支持午后 / 星夜 / 跟随系统，并可在标题栏里实时调节浓度、模糊和位置。

![日间效果](docs/preview-day.png)

## 效果展示

| 星夜模式 | 「绵云」调节面板 |
| --- | --- |
| ![星夜效果](docs/preview-night.png) | ![调节面板](docs/preview-panel.png) |

> 预览图是按真实样式还原的界面示意图，图中的会话、分组名称均为占位示例，不代表任何真实内容；示意图以「对话浓度 100%」为例，默认值为 35%，可在 0–100% 之间自由调节。

## 特性

- **通铺壁纸**：整窗只铺一张壁纸，左侧栏与会话区连成整体，不会在栏与栏之间断开。
- **完整配色**：标题栏、左侧栏、消息气泡、输入框、模型选择、代码块、滚动条等统一使用皮肤色板。
- **三种外观**：午后（日间）、星夜（夜间）、跟随系统，随时切换。
- **可调参数**：壁纸浓度、对话浓度、背景模糊、左右位置、上下位置、飘动花瓣。
- **自定义壁纸**：内置壁纸开箱即用，也可选择本机 PNG / JPG（不超过 12 MB、2500 万像素），一键回到原图。
- **两种挂载方式**
  - **实时模式**：通过本机调试端口把样式注入 WorkBuddy 主窗口，即调即见，不改官方主题缓存，退出即撤销实时样式。
  - **官方直启**：把皮肤写进 WorkBuddy 的「同心圆」主题缓存并自动切换过去，之后直接打开 WorkBuddy 就是绵云皮肤，无需常驻本工具；支持一键还原。
- **安全写入**：写入前核对原版文件摘要，原子替换并保留备份，遇到被改动或链接路径会停止覆盖；不修改官方安装包。

## 检查更新与自动更新

从 v1.1.0 起，点击主窗口底部的 **检查更新** 即可下载正式版并重启绵云。勾选 **启动绵云时自动更新** 后，每次启动绵云会检查并自动安装新版。该选项默认关闭。实时模式下请先停止实时模式。

- v1.0.0 用户需先手动下载一次新版。仅打开 WorkBuddy 不会启动更新检查。使用官方直启的用户更新后需重新保存皮肤，才能刷新已写入的样式。
- 请将程序放在可写目录。更新会核对 GitHub Release 的文件大小、SHA-256 和程序集版本，在同目录保留旧版 `.bak`。如需回退，退出绵云后可将备份改名为 `CloudNap.exe`，并关闭自动更新。
- 发布时将 `Updates.cs` 的程序集版本与正式标签对应，例如 `1.1.0.0` 对应 `v1.1.0`，附件固定命名为 `CloudNap.exe`。

## 使用方法

### 运行环境

- Windows 10 / 11 x64
- WorkBuddy AI Windows 桌面版（适配版本 5.13.4）
- .NET Framework 4.8（Windows 自带，运行 `CloudNap.exe` 无需额外安装）

> 绵云将设置和自定义壁纸路径保存在 `%LOCALAPPDATA%\CloudNap\appearance.json`。停止实时模式后，本机调试端口会保留到 WorkBuddy 完全退出。请仅在可信设备上使用。

### 实时模式（推荐日常使用）

1. 双击 `CloudNap.exe` 打开主窗口。
2. 点击 **开启实时模式**：
   - 若 WorkBuddy 没有运行：工具会用本机调试参数（仅监听 `127.0.0.1`）启动它并自动挂载皮肤。
   - 若 WorkBuddy 正以普通方式运行：请先从系统托盘完全退出 WorkBuddy 再重试（工具不会强制关闭你的任务）。
3. 皮肤生效后，点击 WorkBuddy 标题栏上的 **绵云** 打开调节面板，拖动滑块即时生效；面板里还可以切换日 / 夜、选择或还原壁纸。
4. 点击主窗口右上角 **×** 会收起到托盘，绵云继续运行。左键点击托盘图标恢复窗口，右键选择 **退出并撤销实时样式** 才会退出。

### 官方直启（不想常驻后台时）

1. 从系统托盘 **完全退出** WorkBuddy。
2. 打开 `CloudNap.exe`，调好参数，点击 **保存为官方直启** 并确认。
   - 保存和还原会通过本机调试端口临时启动并退出 WorkBuddy，同步渲染端主题包和桌面样式。直启壁纸限 10 MB。工具会备份原版「同心圆」皮肤，写入绵云皮肤，并把 WorkBuddy 当前主题切换为「同心圆」（原主题选择会被记录下来）。
3. 直接打开 WorkBuddy 即为绵云皮肤，之后无需启动本工具。
4. 想恢复时打开 `CloudNap.exe` 点击 **还原同心圆**，原版皮肤与之前的主题选择会一并恢复。

> 官方应用升级或清理主题缓存后，直启皮肤可能失效，请先在外观中重新应用同心圆，再保存。若官方主题包改变，需要等待适配。

### 参数说明

| 参数 | 范围 | 默认 | 说明 |
| --- | --- | --- | --- |
| 外观模式 | 午后 / 星夜 / 跟随系统 | 午后 | 日间浅色、夜间深色，或跟随系统明暗 |
| 壁纸浓度 | 0–100% | 100% | 壁纸整体不透明度，越低越淡 |
| 对话浓度 | 0–100% | 35% | 与壁纸浓度相乘，同时作用于会话区和左侧栏。两项均为 100% 时显示原图亮度（午后模式） |
| 背景模糊 | 0–18 px | 0 px | 壁纸的模糊强度 |
| 左右位置 | 0–100% | 50% | 壁纸的水平焦点 |
| 上下位置 | 0–100% | 50% | 壁纸的垂直焦点 |
| 飘动花瓣 | 开 / 关 | 开 | 主栏、会话区与首页缓缓飘落的小花瓣；系统开启「减少动态效果」时改为静止显示 |

## 工作原理

- **实时模式**：工具只连接 `127.0.0.1` 上的本机调试端口，确认目标是官方安装目录下的主窗口后，把 `cloud.css` 与当前参数构造成样式表注入 `document.adoptedStyleSheets` 末尾（因此能盖过官方皮肤自身的样式），并定时确认顺序不被挤掉；停止时从页面移除，不留下任何修改。
- **官方直启**：同步渲染端主题 ZIP，并把渲染后的样式写入 WorkBuddy 外观缓存中「同心圆」的 `skin.v2.css`（文件头带内容摘要，便于校验、备份与还原），同时修改用户偏好中的主题选择并记录原值。
- **为什么直启占用「同心圆」而不是「浅色」**：WorkBuddy 的浅色 / 深色 / 跟随系统属于内置主题，样式编译在应用包内且启用了完整性校验，不存在可写入的皮肤缓存文件；只有目录中的个性皮肤才从本地 `skin.v2.css` 加载。因此直启占用可本地缓存的「同心圆」并自动切换，效果就是启动即皮肤。若账号云端记录的主题是「浅色」，启动时可能被云端记录拉回，手动在「设置 → 外观」选择一次「同心圆」即可同步到云端，之后一直生效。

## 项目结构

| 文件 | 说明 |
| --- | --- |
| `CloudNap.exe` | 从 [Releases](https://github.com/lingstudy-J/workbuddy-ganyu-skin/releases) 下载或自行编译 |
| `Window.cs` | 主窗口：参数滑块、模式按钮、托盘、实时模式与直启流程 |
| `Live.cs` | 实时模式：定位 WorkBuddy 主窗口、本机调试连接、应用与撤销样式 |
| `Skin.cs` | 偏好读写、皮肤渲染、直启缓存写入 / 还原、主题切换与恢复 |
| `panel.js` | 实时模式下注入的标题栏「绵云」面板 |
| `cloud.css` | 皮肤样式：色板变量、通铺壁纸、侧栏 / 会话区 / 输入框 / 气泡 |
| `cloudnap.png` | 内置壁纸（同时作为 exe 内嵌资源） |
| `cloud.ico` | 程序图标 |
| `build.cmd` | 编译脚本（调用 .NET Framework 的 `csc.exe`，内嵌上述资源） |
| `docs/` | 预览示意图 |

## 构建

```bat
build.cmd
```

脚本使用 `%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` 编译 `Skin.cs`、`Live.cs`、`Window.cs`、`Updates.cs`，并把 `cloud.css`、`panel.js`、`cloudnap.png` 作为嵌入资源打包进 `CloudNap.exe`。修改样式或面板脚本后重新执行即可。

## 说明与限制

- 皮肤依赖 WorkBuddy 的页面结构与主题缓存机制，官方大版本更新后选择器或缓存格式可能变化，届时需要适配；可先用实时模式确认，再重新保存直启。
- 实时模式仅在 WorkBuddy 由本工具以本机调试参数启动（或已处于该状态）时可用，普通启动的实例不会被强制重启。
- 本工具只用于个人外观定制；WorkBuddy AI 及「同心圆」等主题归其权利人所有，内置壁纸仅作演示使用。

---

## English

[Download CloudNap.exe for Windows x64](https://github.com/lingstudy-J/workbuddy-ganyu-skin/releases/latest/download/CloudNap.exe)

CloudNap saves preferences and the custom wallpaper path in `%LOCALAPPDATA%\CloudNap\appearance.json`. The local debugging port remains open until WorkBuddy exits completely. Use live mode only on a trusted device.

[简体中文](#workbuddy-甘雨皮肤) | **English**

A small Windows utility that dresses **WorkBuddy AI** in a complete "Ganyu · Cloudnap" look: one wallpaper spans the whole window, while the sidebar, conversation area, composer, bubbles and code blocks share a soft lavender-and-cream palette. It supports Afternoon (light), Starry Night (dark) and Follow System modes, with live sliders for intensity, blur and position.

![Day preview](docs/preview-day.png)

### Preview

| Starry Night | Cloudnap panel |
| --- | --- |
| ![Night preview](docs/preview-night.png) | ![Control panel](docs/preview-panel.png) |

> The previews are illustrative mockups rendered from the real stylesheet; all conversation and group names are placeholders. The mockups show conversation intensity at 100%; the default is 35% and it can be set anywhere from 0% to 100%.

### Features

- **Full-bleed wallpaper**: a single wallpaper covers the entire window and continues seamlessly from the sidebar into the conversation area.
- **Complete palette**: title bar, sidebar, message bubbles, composer, model picker, code blocks and scrollbars all use the skin palette.
- **Three appearances**: Afternoon (light), Starry Night (dark), Follow System.
- **Tunable parameters**: wallpaper opacity, conversation intensity, background blur, horizontal / vertical position, drifting petals.
- **Custom wallpaper**: ships with a built-in wallpaper; you can also pick a local PNG / JPG (up to 12 MB, 25 megapixels) or reset to the original.
- **Two ways to apply**
  - **Live mode**: injects styles into the WorkBuddy main window over a loopback debugging port. Instant feedback, leaves the theme cache unchanged and removes live styles on exit.
  - **Official direct launch**: writes the skin into WorkBuddy's cached "Unity" (同心圆) theme and switches WorkBuddy to it, so opening WorkBuddy directly shows the skin without keeping this tool running. One-click restore.
- **Safe writes**: verifies the stock file digest first, replaces atomically with a backup, refuses modified or linked paths, and never touches the official installation package.

### Updates

Starting with v1.1.0, stop live mode and click **检查更新** to check for stable releases. Enable **启动绵云时自动更新** to install updates on CloudNap startup. This is off by default. Users on v1.0.0 need one manual download. Direct launch users need to reopen CloudNap and save the skin again to refresh the cached styles.

Use a writable folder. CloudNap checks the release size, SHA-256 and assembly version and keeps the previous executable as a `.bak` file beside the app.

### Usage

#### Requirements

- Windows 10 / 11 x64
- WorkBuddy AI desktop (target version 5.13.4)
- .NET Framework 4.8 (bundled with Windows; nothing else to install to run `CloudNap.exe`)

#### Live mode (recommended)

1. Run `CloudNap.exe`.
2. Click **开启实时模式** (Start live mode):
   - If WorkBuddy is not running, it is launched with local debugging flags (bound to `127.0.0.1` only) and the skin is applied automatically.
   - If WorkBuddy is already running normally, exit it completely from the system tray first; the tool never force-closes your tasks.
3. Click **绵云** in the WorkBuddy title bar to open the panel. Sliders apply instantly; you can also switch light/dark, pick a wallpaper or reset it.
4. Click **×** to hide CloudNap in the system tray. Left-click the tray icon to restore the window. To quit, right-click the icon and select **Exit and remove live styles**.

#### Official direct launch

1. Exit WorkBuddy completely from the system tray.
2. Open `CloudNap.exe`, tune the parameters, then click **保存为官方直启** (Save for direct launch) and confirm. Saving and restoring temporarily start WorkBuddy with loopback debugging to sync its cached theme ZIP. Exit WorkBuddy from the tray if prompted. Wallpapers are limited to 10 MB in this mode. The original "Unity" theme is backed up, the Cloudnap skin is written, and WorkBuddy's selected theme is switched to "Unity" (the previous selection is recorded).
3. Open WorkBuddy normally — the skin is already there, no need to start this tool again.
4. Click **还原同心圆** (Restore Unity) to bring back the original theme file and the previous theme selection.

> After a WorkBuddy upgrade or theme-cache cleanup, the direct-launch skin may stop applying; just save it again.

#### Parameters

| Parameter | Range | Default | Description |
| --- | --- | --- | --- |
| Appearance | Afternoon / Starry Night / Follow System | Afternoon | Light, dark, or follow the OS |
| Wallpaper opacity | 0–100% | 100% | Overall wallpaper opacity |
| Conversation intensity | 0–100% | 35% | Multiplies wallpaper opacity across the conversation and sidebar. Set both to 100% for full opacity. |
| Background blur | 0–18 px | 0 px | Blur applied to the wallpaper |
| Horizontal position | 0–100% | 50% | Wallpaper focal point, horizontal |
| Vertical position | 0–100% | 50% | Wallpaper focal point, vertical |
| Drifting petals | On / Off | On | Small petals slowly falling across the main column, conversation area and home view (shown static when reduced motion is preferred) |

### How it works

- **Live mode** connects only to the loopback debugging port, confirms the target is the main window of the official installation, then injects `cloud.css` and the current parameters as constructed stylesheets appended to the end of `document.adoptedStyleSheets` (so they win over the official skin's own sheet) and keeps them last. Stopping removes them cleanly.
- **Official direct launch** syncs the cached theme ZIP and writes the rendered style into the cached "Unity" theme's `skin.v2.css` (the header carries a content digest for verification, backup and restore) and updates the saved theme selection in the user preferences, recording the previous values.
- **Why "Unity" instead of the built-in Light theme**: WorkBuddy's Light / Dark / Follow System are built-in themes whose styles are compiled into the application package with integrity validation enabled — there is no skin cache file to write. Only catalog skins load a local `skin.v2.css`. Direct launch therefore occupies "Unity" and switches to it, which gives the same result: the skin is there on startup. If your account has "Light" recorded in the cloud, WorkBuddy may pull it back on launch; pick "Unity" once under Settings → Appearance and the choice syncs to the cloud from then on.

### Project layout

| File | Description |
| --- | --- |
| `CloudNap.exe` | Compiled binary, ready to run |
| `Window.cs` | Main window: sliders, mode buttons, tray, live / direct-launch flows |
| `Live.cs` | Live mode: locates the WorkBuddy main window, debugging connection, apply / remove |
| `Skin.cs` | Preferences, skin rendering, direct-launch cache write / restore, theme switch and restore |
| `panel.js` | The "Cloudnap" title-bar panel injected in live mode |
| `cloud.css` | Skin stylesheet: palette variables, full-bleed wallpaper, sidebar, conversation, composer, bubbles |
| `cloudnap.png` | Built-in wallpaper (also embedded in the exe) |
| `cloud.ico` | Application icon |
| `build.cmd` | Build script (uses the .NET Framework `csc.exe` and embeds the resources above) |
| `docs/` | Preview images |

### Build

```bat
build.cmd
```

The script compiles `Skin.cs`, `Live.cs`, `Window.cs` and `Updates.cs` with `%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` and embeds `cloud.css`, `panel.js` and `cloudnap.png` as resources. Re-run it after changing the stylesheet or the panel script.

### Notes

- The skin relies on WorkBuddy's DOM structure and theme-cache format; a major official update may require adjustments. Use live mode to verify, then save for direct launch again.
- Live mode only works when WorkBuddy was started with local debugging flags by this tool (or is already in that state); normally launched instances are never force-restarted.
- For personal appearance customization only. WorkBuddy AI and themes such as "Unity" belong to their respective owners; the bundled wallpaper is for demonstration.

## 开源许可 / License

代码采用 [MIT License](LICENSE)。内置壁纸、预览图中的第三方美术素材和商标归各自权利人所有，MIT 许可不涵盖这些内容。

Source code is licensed under the [MIT License](LICENSE). The bundled wallpaper, third-party artwork in previews and trademarks remain the property of their respective owners and are excluded from the code license.
