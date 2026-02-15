#!/usr/bin/env bash
set -euo pipefail

# Usage: ./build_unity.sh [METHOD] [LOGFILE]
# METHOD: AutoBuilder method to call (BuildWindows, BuildMacOS, BuildWebGL, BuildAll)
# LOGFILE: where Unity will write build logs (default: unity_build.log)

UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/<VERSION>/Unity.app/Contents/MacOS/Unity}"
PROJECT_PATH="${PROJECT_PATH:-$(pwd)}"
METHOD="${1:-BuildAll}"
LOGFILE="${2:-unity_build.log}"

if [ ! -x "$UNITY_PATH" ]; then
  echo "Warning: UNITY_PATH is not executable: $UNITY_PATH"
  echo "Set the UNITY_PATH environment variable to your Unity executable or edit this script."
fi

echo "Running Unity: $UNITY_PATH"
"$UNITY_PATH" -projectPath "$PROJECT_PATH" -executeMethod AutoBuilder.$METHOD -batchmode -nographics -silent-crashes -quit -logFile "$LOGFILE"

echo "Unity CLI finished. See $LOGFILE for details."