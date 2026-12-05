<div align="center">

  # XSOverlay Font Changer
  ### Change the [XSOverlay](https://store.steampowered.com/app/1173510/XSOverlay/) font to your own lovely one
  <img width="1440" height="720" alt="Gemini_Generated_Image_rbhst1rbhst1rbhs" src="https://github.com/user-attachments/assets/ee9e058b-963e-4ce1-9ca0-5d590a97448e" />
  
</div>

## 🛠️ Features
- Using a Windows pre-installed font
- Change font setting in the XSOverlay settings menu
- Support changing at runtime
- Support Keyboard font patching
- Support WebView overlay CSS (Wrist, Setting, Notification) font patching
- Compatible with [xsoverlay-keyboard-osc](https://github.com/nyakowint/xsoverlay-keyboard-osc) custom input canvas

## 🖥️ Screenshot
<img src="./img/screenshot_1.jpeg" width="800"> <img src="./img/screenshot_2.jpeg" width="400"> <img src="./img/screenshot_3.jpeg" width="400">

## ⛏️ Installation
1. Download the plugin ZIP from [Releases](https://github.com/chaixshot/xsoverlay-font-changer/releases/latest)
2. Extract the ZIP and drop the files and folders inside ``xsoverlay-font-changer`` to ``[Steam]/steamapps/common/[XSOverlay]``
3. Launch XSOverlay.
4. Enjoy!
> The release ZIP file contains files from the [BepInEx Installation](https://github.com/BepInEx/BepInEx/wiki/Installation)
> 
## ⚙️ Configuration

This mod injects a custom settings page directly into the XSOverlay UI.

1. Open the XSOverlay **Settings** menu.
2. Click on the **Font Changer** (T icon) tab in the sidebar.
3. Adjust settings in real-time.

## ⛔ Disable
Go to ``[Steam]/steamapps/common/[XSOverlay]/BepInEx/plugins/`` and remove ``xsoverlay_font_changer.dll``

## 🗑️ Uninstall
Go to ``[Steam]/steamapps/common/[XSOverlay]`` and remove ``BepInEx``, ``doorstop_config.ini``, ``winhttp.dll``

## 🔨 Build From Source
1. Download the repo from [GitHub](https://github.com/chaixshot/xsoverlay-font-changer/archive/refs/heads/main.zip)
2. Open ***.sln** via [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/)
3. Download libraries from [BepInEx Installation](https://github.com/BepInEx/BepInEx/wiki/Installation) - **BepInEx_win_x64_*.zip**
4. Change project **Dependency Assenbiles** path to `./BepInEx/core` and `./XSOverlay/XSOverlay_Data/Managed`
5. Build Solution (Ctrl+Shift+B)

## Other Mods
- [Xsoverlay Tweak](https://github.com/chaixshot/xsoverlay-tweak): Quality-of-life XSOverlay improvements, including frame rate override, pointer laser, and issue fixes.
- [Xsoverlay Keyboard OSC](https://github.com/nyakowint/xsoverlay-keyboard-osc): Make XSOverlay a usable chatbox input for VRChat through OSC.

- **[XSOverlay](https://store.steampowered.com/app/1173510/XSOverlay/):** The original application by Xiexe.
- **[Harmony](https://github.com/pardeike/harmony):** A library for patching, replacing and decorating .NET and Mono methods during runtime.