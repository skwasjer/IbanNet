#!/usr/bin/env bash
set -euo pipefail

if [[ ! -d "$ARTIFACT_DIRECTORY" ]]; then
  echo "The PR metadata artifact directory does not exist." >&2
  exit 1
fi

metadata_file="$ARTIFACT_DIRECTORY/pr-metadata.json"
mapfile -d '' artifact_entries < <(find "$ARTIFACT_DIRECTORY" -mindepth 1 -print0)
if [[ ${#artifact_entries[@]} -ne 1 || "${artifact_entries[0]}" != "$metadata_file" || ! -f "$metadata_file" || -L "$metadata_file" ]]; then
  echo "The PR metadata artifact must contain only a pr-metadata.json file." >&2
  exit 1
fi
if (( $(stat -c%s -- "$metadata_file") > 16384 )); then
  echo "The PR metadata artifact must be no larger than 16 KiB." >&2
  exit 1
fi

expected_fields='["base_ref","head_repository","pr_number","ref","repository","sha"]'
jq -e --argjson expected_fields "$expected_fields" \
  --arg repository "$REPOSITORY" \
  --arg source_head_repository "$SOURCE_HEAD_REPOSITORY" \
  --arg source_head_branch "$SOURCE_HEAD_BRANCH" \
  'type == "object" and (keys | sort) == $expected_fields and
   (.repository | type == "string" and length > 0) and
   (.ref | type == "string" and length > 0) and
   (.sha | type == "string" and test("^[0-9a-fA-F]{40}$")) and
   (.head_repository | type == "string" and test("^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")) and
   (.base_ref | type == "string" and length > 0) and
   (.pr_number | type == "number" and . > 0 and floor == .) and
   (.repository | ascii_downcase) == ($repository | ascii_downcase) and
   (.head_repository | ascii_downcase) == ($source_head_repository | ascii_downcase) and
   .ref == $source_head_branch' \
  "$metadata_file" >/dev/null

pr_number=$(jq -r '.pr_number' "$metadata_file")
if [[ -n "$SOURCE_PR_NUMBERS" && ",$SOURCE_PR_NUMBERS," != *",$pr_number,"* ]]; then
  echo "The PR number is not associated with the source workflow run." >&2
  exit 1
fi

head_repository=$(jq -r '.head_repository' "$metadata_file")
head_ref=$(jq -r '.ref' "$metadata_file")
head_sha=$(jq -r '.sha' "$metadata_file")
base_ref=$(jq -r '.base_ref' "$metadata_file")
api_url="${API_URL%/}"
headers=(
  --header "Authorization: Bearer $GH_TOKEN"
  --header "Accept: application/vnd.github+json"
  --header "X-GitHub-Api-Version: 2022-11-28"
)
pull_request=$(curl --fail --silent --show-error "${headers[@]}" \
  "$api_url/repos/$REPOSITORY/pulls/$pr_number")
jq -e \
  --arg repository "$REPOSITORY" \
  --arg head_repository "$head_repository" \
  --arg head_ref "$head_ref" \
  --arg head_sha "$head_sha" \
  --arg base_ref "$base_ref" \
  --argjson pr_number "$pr_number" \
  '.number == $pr_number and .state == "open" and .head.repo.fork == true and
   (.head.repo.full_name | ascii_downcase) == ($head_repository | ascii_downcase) and
   .head.ref == $head_ref and (.head.sha | ascii_downcase) == ($head_sha | ascii_downcase) and
   (.base.repo.full_name | ascii_downcase) == ($repository | ascii_downcase) and
   .base.ref == $base_ref' <<< "$pull_request" >/dev/null

printf 'pr_number=%s\nhead_repository=%s\nhead_ref=%s\nhead_sha=%s\nbase_ref=%s\n' \
  "$pr_number" "$head_repository" "$head_ref" "$head_sha" "$base_ref" >> "$GITHUB_OUTPUT"