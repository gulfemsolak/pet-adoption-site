#!/usr/bin/env python3
"""Refresh the PET-59 report; optionally export it with Python-Markdown and Chrome."""

import argparse
import os
import re
import subprocess
from pathlib import Path
from tempfile import TemporaryDirectory

DOCS = Path(__file__).resolve().parents[1] / "docs"
REPO = "https://github.com/gulfemsolak/pet-adoption-site"


def export_pdf(report: str, chrome: str) -> None:
    import markdown

    def diagram(match: re.Match[str]) -> str:
        # Render the report's existing application-state model without a remote script.
        commands = re.findall(r"(?m)^\s*(\[\*\]|\w+) --> (\[\*\]|\w+)", match[1])
        positions = {
            "Submitted": (80, 95), "UnderReview": (265, 95),
            "Approved": (465, 33), "Rejected": (465, 95), "Withdrawn": (465, 157),
        }
        edges = []
        for source, target in commands:
            x, y = positions[source] if source != "[*]" else (9, 95)
            tx, ty = positions[target] if target != "[*]" else (598, 95)
            start = x + (62 if source != "[*]" else 0)
            end = tx - (62 if target != "[*]" else 9)
            edges.append(f'<path d="M {start},{y} L {end},{ty}" marker-end="url(#arrow)"/>')
        states = "".join(
            f'<rect x="{x-62}" y="{y-15}" width="124" height="30" rx="8"/>'
            f'<text x="{x}" y="{y+5}">{state}</text>'
            for state, (x, y) in positions.items()
        )
        return (
            '<figure><svg role="img" aria-label="Application lifecycle" viewBox="0 0 612 180">'
            '<defs><marker id="arrow" markerWidth="7" markerHeight="7" refX="6" refY="3" '
            'orient="auto"><path d="M0,0 L6,3 L0,6 Z" fill="#334155"/></marker></defs>'
            f'<g fill="none" stroke="#334155">{"".join(edges)}</g>{states}'
            '<circle cx="7" cy="95" r="4"/><circle cx="598" cy="95" r="7" '
            'fill="none" stroke="#334155"/><circle cx="598" cy="95" r="4"/></svg>'
            '<figcaption>Applicants can withdraw active applications. Staff or Admin '
            'starts review and approves or rejects with a reason.</figcaption></figure>'
        )

    html = markdown.markdown(
        re.sub(r"```mermaid\n(.*?)```", diagram, report, flags=re.S),
        extensions=["fenced_code"],
    )
    style = """@page { size: A4; margin: 14mm 17mm; }
    body { font: 10.5pt/1.38 system-ui, sans-serif; color: #172033; }
    h1 { font-size: 24pt; margin: 0 0 .45em; }
    h2 { font-size: 14pt; margin: .75em 0 .35em; break-after: avoid; }
    a { color: #174e87; } p { margin: .45em 0 .7em; orphans: 3; widows: 3; }
    figure { margin: 0 0 1em; break-inside: avoid; }
    svg { width: 100%; max-height: 135px; } svg rect { fill: #eef4fa; stroke: #334155; }
    svg text { text-anchor: middle; font: 14px system-ui, sans-serif; }
    figcaption { font-size: 9pt; }"""
    with TemporaryDirectory(prefix="pet59-") as work:
        source = Path(work) / "report.html"
        pdf = Path(work) / "report.pdf"
        source.write_text(f'<!doctype html><meta charset="utf-8"><style>{style}</style>{html}',
                          encoding="utf-8")
        subprocess.run(
            [chrome, "--headless", "--no-pdf-header-footer", f"--user-data-dir={work}/chrome",
             f"--print-to-pdf={pdf}", source.as_uri()],
            check=True,
        )
        (DOCS / "final-report.pdf").write_bytes(pdf.read_bytes())


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pdf", action="store_true", help="Export after release publication.")
    parser.add_argument("--chrome", default=os.environ.get("CHROME_BIN", "google-chrome"))
    args = parser.parse_args()
    source = (DOCS / "report-and-presentation-draft-pet-59.md").read_text(encoding="utf-8")
    _, heading, changes = source.partition("### Change requests and customer decision\n\n")
    paragraph = changes.split("\n\n", 1)[0].strip()
    if not heading or not paragraph.startswith("[CR-01]") or "[CR-02]" not in paragraph:
        raise SystemExit("Cannot find Ayşe's CR-01/CR-02 paragraph in the team draft.")
    paragraph = paragraph.replace("](./", f"]({REPO}/blob/main/docs/")

    report_path = DOCS / "final-report.md"
    report = report_path.read_text(encoding="utf-8")
    report, count = re.subn(r"(?m)^\[CR-01\].*$", lambda _: paragraph, report)
    if count != 1:
        raise SystemExit("Expected one CR-01/CR-02 paragraph in the consolidated report.")
    report_path.write_text(report, encoding="utf-8")
    if args.pdf:
        if f"{REPO}/releases/tag/v1.1" not in report:
            raise SystemExit("Add the verified v1.1 release link before exporting.")
        export_pdf(report, args.chrome)


if __name__ == "__main__":
    main()
