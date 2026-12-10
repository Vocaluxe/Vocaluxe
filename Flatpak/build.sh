#!/bin/sh
# Builds the Flatpak with podman in the Flathub CI image. The host needs only podman, not flatpak-builder.
#
#   Flatpak/build.sh           builds Flatpak/build/org.vocaluxe.Vocaluxe.flatpak
#   Flatpak/build.sh sources   updates Flatpak/nuget-sources.json and Flatpak/npm-sources.json (see update-sources.sh)
#   Flatpak/build.sh lint      checks the manifest and the last build with flatpak-builder-lint (Flathub rules)
#
# Install and start the build:
#   flatpak install --user Flatpak/build/org.vocaluxe.Vocaluxe.flatpak
#   flatpak run org.vocaluxe.Vocaluxe
#
# The podman volume "vocaluxe-flatpak" keeps the SDK and its extensions between the builds.
# Remove it with "podman volume rm vocaluxe-flatpak".
set -eu

IMAGE=ghcr.io/flathub-infra/flatpak-github-actions:freedesktop-26.08
VOLUME=vocaluxe-flatpak
APP_ID=org.vocaluxe.Vocaluxe
ROOT=$(cd "$(dirname "$0")/.." && pwd)

case "${1:-build}" in
build)
    # These are the options of flathub-build (the build of Flathub). Then "lint" checks the same things as Flathub.
    # The option --sandbox is not possible, because the source folder is outside the folder of the manifest.
    script='
        flatpak-builder --disable-rofiles-fuse --force-clean --install-deps-from=flathub \
            --mirror-screenshots-url=https://dl.flathub.org/media --compose-url-policy=full \
            --state-dir=Flatpak/build/state --repo=Flatpak/build/repo Flatpak/build/app Flatpak/'$APP_ID'.yml
        flatpak build-bundle --runtime-repo=https://dl.flathub.org/repo/flathub.flatpakrepo \
            Flatpak/build/repo Flatpak/build/'$APP_ID'.flatpak '$APP_ID'
        echo "Created Flatpak/build/'$APP_ID'.flatpak"'
    ;;
sources)
    script='
        flatpak install -y --noninteractive --or-update flathub org.freedesktop.Sdk//26.08 \
            org.freedesktop.Sdk.Extension.dotnet10//26.08
        Flatpak/update-sources.sh'
    ;;
lint)
    script='
        status=0
        echo "Manifest:"; flatpak-builder-lint manifest Flatpak/'$APP_ID'.yml || status=1
        echo "Repo:"; flatpak-builder-lint repo Flatpak/build/repo || status=1
        exit $status'
    ;;
*)
    echo "Usage: $0 [build|sources|lint]" >&2
    exit 2
    ;;
esac

mkdir -p "$ROOT/Flatpak/build"
# --privileged: flatpak-builder needs namespaces for its sandbox (bubblewrap).
# --network=host: in a container, podman with --privileged cannot create its own network.
exec podman run --rm --privileged --network=host --security-opt label=disable \
    -v "$VOLUME:/var/lib/flatpak" -v "$ROOT:/src" -w /src "$IMAGE" sh -euc "$script"
