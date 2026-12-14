#!/usr/bin/env bash
# Hot-reload the mod and checkpoint the reload's log burst with logsnap.
#
#   1. Commit any pending log lines so the reload burst is isolated ("nothing to commit" is fine).
#   2. dotnet build -> the csproj copies the DLL into Managed/Mods/HornetInHallownest/ -> the modding API hot-reloads
#      (Unload -> Initialize -> auto-respawn Hornet).
#   3. Wait for the reload to finish (the [SpawnReal] instantiated marker) + settle, then checkpoint.
#
# Assumes a logsnap session is already open on the logs (run tools/clean-reload.sh first). Iterate with this
# between code edits instead of restarting.
#
# Usage:  tools/reload.sh [checkpoint-label]      # label defaults to "reload"; pass one to tag the iteration,
#                                                 # e.g. tools/reload.sh "stub quest+map" -> logsnap diff --in "stub quest+map"
set -u

SRC="/home/jakob/dev/hk/mods/HornetInHallownest/Source"
BUILDLOG=/tmp/reload-build.log
MSG="${1:-reload}"

if [ "$(uname)" = Darwin ]; then
	DATADIR="$HOME/Library/Application Support/unity.Team Cherry.Hollow Knight"
else
	DATADIR="$HOME/.config/unity3d/Team Cherry/Hollow Knight"
fi
if ! grep -q '"EnableHotReload": true' "$DATADIR/ModdingApi.GlobalSettings.json"; then
	echo "hot reload is off (EnableHotReload in $DATADIR/ModdingApi.GlobalSettings.json), a build won't reload the mod" >&2
	exit 1
fi
if ! curl -sf -m 2 localhost:8201/routes >/dev/null; then
	echo "the mod's debug server isn't up, start the game with tools/clean-reload.sh" >&2
	exit 1
fi

# 1. Isolate the reload: checkpoint everything logged so far (no-op if nothing new).
logsnap commit -m "pre-reload"

# The reload resets control to the Knight; remember who was active to restore it afterwards.
ACTIVE=$(curl -sf localhost:8201/hero-state | sed -n 's/.*"activeHero": *"\([A-Za-z]*\)".*/\1/p' | tr 'A-Z' 'a-z')

# 2. Build + deploy. Tee to a file (don't pipe a long build straight to grep); only surface errors on failure.
echo "building..."
if ! dotnet build "$SRC/HornetInHallownest.csproj" >"$BUILDLOG" 2>&1; then
	echo "build FAILED:"
	grep -E "error|Error\(s\)" "$BUILDLOG" | head
	exit 1
fi
echo "build ok — waiting for hot-reload + respawn"

# 3. Block until the hot-reload re-spawns Hornet, then until the follow-up burst goes quiet, then checkpoint.
#    --at-most bounds it (e.g. reloading at the menu won't auto-respawn -> the wait gives up and the script ends).
logsnap commit -m "$MSG" --wait-for "[HornetSpawner] instantiated" --wait-for "[ModuleHost] init 'spawn'" --settle 200ms --at-most 20s

if [ -n "$ACTIVE" ]; then
	curl -sf -d '' -X POST "localhost:8201/switch?who=$ACTIVE" >/dev/null && echo "restored $ACTIVE as the active hero"
fi
