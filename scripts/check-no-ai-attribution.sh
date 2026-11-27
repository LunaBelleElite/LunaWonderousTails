#!/usr/bin/env bash
# Checks that no AI attribution mark is present. Project rule: such marks
# (trailer lines, the vendor's domain, generated-with footers, identities) are
# never committed to any repo. Functional references -- CLAUDE.md, .claude/, the
# tool's name as a word -- are legal and never trigger anything.
#
# Usage:
#   check-no-ai-attribution.sh --message <file>          commit message file
#   check-no-ai-attribution.sh --staged                  added lines of the index + git identity
#   check-no-ai-attribution.sh --tree                    every tracked + untracked-unignored text file
#   check-no-ai-attribution.sh --history [<rev-range>]   commit messages, author/committer
#                                                        identities, annotated tags (default: all refs)
#   check-no-ai-attribution.sh --push-range <local> <remote>   what a push would send (pre-push hook)
#
# Exit: 0 clean, 1 found, 2 usage/setup error. The pattern classes live in
# lib-attribution-patterns.sh, which is the only place they are written. Output
# names the class and the location only -- never the matching text.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
if [ ! -f "$SCRIPT_DIR/lib-attribution-patterns.sh" ]; then
  echo "ERROR: $SCRIPT_DIR/lib-attribution-patterns.sh is missing -- the checker has no patterns without it" >&2
  exit 2
fi
. "$SCRIPT_DIR/lib-attribution-patterns.sh"

# Byte-wise matching: the robot-emoji class is matched as raw bytes, and a
# multibyte locale would make grep treat non-UTF-8 input as binary.
export LC_ALL=C

FOUND=0
MAX_SHOWN=40
ZERO_SHA="0000000000000000000000000000000000000000"

usage() {
  sed -n '/^# Usage:/,/^# Exit:/p' "$0" | sed 's/^# \{0,1\}//' >&2
  exit 2
}

# note <class> <where> -- record one finding (FOUND is the exit signal).
note() {
  FOUND=$((FOUND + 1))
  if [ "$FOUND" -le "$MAX_SHOWN" ]; then
    echo "FOUND [$1] $(attr_class_desc "$1"): $2"
  fi
}

# scan_text <where-prefix> -- text on stdin; finding location is <prefix>:<line>.
# Callers redirect into it (`scan_text x < <(cmd)`), never pipe: a pipe would run
# it in a subshell and FOUND would be lost.
scan_text() {
  local data cls re n
  data="$(cat)"
  for cls in $ATTR_LINE_CLASSES; do
    re="$(attr_class_re "$cls")"
    while IFS= read -r n; do
      [ -n "$n" ] && note "$cls" "$1:$n"
    done < <(printf '%s\n' "$data" | grep -naiE -e "$re" | cut -d: -f1)
  done
}

# scan_identity <label> <value> -- class D. The value itself is never printed.
scan_identity() {
  [ -n "$2" ] || return 0
  if printf '%s\n' "$2" | grep -qiE -e "$(attr_class_re D)"; then
    note D "$1"
  fi
}

to_toplevel() {
  local top
  top="$(git rev-parse --show-toplevel 2>/dev/null)" || {
    echo "ERROR: not inside a git repository" >&2
    exit 2
  }
  cd "$top" || exit 2
}

mode_message() {
  [ -n "$1" ] && [ -f "$1" ] || { echo "ERROR: --message needs an existing file" >&2; exit 2; }
  # Lines starting with # are dropped the way git drops them, but blanked
  # rather than removed so reported line numbers still match the file.
  scan_text "message line" < <(awk '/^#/ { print ""; next } { print }' "$1")
}

