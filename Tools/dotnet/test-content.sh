#!/usr/bin/env bash
# The slow per-level tests (category Content) of one test project, in four processes side by side:
#   Tools/dotnet/test-content.sh CubeHaul.Tests          (or CubeHaul.UnityNUnitRun)
# TestLevels.Tag puts each case in Part1..Part4. The last process runs all that is not in the first three, so a
# Content test without a part is never left out. Release: the same tests, more than twice as fast as Debug.
set -u
cd "$(dirname "$0")"
project=${1:?the test project: CubeHaul.Tests or CubeHaul.UnityNUnitRun}
dotnet build "$project" -c Release -v q || exit 1

out=$(mktemp -d)
trap 'rm -rf "$out"' EXIT
filters=(
  "TestCategory=Content&TestCategory=Part1"
  "TestCategory=Content&TestCategory=Part2"
  "TestCategory=Content&TestCategory=Part3"
  "TestCategory=Content&TestCategory!=Part1&TestCategory!=Part2&TestCategory!=Part3"
)
pids=()
for i in "${!filters[@]}"; do
  dotnet test "$project" -c Release --no-build --filter "${filters[$i]}" > "$out/$i" 2>&1 &
  pids+=($!)
done

failed=0
for i in "${!filters[@]}"; do
  wait "${pids[$i]}" || failed=1
  echo "== part $((i + 1)) of ${#filters[@]}"
  cat "$out/$i"
  # dotnet test also succeeds when its filter finds nothing.
  grep -q "Passed!" "$out/$i" || { echo "part $((i + 1)) did not pass"; failed=1; }
done
exit $failed
