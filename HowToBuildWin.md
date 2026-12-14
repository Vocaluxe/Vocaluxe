# Build Vocaluxe - HowTo (Windows)

## Requirements

* [Visual Studio 2026](https://visualstudio.microsoft.com/downloads/) with the workloads `.NET desktop development` and `Desktop development with C++`
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* [Node.js (LTS)](https://nodejs.org). It is needed to build the WebApp (folder `WebApp`), which is built automatically together with the project `VocaluxeWeb`. Restart Visual Studio after installing it.

## Clone the repository

The main branch of Vocaluxe is `develop`. Use the URL of the [Vocaluxe repository](https://github.com/Vocaluxe/Vocaluxe) or of your fork:
`https://github.com/Vocaluxe/Vocaluxe.git`

**Method A: Visual Studio**
* Start Visual Studio and click `Clone a repository` (or `Git` -> `Clone Repository...`)
* Enter the URL and a target folder, then click `Clone`

**Method B: Command line**
* Make sure [git](https://git-scm.com/) is installed
* Open a command line in the folder where git should create the Vocaluxe folder and run:
  ```
  git clone https://github.com/Vocaluxe/Vocaluxe.git
  ```

## Build

* Open the file `Vocaluxe.sln` with Visual Studio
* Select the configuration `ReleaseWin` and the platform `x64` (`x86` is only needed for 32-bit Windows)
* Build the projects with `Build` -> `Build Solution` or `Ctrl`+`Shift`+`B`.
  The first build downloads FFmpeg, GStreamer and PortAudio.
* Your build is in the folder `[PathToYourFolder]\Vocaluxe\Output`
* Run `Vocaluxe.exe` or copy the whole folder to a location of your choice

## Theme videos

The background and intro videos of the theme "Vocaluxe 2024" are not in the repository. Download
[vocaluxe.themes.vocaluxe-2024.video-part1.zip](https://github.com/Vocaluxe/VocaluxeDependencies/raw/master/zips/themes/vocaluxe.themes.vocaluxe-2024.video-part1.zip)
and extract it into the folder `Output`. Without them Vocaluxe runs, but without these videos.

## Build the installer
To create the Windows setup (Inno Setup) run `Installer\build-installer.ps1`. It also downloads the theme videos.
See [Installer/README.md](Installer/README.md) for the requirements and details.