mode_staged() {
  to_toplevel
  local f ranges cls re n
  while IFS= read -r -d '' f; do
    ranges="$(git diff --cached -U0 --no-color --no-ext-diff -- "$f" | awk '
      /^@@/ {
        match($0, /\+[0-9]+(,[0-9]+)?/)
        s = substr($0, RSTART + 1, RLENGTH - 1)
        split(s, p, ",")
        c = (p[2] == "" ? 1 : p[2])
        for (i = 0; i < c; i++) print p[1] + i
      }')"
    [ -n "$ranges" ] || continue          # binary, deletion, mode-only: no added lines
    for cls in $ATTR_LINE_CLASSES; do
      re="$(attr_class_re "$cls")"
      while IFS= read -r n; do
        [ -n "$n" ] || continue
        if printf '%s\n' "$ranges" | grep -qx "$n"; then note "$cls" "$f:$n"; fi
      done < <(git show ":$f" 2>/dev/null | grep -naiE -e "$re" | cut -d: -f1)
    done
  done < <(git diff --cached --name-only -z --diff-filter=ACMR)
  scan_identity "git identity user.name" "$(git config user.name 2>/dev/null)"
  scan_identity "git identity user.email" "$(git config user.email 2>/dev/null)"
  scan_identity "env GIT_AUTHOR_NAME" "${GIT_AUTHOR_NAME:-}"
  scan_identity "env GIT_AUTHOR_EMAIL" "${GIT_AUTHOR_EMAIL:-}"
  scan_identity "env GIT_COMMITTER_NAME" "${GIT_COMMITTER_NAME:-}"
  scan_identity "env GIT_COMMITTER_EMAIL" "${GIT_COMMITTER_EMAIL:-}"
}

mode_tree() {
  to_toplevel
  local cls re p n rest
  for cls in $ATTR_LINE_CLASSES; do
    re="$(attr_class_re "$cls")"
    # -I skips binary files; --untracked --exclude-standard adds files that are
    # not tracked yet but not ignored either. --null gives path NUL line NUL text.
    while IFS= read -r -d '' p && IFS= read -r -d '' n && IFS= read -r rest; do
      note "$cls" "$p:$n"
    done < <(git grep -I -n -i -E --null --untracked --exclude-standard -e "$re" 2>/dev/null)
  done
}

