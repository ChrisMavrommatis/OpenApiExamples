#!/usr/bin/env bash
# Pass only if every job passed. A skipped or cancelled job is a failure: none here is conditional.
#   gate.sh '<json of every job and its result>'
set -euo pipefail

# Falls back to the screen, so this also runs on a laptop.
summary="${GITHUB_STEP_SUMMARY:-/dev/stdout}"

jobs=$(jq -r 'to_entries[] | "\(.key) \(.value.result)"' <<<"$1")

failed=0
{
	echo '| Job | Result |'
	echo '|---|---|'
} >>"$summary"

while read -r name result; do
	echo "| $name | $result |" >>"$summary"
	if [ "$result" != success ]; then
		echo "$name: ${result:-no result}" >&2
		failed=1
	fi
done <<<"$jobs"

if [ "$failed" = 1 ]; then
	printf '\nThe gate failed. A job above did not pass.\n' >>"$summary"
	exit 1
fi

echo "Every job passed."
