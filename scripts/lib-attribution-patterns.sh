#!/usr/bin/env bash
# The AI-attribution pattern classes -- sourced, not executed.
#
# This is the ONE place the patterns live. check-no-ai-attribution.sh (and so
# every hook and the validator) reads them from here.
#
# SELF-MATCH RULE: no forbidden string may appear literally in ANY tracked file,
# this one included, or the tree scan would flag the very files that enforce the
# rule. So every pattern below is assembled at runtime from fragments, and this
# file's comments describe the classes in words. Keep it that way when editing:
# never type a whole name, domain or footer phrase here.
#
# Every ATTR_RE_* is an extended regex meant for `grep -E -i` (case-insensitive)
# under LC_ALL=C. The checker's fast history matcher lowercases each record and
# so assumes every regex here is lowercase-literal; anyone adding an uppercase
# or escape-class pattern must revisit that matcher first.
#
# Classes:
#   A  trailer line: optional leading spaces, a trailer key (co-authored-by,
#      signed-off-by, generated-by, assisted-by, reviewed-by, authored-by), a
#      colon, and a value that names the assistant or its vendor anywhere in it.
#   B  the vendor's domain, anywhere: an email address at it (this also covers
#      its no-reply address) or a bare mention of it (so a docs URL on that
#      domain is caught too -- deliberate, the domain has no other use here).
#   C  footer phrases: "generated with" followed by the assistant's name
#      (optionally opening a markdown link bracket), the coding tool's product
#      URL, the assistant's session-link URL form (only its /code/session path;
#      other links on that host, such as published artifact pages, are
#      functional and stay legal), and a robot emoji followed on the same line
#      by the word "generated".
#   D  identity: an author/committer/user name or email whose VALUE contains the
#      assistant's or vendor's name. Applied to values, not to text lines.
#
# NOT matched, on purpose: the vendor or assistant name as a plain word in
# prose, the file/folder names CLAUDE.md and .claude/, and the words for the
# tool. Functional references must stay legal. A mention only counts when it is
# the vendor domain (B), the value of a trailer (A), a generated-with footer or
# product/session link (C), or an identity value (D).
#
# Safe to source: no `set -e`, no `exit`, no output, no side effects.

_ap_a1="clau"; _ap_a2="de"
_ap_b1="anthro"; _ap_b2="pic"
AP_ASSISTANT="${_ap_a1}${_ap_a2}"
AP_VENDOR="${_ap_b1}${_ap_b2}"
AP_NAMES="(${AP_ASSISTANT}|${AP_VENDOR})"
# The robot emoji (U+1F916) as its four UTF-8 bytes, built from octal escapes
# so no emoji appears in this file.
AP_ROBOT="$(printf '\360\237\244\226')"

AP_TRAILER_KEYS="(co-authored-by|signed-off-by|generated-by|assisted-by|reviewed-by|authored-by)"

ATTR_RE_A="^[[:space:]]*${AP_TRAILER_KEYS}[[:space:]]*:.*${AP_NAMES}"
ATTR_RE_B="${AP_VENDOR}\\.com"
ATTR_RE_C="generated[[:space:]]+with[[:space:]]+\\[?[[:space:]]*${AP_ASSISTANT}|${AP_ASSISTANT}\\.com/${AP_ASSISTANT}-code|${AP_ASSISTANT}\\.ai/code/session|${AP_ROBOT}.*generated"
ATTR_RE_D="${AP_NAMES}"

# The classes applied to lines of text, in reporting order (D is applied to
# identity values by the checker, never to lines).
ATTR_LINE_CLASSES="A B C"

# attr_class_desc <A|B|C|D> -- short description, a class NAME only, safe to print.
attr_class_desc() {
  case "$1" in
    A) printf '%s' "trailer line naming the AI assistant or its vendor" ;;
    B) printf '%s' "the AI vendor's domain (incl. its no-reply address)" ;;
    C) printf '%s' "AI-generated footer phrase or product/session link" ;;
    D) printf '%s' "identity (name or email) naming the AI assistant or vendor" ;;
    *) printf '%s' "unknown class" ;;
  esac
}

# attr_class_re <A|B|C|D> -- the extended regex for that class.
attr_class_re() {
  case "$1" in
    A) printf '%s' "$ATTR_RE_A" ;;
    B) printf '%s' "$ATTR_RE_B" ;;
    C) printf '%s' "$ATTR_RE_C" ;;
    D) printf '%s' "$ATTR_RE_D" ;;
  esac
}