# History is read in a constant number of git calls and matched in ONE awk
# process. (A process per commit is what made this slow: spawns cost ~100ms each
# under Git for Windows.) Both streams are NUL-delimited, and a final "OK" record
# proves the git command finished, so a failing git is an error, not a clean pass.
#   mode c: one record per commit -- sha, author name/email, committer name/email,
#           each on its own line, then the raw message (the %B of the old scan).
#   mode t: pairs of records -- a label, then the raw tag object.
# awk prints "<class><TAB><where>" per finding, in the order the per-commit
# scan produced: message lines by class (A, B, C) then identities. Matching is
# on lowercased text against the lib's regexes, which are all lowercase literals
# (what `grep -i` did); the regexes reach awk through the environment, so no
# escape processing touches them.
ATTR_AWK_PROG=""
IFS= read -r -d '' ATTR_AWK_PROG <<'AWK'
function scan_lines(cnt, from, prefix,    c, k) {
  for (c = 1; c <= ncls; c++)
    for (k = from; k <= cnt; k++)
      if (low[k] ~ re[cls[c]]) print cls[c] "\t" prefix ":" (k - from + 1)
}
function ident(v, where) {
  if (v != "" && tolower(v) ~ reD) print "D\t" where
}
function lastpos(s, t,    i, lt) {       # last index of t in s, 0 if none
  lt = length(t)
  for (i = length(s) - lt + 1; i >= 1; i--) if (substr(s, i, lt) == t) return i
  return 0
}
BEGIN {
  RS = "\0"
  ncls = split(ENVIRON["ATTR_LINE_CLASSES"], cls, " ")
  for (c = 1; c <= ncls; c++) re[cls[c]] = ENVIRON["ATTR_AWK_RE_" cls[c]]
  reD = ENVIRON["ATTR_AWK_RE_D"]
}
MODE == "c" {
  if ($0 == "OK") { ok = 1; next }
  nl = split(tolower($0), low, "\n")
  short = substr(low[1], 1, 10)
  scan_lines(nl, 6, "commit " short " message")
  ident(low[2], "commit " short " author name")
  ident(low[3], "commit " short " author email")
  ident(low[4], "commit " short " committer name")
  ident(low[5], "commit " short " committer email")
  next
}
MODE == "t" {
  if (state == 0) {
    label = $0; sub(/^\n+/, "", label)
    if (label == "OK") { ok = 1; next }
    if (label == "") next
    sub(/^refs\/tags\//, "", label)
    state = 1
    next
  }
  state = 0
  nl = split($0, ol, "\n")
  for (k = 1; k <= nl; k++) low[k] = tolower(ol[k])
  scan_lines(nl, 1, "tag " label " message")
  # The tagger identity the way `sed -n 's/^tagger .../\1/p' | head -n1` took
  # it: the first "tagger " line that has the shape, greedy to the last " <".
  gotn = 0; gote = 0; tn = ""; te = ""
  for (k = 1; k <= nl && !(gotn && gote); k++) {
    if (substr(ol[k], 1, 7) != "tagger ") continue
    rest = substr(ol[k], 8)
    if (!gotn && (lp = lastpos(rest, " <")) > 0) { tn = substr(rest, 1, lp - 1); gotn = 1 }
    if (!gote && (lg = lastpos(rest, ">")) > 0) {
      for (p = lg - 2; p >= 1; p--)
        if (substr(rest, p, 2) == " <") { te = substr(rest, p + 2, lg - p - 2); gote = 1; break }
    }
  }
  ident(tn, "tag " label " tagger name")
  ident(te, "tag " label " tagger email")
  next
}
END { if (!ok) print "ERR\tgit did not finish reading the history" }
AWK

# scan_stream <c|t> <producer cmd...> -- run the producer, match its records in
# one awk, and record each finding through note (in this shell, so FOUND counts).
scan_stream() {
  local mode="$1" cls where
  shift
  export ATTR_LINE_CLASSES
  for cls in $ATTR_LINE_CLASSES D; do
    export "ATTR_AWK_RE_$cls=$(attr_class_re "$cls")"
  done
  while IFS=$'\t' read -r cls where; do
    if [ "$cls" = "ERR" ]; then
      echo "ERROR: $where" >&2
      exit 2
    fi
    note "$cls" "$where"
  done < <("$@" | awk -v MODE="$mode" "$ATTR_AWK_PROG")
}

commit_records() {
  git -c log.showSignature=false log -z --format='%H%n%an%n%ae%n%cn%n%ce%n%B' "$@" && printf 'OK\0'
}

# The fast path needs an awk that splits records on NUL and a git whose
# for-each-ref knows %(raw) (and if:equals). Probed once, memoised; without
# either, the per-commit path below runs instead and prints exactly the same.
# ATTR_FORCE_SLOW=1 forces the per-commit path (for testing).
ATTR_FAST=""
attr_fast_ok() {
  if [ -z "$ATTR_FAST" ]; then
    ATTR_FAST=no
    if [ -z "${ATTR_FORCE_SLOW:-}" ] \
       && [ "$(printf 'a\0b\0' | awk 'BEGIN{RS="\0"} END{print NR}' 2>/dev/null)" = "2" ] \
       && git for-each-ref --count=1 --format='%(if:equals=tag)%(objecttype)%(then)%(refname)%00%(raw)%00%(end)' refs/tags >/dev/null 2>&1 \
       && git -c log.showSignature=false log -z -n1 --format='%H%n%B' --all >/dev/null 2>&1; then
      ATTR_FAST=yes
    fi
  fi
  [ "$ATTR_FAST" = yes ]
}

# scan_commits <rev-list args...> -- message and identities of every commit.
scan_commits() {
  if attr_fast_ok; then scan_stream c commit_records "$@"; else scan_commits_slow "$@"; fi
}

# scan_commits_slow -- one process set per commit: slow under Git for Windows,
# but needs nothing beyond git, grep and bash.
scan_commits_slow() {
  local c short an ae cn ce
  while IFS= read -r c; do
    short="${c:0:10}"
    scan_text "commit $short message" < <(git log -1 --format=%B "$c")
    { IFS= read -r an; IFS= read -r ae; IFS= read -r cn; IFS= read -r ce; } \
      < <(git log -1 --format='%an%n%ae%n%cn%n%ce' "$c")
    scan_identity "commit $short author name" "$an"
    scan_identity "commit $short author email" "$ae"
    scan_identity "commit $short committer name" "$cn"
    scan_identity "commit $short committer email" "$ce"
  done < <(git rev-list "$@")
}

all_tag_records() {
  git for-each-ref --format='%(if:equals=tag)%(objecttype)%(then)%(refname)%00%(raw)%00%(end)' refs/tags && printf 'OK\0'
}

one_tag_record() {
  printf '%s\0' "$2" && git cat-file tag "$1" && printf '\0OK\0'
}

# scan_tag <object-sha> <label> -- an annotated tag object: message and tagger.
scan_tag() {
  if attr_fast_ok; then scan_stream t one_tag_record "$1" "$2"; else scan_tag_slow "$1" "$2"; fi
}

scan_tag_slow() {
  scan_text "tag $2 message" < <(git cat-file tag "$1")
  scan_identity "tag $2 tagger name" "$(git cat-file tag "$1" | sed -n 's/^tagger \(.*\) <.*/\1/p' | head -n1)"
  scan_identity "tag $2 tagger email" "$(git cat-file tag "$1" | sed -n 's/^tagger .* <\(.*\)>.*/\1/p' | head -n1)"
}

mode_history() {
  to_toplevel
  local otype sha ref
  if [ "$#" -eq 0 ]; then
    scan_commits --all
    if attr_fast_ok; then
      scan_stream t all_tag_records
    else
      while read -r otype sha ref; do
        [ "$otype" = "tag" ] && scan_tag_slow "$sha" "${ref#refs/tags/}"
      done < <(git for-each-ref --format='%(objecttype) %(objectname) %(refname)' refs/tags)
    fi
  else
    git rev-list "$@" >/dev/null 2>&1 || { echo "ERROR: bad revision range: $*" >&2; exit 2; }
    scan_commits "$@"
  fi
}
mode_push_range() {
  [ "$#" -eq 2 ] || usage
  to_toplevel
  local local_sha="$1" remote_sha="$2" otype commit
  [ "$local_sha" = "$ZERO_SHA" ] && return 0      # a delete push sends no commits
  otype="$(git cat-file -t "$local_sha" 2>/dev/null)" || { echo "ERROR: unknown object $local_sha" >&2; exit 2; }
  commit=""
  case "$otype" in
    commit) commit="$local_sha" ;;
    tag)
      scan_tag "$local_sha" "${local_sha:0:10}"
      commit="$(git rev-parse "$local_sha^{commit}" 2>/dev/null)" || commit=""
      ;;
    *) return 0 ;;
  esac
  [ -n "$commit" ] || return 0
  if [ "$remote_sha" != "$ZERO_SHA" ] && git cat-file -e "$remote_sha^{commit}" 2>/dev/null; then
    scan_commits "$remote_sha..$commit"
  else
    # New ref (or a remote tip we do not have): everything no remote has yet.
    scan_commits "$commit" --not --remotes
  fi
}

case "${1:-}" in
  --message)    [ "$#" -eq 2 ] || usage; mode_message "$2" ;;
  --staged)     [ "$#" -eq 1 ] || usage; mode_staged ;;
  --tree)       [ "$#" -eq 1 ] || usage; mode_tree ;;
  --history)    shift; mode_history "$@" ;;
  --push-range) shift; mode_push_range "$@" ;;
  *)            usage ;;
esac

if [ "$FOUND" -gt 0 ]; then
  [ "$FOUND" -gt "$MAX_SHOWN" ] && echo "... and $((FOUND - MAX_SHOWN)) more"
  echo "$FOUND AI attribution finding(s). Remove the marks; they are forbidden in every repo."
  exit 1
fi
exit 0
