# Build Vocaluxe - HowTo (Linux)

Linux is not officially supported yet, but Vocaluxe builds and runs on Linux (x64).
The CI builds the Linux version and runs the tests. It does not create a Linux package.

## Requirements

For the build:

* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) with the ASP.NET Core targeting pack
* [Node.js (LTS)](https://nodejs.org) with npm. The build of `VocaluxeWeb` also builds the WebApp.
* gcc, g++, make, pkg-config and git

For the game:

* .NET 10 runtime and ASP.NET Core 10 runtime. A newer .NET runtime alone does not start Vocaluxe.
* FFmpeg 8 (libavformat 62, libavcodec 62, libavutil 60, libswscale 9, libswresample 6)
* PortAudio. Vocaluxe needs it for the microphones.
* GStreamer 1.0 with the base and good plugins, for the default playback. Add gst-libav for AAC (`.m4a`).
  `make` builds the glue library for gstreamer-sharp only if it finds the GStreamer development files.
  Without GStreamer, set `PlayBackLib` to `PortAudio` in `Config.xml`.
* hidapi (`libhidapi-libusb`), optional, only for Wii remotes
* OpenAL, optional, only for the OpenAL playback

Example for Arch Linux (the packages include the development files):

```bash
sudo pacman -S --needed base-devel git dotnet-sdk aspnet-runtime aspnet-targeting-pack nodejs npm \
    ffmpeg portaudio gstreamer gst-plugins-base gst-plugins-good gst-libav hidapi openal
```

## Build and start

```bash
make
Output/Vocaluxe
```

`make` builds `PitchTracker`, the GStreamer glue library, Vocaluxe and the party modes in the configuration
`ReleaseLinux` (platform `x64`) into the `Output` folder. `make clean` removes the build results, except the build
results of the party modes. You can start `Output/Vocaluxe` from any folder.

## Install

`make install` copies the `Output` folder to `/usr/share/vocaluxe`.
`make install_icon` adds the menu entry `Vocaluxe.desktop` to `/usr/share/applications`.
Set `INSTALLPATH`, `ICONPATH` or `DESTDIR` to use other folders.

## Notes

* Vocaluxe stores the configuration, profiles, highscores and logs in `~/.config/Vocaluxe`.
  Put your songs into its `Songs` folder, or add song folders in the options.
* The web server for the WebApp is off by default. Set it to "On" in the server options and start Vocaluxe again.
  Then phones in the local network can connect to it. The default port is 3000. If your system has a firewall, open
  this port.
* Webcams are not available on Linux yet.
