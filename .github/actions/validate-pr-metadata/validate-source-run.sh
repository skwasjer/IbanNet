#!/usr/bin/env bash
set -euo pipefail

if [[ ! "$RUN_ID" =~ ^[0-9]+$ || ! "$WORKFLOW_ID" =~ ^[0-9]+$ ]]; then
  echo "The workflow run and workflow IDs must be numeric." >&2
  exit 1
fi

api_url="${API_URL%/}"
headers=(
  --header "Authorization: Bearer $GH_TOKEN"
  --header "Accept: application/vnd.github+json"
  --header "X-GitHub-Api-Version: 2022-11-28"
)
workflow_run=$(curl --fail --silent --show-error "${headers[@]}" \
  "$api_url/repos/$REPOSITORY/actions/runs/$RUN_ID")
workflow=$(curl --fail --silent --show-error "${headers[@]}" \
  "$api_url/repos/$REPOSITORY/actions/workflows/$WORKFLOW_ID")
approvals=$(curl --fail --silent --show-error "${headers[@]}" \
  "$api_url/repos/$REPOSITORY/actions/runs/$RUN_ID/approvals")

jq -e \
  --arg run_id "$RUN_ID" \
  '.id | tostring == $run_id' <<< "$workflow_run" >/dev/null
jq -e --arg workflow_id "$WORKFLOW_ID" \
  '.workflow_id | tostring == $workflow_id' <<< "$workflow_run" >/dev/null
jq -e \
  --arg repository "$REPOSITORY" \
  --arg event_name "$EVENT_NAME" \
  --arg event_conclusion "$EVENT_CONCLUSION" \
  '.event == "pull_request_target" and .status == "completed" and .conclusion == "success" and
   (.repository.full_name | ascii_downcase) == ($repository | ascii_downcase) and
   .event == $event_name and .conclusion == $event_conclusion' \
  <<< "$workflow_run" >/dev/null
jq -e \
  '.path == ".github/workflows/pr.yml" and .name == "pr" and .state == "active"' \
  <<< "$workflow" >/dev/null
if ! jq -e \
  'type == "array" and
   any(.[]; .state == "approved" and any(.environments[]?; .name == "external"))' \
  <<< "$approvals" >/dev/null; then
  echo "The source workflow run does not have an approved external environment deployment." >&2
  exit 1
fi

associated_pr_numbers=$(jq -r '[.pull_requests[]?.number // empty] | map(tostring) | join(",")' <<< "$workflow_run")
printf 'associated_pr_numbers=%s\n' "$associated_pr_numbers" >> "$GITHUB_OUTPUT"