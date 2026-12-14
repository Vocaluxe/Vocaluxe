#!/bin/sh
# Builds the Flatpak with podman in the Flathub CI image. The host needs only podman, not flatpak-builder.
#
#   Flatpak/build.sh           writes the package lists and builds Flatpak/build/org.vocaluxe.Vocaluxe.flatpak
#   Flatpak/build.sh sources   writes only the package lists Flatpak/*-sources.json (see update-sources.sh)
#   Flatpak/build.sh lint      checks the manifest and the last build with flatpak-builder-lint (Flathub rules)
#
# Install and start the build:
#   flatpak install --user Flatpak/build/org.vocaluxe.Vocaluxe.flatpak
#   flatpak run org.vocaluxe.Vocaluxe
#
# The podman volume "vocaluxe-flatpak" keeps the SDK and its extensions between the builds.
# Remove it with "podman volume rm vocaluxe-flatpak".
set -eu

VOLUME=vocaluxe-flatpak
APP_ID=org.vocaluxe.Vocaluxe
ROOT=$(cd "$(dirname "$0")/.." && pwd)
# The Flathub CI image for the runtime branch of the manifest (runtime-version)
IMAGE=ghcr.io/flathub-infra/flatpak-github-actions:freedesktop-$(sed -n "s/^runtime-version: *'\([^']*\)'.*/\1/p" \
    "$ROOT/Flatpak/$APP_ID.yml")

# The build has no network. It needs the package lists.
# With rootful podman, /src belongs to another user than root. Without safe.directory, git stops in update-sources.sh.
sources='
    git config --global --add safe.directory /src
    Flatpak/update-sources.sh'

case "${1:-build}" in
build)
    # These are the options of flathub-build (the build of Flathub). Then "lint" checks the same things as Flathub.
    # The option --sandbox is not possible, because the source folder is outside the folder of the manifest.
    script=$sources'
        flatpak-builder --disable-rofiles-fuse --force-clean --install-deps-from=flathub \
            --mirror-screenshots-url=https://dl.flathub.org/media --compose-url-policy=full \
            --state-dir=Flatpak/build/state --repo=Flatpak/build/repo Flatpak/build/app Flatpak/'$APP_ID'.yml
        flatpak build-bundle --runtime-repo=https://dl.flathub.org/repo/flathub.flatpakrepo \
            Flatpak/build/repo Flatpak/build/'$APP_ID'.flatpak '$APP_ID'
        echo "Created Flatpak/build/'$APP_ID'.flatpak"'
    ;;
sources)
    script=$sources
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
