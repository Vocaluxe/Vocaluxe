# Build Vocaluxe - HowTo (Linux)

Linux is not officially supported yet, but Vocaluxe builds and runs on Linux (x64).
The CI builds the Linux version and runs the tests, but does not publish it. The CI also builds the Flatpak (see
[Flatpak](#flatpak)) and publishes it with the Windows builds.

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

## Flatpak

The folder `Flatpak` contains a Flatpak manifest for the app ID `org.vocaluxe.Vocaluxe`.
The runtime `org.freedesktop.Platform` supplies FFmpeg, GStreamer, hidapi and OpenAL.
The Flatpak bundles the .NET runtime and PortAudio (with the PulseAudio host API).
The build does not use the network. `Flatpak/nuget-sources.json` lists the NuGet packages, and
`Flatpak/npm-sources.json` lists the npm packages of the WebApp. `Flatpak/update-sources.sh` writes both lists from the
project files. `Flatpak/build.sh` and the CI run it before each build, so git ignores the lists.
The build also writes the release of the metainfo (version and date) from git. The release notes are only on GitHub.

### Build with podman

You need only podman. `Flatpak/build.sh` builds in the Flathub CI image, the same image as the CI uses:

```bash
Flatpak/build.sh
flatpak install --user Flatpak/build/org.vocaluxe.Vocaluxe.flatpak
flatpak run org.vocaluxe.Vocaluxe
```

The first build downloads the image. The podman volume `vocaluxe-flatpak` keeps the SDK and its extensions for the next
builds. The image and the volume need approximately 10 GB of disk space. `podman volume rm vocaluxe-flatpak` removes the
volume.

### Build with flatpak-builder

`Flatpak/update-sources.sh` needs a git checkout, network access, git and python3. It installs the SDK and the .NET
extension of the manifest if they are missing:

```bash
Flatpak/update-sources.sh
flatpak-builder --user --install --install-deps-from=flathub --force-clean Flatpak/build/app Flatpak/org.vocaluxe.Vocaluxe.yml
flatpak run org.vocaluxe.Vocaluxe
```

### Maintenance

* `Flatpak/build.sh lint` checks the manifest and the last build with the rules of Flathub.

### Nightly, beta and stable

* The release "Nightly" has the Flatpak of `develop`, with the Flatpak branch `nightly`. The release of a tag has the
  Flatpak of that tag, with the Flatpak branch `stable`. If the tag contains alpha, beta or rc, the Flatpak branch is
  `beta`.
* You can install the branches side by side. `flatpak run org.vocaluxe.Vocaluxe//nightly` starts the nightly version.
  `flatpak make-current --user org.vocaluxe.Vocaluxe stable` selects the version that the application menu starts.
  All versions use the same data folder.
* A bundle does not update itself. To update, download the new file and install it with
  `flatpak install --user --reinstall <file>`.

### Notes for the Flatpak

* The data folder is `~/.var/app/org.vocaluxe.Vocaluxe/config/Vocaluxe`.
* The Flatpak can read songs in `~/Music`. To give access to a different song folder, use for example
  `flatpak override --user --filesystem=/path/to/songs:ro org.vocaluxe.Vocaluxe`.
* Vocaluxe uses hidapi for Wii remotes. hidapi needs access to the USB devices:
  `flatpak override --user --device=all org.vocaluxe.Vocaluxe`.
* The Flatpak has network access only for the web server. If you do not use the WebApp, you can remove the network
  access: `flatpak override --user --unshare=network org.vocaluxe.Vocaluxe`.

## Notes

* Vocaluxe stores the configuration, profiles, highscores and logs in `~/.config/Vocaluxe`.
  Put your songs into its `Songs` folder, or add song folders in the options.
* The web server for the WebApp is off by default. Set it to "On" in the server options and start Vocaluxe again.
  Then phones in the local network can connect to it. The default port is 3000. If your system has a firewall, open
  this port.
* Webcams are not available on Linux yet.
