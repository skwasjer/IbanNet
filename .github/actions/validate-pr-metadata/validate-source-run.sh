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

jq -e \
  --arg run_id "$RUN_ID" \
  '.id | tostring == $run_id' <<< "$workflow_run" >/dev/null
jq -e --arg workflow_id "$WORKFLOW_ID" \
  '.workflow_id | tostring == $workflow_id' <<< "$workflow_run" >/dev/null
jq -e \
  --arg repository "$REPOSITORY" \
  --arg event_name "$EVENT_NAME" \
  --arg event_conclusion "$EVENT_CONCLUSION" \
  --arg event_head_repository "$EVENT_HEAD_REPOSITORY" \
  --arg event_head_branch "$EVENT_HEAD_BRANCH" \
  --arg event_head_sha "$EVENT_HEAD_SHA" \
  '.event == "pull_request" and .status == "completed" and .conclusion == "success" and
   (.repository.full_name | ascii_downcase) == ($repository | ascii_downcase) and
   .event == $event_name and .conclusion == $event_conclusion and
   (.head_repository.full_name | type == "string") and
   (.head_repository.full_name | ascii_downcase) == ($event_head_repository | ascii_downcase) and
   .head_branch == $event_head_branch and (.head_sha | ascii_downcase) == ($event_head_sha | ascii_downcase) and
   (.head_sha | test("^[0-9a-fA-F]{40}$")) and
   (.head_repository.full_name | ascii_downcase) != ($repository | ascii_downcase)' \
  <<< "$workflow_run" >/dev/null
jq -e \
  '.path == ".github/workflows/pr.yml" and .name == "pr" and .state == "active"' \
  <<< "$workflow" >/dev/null

head_repository=$(jq -r '.head_repository.full_name' <<< "$workflow_run")
head_branch=$(jq -r '.head_branch' <<< "$workflow_run")
associated_pr_numbers=$(jq -r '[.pull_requests[]?.number // empty] | map(tostring) | join(",")' <<< "$workflow_run")
printf 'head_repository=%s\nhead_branch=%s\nassociated_pr_numbers=%s\n' \
  "$head_repository" "$head_branch" "$associated_pr_numbers" >> "$GITHUB_OUTPUT"