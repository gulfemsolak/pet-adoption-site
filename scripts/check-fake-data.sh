#!/usr/bin/env bash
# PET-62 / OPS-08: look for data in the repository that may be real personal data.
#
# Flags:
#   - email addresses outside the reserved example domains
#     (example.com / example.org / example.net and the .test / .example /
#     .invalid top-level domains from RFC 2606),
#   - 11-digit numbers that pass the Turkish ID (T.C. Kimlik No) checksum,
#   - Turkish phone numbers (+90 / 0 followed by a 5xx mobile or area code).
# Skips .git, bin, obj, TestResults and local App_Data files.
# Known non-personal addresses (tool/bot trailers) are listed in ALLOWED_EMAILS.
# Exit code 1 when something is found.
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$repo_root"

ALLOWED_EMAILS='cursoragent@cursor\.com|noreply@anthropic\.com|[0-9]+\+[A-Za-z0-9-]+@users\.noreply\.github\.com'

list_files() {
  git ls-files --cached --others --exclude-standard \
    | grep -vE '(^|/)(bin|obj|TestResults|App_Data)/' \
    | while IFS= read -r f; do [[ -f "$f" ]] && printf '%s\0' "$f"; done
}

found=0

emails="$(list_files | xargs -0 grep -HnoIE '[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}' 2>/dev/null \
  | grep -viE '@(example\.(com|org|net)|[A-Za-z0-9.-]+\.(test|example|invalid))$' \
  | grep -vE ":(${ALLOWED_EMAILS})$" || true)"
if [[ -n "$emails" ]]; then
  echo "Email addresses outside the reserved example domains:"
  echo "$emails"
  found=1
fi

tc_ids="$(list_files | xargs -0 grep -HnoIE '(^|[^0-9])[1-9][0-9]{10}([^0-9]|$)' 2>/dev/null \
  | awk -F: '{
      n = $NF; gsub(/[^0-9]/, "", n);
      if (length(n) != 11) next;
      split(n, d, "");
      odd = d[1] + d[3] + d[5] + d[7] + d[9];
      even = d[2] + d[4] + d[6] + d[8];
      c10 = ((odd * 7 - even) % 10 + 10) % 10;
      s = 0; for (i = 1; i <= 10; i++) s += d[i];
      if (c10 == d[10] && s % 10 == d[11]) print $1 ":" $2 ": " n;
    }' || true)"
if [[ -n "$tc_ids" ]]; then
  echo "11-digit numbers that pass the Turkish ID checksum:"
  echo "$tc_ids"
  found=1
fi

phones="$(list_files | xargs -0 grep -HnoIE '(\+90|\b0)[ (-]?5[0-9]{2}[) -]?[0-9]{3}[ -]?[0-9]{2}[ -]?[0-9]{2}\b' 2>/dev/null || true)"
if [[ -n "$phones" ]]; then
  echo "Possible Turkish phone numbers:"
  echo "$phones"
  found=1
fi

if [[ $found -eq 0 ]]; then
  echo "OK: no real-looking emails, Turkish ID numbers or phone numbers found."
fi
exit $found
