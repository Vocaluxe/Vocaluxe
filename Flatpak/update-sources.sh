#!/bin/sh
# Writes the package lists for the offline build of the Flatpak:
# - Flatpak/nuget-sources.json, the NuGet packages of the projects.
# - Flatpak/npm-sources.json, the npm packages of the WebApp, from WebApp/package-lock.json.
# Flatpak/build.sh and the CI run this script before each build. So the lists always agree with the project files, and
# git ignores them.
#
# Requirements: a git checkout, network access, flatpak, python3 and git. The script installs the SDK and the .NET
# extension of the manifest if they are missing.
#
# The script restores the projects of the Linux build with the .NET SDK of the Flatpak build, in a temporary copy of the
# project files. Then it lists each package with its URL on nuget.org and its SHA-512 checksum.
# The format is the same as the format of flatpak-dotnet-generator (github.com/flatpak/flatpak-builder-tools).
set -eu

ROOT=$(cd "$(dirname "$0")/.." && pwd)
MANIFEST=$ROOT/Flatpak/org.vocaluxe.Vocaluxe.yml

# Only the manifest has the versions: the runtime branch (e.g. 26.08) and the .NET extension (e.g. dotnet10).
SDK_BRANCH=$(sed -n "s/^runtime-version: *'\([^']*\)'.*/\1/p" "$MANIFEST")
DOTNET=$(sed -n 's/^ *- org\.freedesktop\.Sdk\.Extension\.\(dotnet[0-9]*\)$/\1/p' "$MANIFEST")
if [ -z "$SDK_BRANCH" ] || [ -z "$DOTNET" ]; then
    echo "$MANIFEST: runtime-version or the dotnet SDK extension not found." >&2
    exit 1
fi

# Install the SDK and the .NET extension if they are missing. As root (the CI and Flatpak/build.sh), use the system
# installation, like the Flathub CI image. Otherwise use the user installation, like "flatpak-builder --user".
installation=--user
[ "$(id -u)" -ne 0 ] || installation=--system
for ref in org.freedesktop.Sdk//$SDK_BRANCH org.freedesktop.Sdk.Extension.$DOTNET//$SDK_BRANCH; do
    flatpak info "$ref" > /dev/null 2>&1 || flatpak install $installation -y --noninteractive flathub "$ref"
done

WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

# The restore needs only the project files, the props and NuGet.Config. The list goes into a file first, because in a
# pipe a failure of git does not stop the script.
mkdir -p "$WORK/src"
git -C "$ROOT" ls-files --cached --others --exclude-standard -- '*.csproj' '*.props' '*.targets' 'NuGet.Config' \
    > "$WORK/files"
while IFS= read -r file; do
    [ -f "$ROOT/$file" ] || continue
    mkdir -p "$WORK/src/$(dirname "$file")"
    cp "$ROOT/$file" "$WORK/src/$file"
done < "$WORK/files"

flatpak run --env=DOTNET_CLI_TELEMETRY_OPTOUT=true --env=DOTNET_NOLOGO=true --env=DOTNET_SKIP_FIRST_TIME_EXPERIENCE=true \
    --command=sh --runtime=org.freedesktop.Sdk//$SDK_BRANCH --share=network --filesystem="$WORK" \
    org.freedesktop.Sdk.Extension.$DOTNET//$SDK_BRANCH -c '
        set -e
        export PATH="$PATH:/usr/lib/sdk/'$DOTNET'/bin"
        export LD_LIBRARY_PATH="${LD_LIBRARY_PATH:+$LD_LIBRARY_PATH:}/usr/lib/sdk/'$DOTNET'/lib"
        cd "$1"
        # Use the same configuration and platform as the makefile.
        dotnet restore Vocaluxe/Vocaluxe.csproj --packages "$2" -p:Configuration=ReleaseLinux -p:Platform=x64
        for project in PartyModes/*/*.csproj; do
            dotnet restore "$project" --packages "$2" -p:Configuration=ReleaseLinux
        done' sh "$WORK/src" "$WORK/packages"

python3 - "$WORK/packages" "$ROOT/Flatpak/nuget-sources.json" << 'EOF'
import base64
import json
import sys
from pathlib import Path

packages, output = Path(sys.argv[1]), Path(sys.argv[2])
sources = []
# The global packages folder has <id>/<version>/<id>.<version>.nupkg.sha512 (id and version in lowercase).
for checksum in sorted(packages.glob("*/*/*.nupkg.sha512")):
    name, version = checksum.parent.parent.name, checksum.parent.name
    filename = f"{name}.{version}.nupkg"
    sources.append({
        "type": "file",
        "url": f"https://api.nuget.org/v3-flatcontainer/{name}/{version}/{filename}",
        "sha512": base64.b64decode(checksum.read_text()).hex(),
        "dest": "nuget-sources",
        "dest-filename": filename,
    })
if not sources:
    sys.exit("No NuGet packages found. The restore did not work.")
sources.sort(key=lambda source: source["dest-filename"])
output.write_text(json.dumps(sources, indent=4) + "\n")
print(f"{output}: {len(sources)} packages")
EOF

# The npm packages of the WebApp come from WebApp/package-lock.json. The build puts each package into the cache of npm.
# With the checksum from package-lock.json, npm finds the package in the cache and needs no network.
python3 - "$ROOT/WebApp/package-lock.json" "$ROOT/Flatpak/npm-sources.json" << 'EOF'
import base64
import json
import sys
from pathlib import Path

lock, output = Path(sys.argv[1]), Path(sys.argv[2])
# The Flatpak is for Linux x64 with glibc. npm installs only the optional packages for this system, for example only
# one of the native rolldown packages.
system = {"os": "linux", "cpu": "x64", "libc": "glibc"}


def for_this_system(package):
    for key, value in system.items():
        allowed = package.get(key)
        if allowed is None:
            continue
        if "!" + value in allowed:
            return False
        positive = [entry for entry in allowed if not entry.startswith("!")]
        if positive and value not in positive:
            return False
    return True


sources = {}
for path, package in json.loads(lock.read_text())["packages"].items():
    # The path "" is the WebApp. A link points to a folder in the project.
    if not path or package.get("link") or not for_this_system(package):
        continue
    integrity = package.get("integrity", "").split()
    sha512 = next((entry[len("sha512-"):] for entry in integrity if entry.startswith("sha512-")), None)
    if sha512 is None or "resolved" not in package:
        sys.exit(f"{path}: package-lock.json has no URL or no SHA-512 checksum.")
    checksum = base64.b64decode(sha512).hex()
    # The cache of npm (cacache) keeps each package in content-v2/sha512/<checksum in hexadecimal, split after 2 and 4>.
    sources[checksum] = {
        "type": "file",
        "url": package["resolved"],
        "sha512": checksum,
        "dest": f"npm-cache/_cacache/content-v2/sha512/{checksum[:2]}/{checksum[2:4]}",
        "dest-filename": checksum[4:],
    }
if not sources:
    sys.exit("No npm packages found in package-lock.json.")
output.write_text(json.dumps(sorted(sources.values(), key=lambda source: source["url"]), indent=4) + "\n")
print(f"{output}: {len(sources)} packages")
EOF
