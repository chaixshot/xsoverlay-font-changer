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

<img src="./doc/screenshot_1.jpeg" width="800"> <img src="./doc/screenshot_2.jpeg" width="400"> <img src="./doc/screenshot_3.jpeg" width="400">

## ⛏️ Installation

1. Download the plugin ZIP from [Releases](https://github.com/chaixshot/xsoverlay-font-changer/releases/latest)
2. Extract the ZIP.
3. Run `auto-patch.bat` (or `auto-patch.ps1`), which will automatically find your XSOverlay installation and apply the patch.
   Alternatively, manual installation steps:
   1. The working folder is `Steam\steamapps\common\XSOverlay\Modules\ApplicationCore`.
   2. Change the original `XSOverlay.App.dll` to `XSOverlay.App.Original.dll`; do not delete it.
   3. Drop the `XSOverlay.App.dll` file and `mods` folder into the `XSOverlay\Modules\ApplicationCore` folder.
4. Launch XSOverlay.
5. Enjoy!

## ⚙️ Configuration

This mod injects a custom settings page directly into the XSOverlay UI.

1. Open the XSOverlay **Settings** menu.
2. Click on the **Font Changer** (T icon) tab in the sidebar.
3. Adjust settings in real-time.

## 🔨 Build From Source

1. Download the repo from [GitHub](https://github.com/chaixshot/xsoverlay-font-changer/archive/refs/heads/main.zip)
2. Run **setup.bat** to updating repository submodules
3. Open ***.sln** via [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/)
4. Build Solution (Ctrl+Shift+B)

## Other Mods

- [XSOverlay Tweak](https://github.com/chaixshot/xsoverlay-tweak): Quality-of-life XSOverlay improvements, including frame rate override, pointer laser, and issue fixes.
- [XSOverlay Keyboard OSC](https://github.com/nyakowint/xsoverlay-keyboard-osc): Make XSOverlay a usable chatbox input for VRChat through OSC.

## Credits

- **[XSOverlay](https://store.steampowered.com/app/1173510/XSOverlay/):** The original application by Xiexe.
- **[Harmony](https://github.com/pardeike/harmony):** A library for patching, replacing and decorating .NET and Mono methods during runtime.