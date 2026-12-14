#!/bin/sh
# Writes the version into Properties/AssemblyInfo.cs before the build (Linux, see winPreBuild.ps1 and macPreBuildEvent.sh).
# Without GIT_VERSION_TAG and without a git tag (for example in a source archive), the version is 0.0.0-na-notversioned.
PROJECT=$1
cd "$PROJECT" || exit 1
arch=$2

if [ -n "$GIT_VERSION_TAG" ]; then
    version=$GIT_VERSION_TAG
else
    version=$(git describe --long --tags --exclude Nightly 2>/dev/null)
fi
[ -z "$version" ] && version="0.0.0-na-notversioned"

shortVersion=${version%%-*}
shortVersionClean=$(echo $shortVersion | sed -e 's/alpha/0/' -e 's/beta/1/' -e 's/rc/2/' -e 's/[[:alpha:]]//g' -e 's/\.\.*/./g' -e 's/\.$//')
# A tag that is not a version (e.g. "test-build" in a fork) gives no number, and AssemblyVersion("") stops the build.
[ -n "$shortVersionClean" ] || shortVersionClean=0.0.0

case ${shortVersion##*.} in
alpha*)
    releaseType='Alpha'
    ;;
beta*)
    releaseType='Beta'
    ;;
rc*)
    releaseType='RC'
    ;;
*)
    releaseType='Release'
    ;;
esac

# e.g. "0.4." -> "Blue Sunrise" (the same key as in macPreBuildEvent.sh)
versionKey=$(echo "$shortVersion" | sed -E 's/^([0-9]+\.[0-9]+\.).*/\1/')
versionName=$(grep -oP "\"${versionKey}\" *: *\"\K([^\"]+)(?=\")" ../.build/versionNames.json)
fullVersionName="Vocaluxe $([ "$versionName" = "" ] && echo "" || echo "'$versionName' ")$shortVersion ($arch) $([ "$releaseType" = "Release" ] && echo "" || echo "$releaseType ")($version)"

sed -i -r -e "s/AssemblyInformationalVersion\(\".*?\"\)/AssemblyInformationalVersion(\"$version\")/" $PROJECT/Properties/AssemblyInfo.cs
sed -i -r -e "s/AssemblyVersion\(\".*?\"\)/AssemblyVersion(\"$shortVersionClean\")/" $PROJECT/Properties/AssemblyInfo.cs
sed -i -r -e "s/AssemblyFileVersion\(\".*?\"\)/AssemblyFileVersion(\"$shortVersionClean\")/" $PROJECT/Properties/AssemblyInfo.cs
sed -i -r -e "s/AssemblyTitle\(\".*?\"\)/AssemblyTitle(\"$fullVersionName\")/" $PROJECT/Properties/AssemblyInfo.cs
