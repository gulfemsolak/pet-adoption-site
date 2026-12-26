#!/usr/bin/env python3
"""Assemble the PET-59 person sections and coordinator pack into docs/final-report.md."""

from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DOCS = ROOT / "docs"


def read(name: str) -> str:
    return (DOCS / name).read_text(encoding="utf-8").strip() + "\n"


def main() -> None:
    parts = [
        "# Online Pet Adoption Site — Final Project Report",
        "",
        "Course team project · Kanban · Person 4 coordinator pack  ",
        "Assembled: **2026-12-26**  ",
        "Repository: [gulfemsolak/pet-adoption-site](https://github.com/gulfemsolak/pet-adoption-site)  ",
        "Board: [Online Pet Adoption Site](https://aysegulyildizy.atlassian.net/jira/software/projects/PET/boards/1)  ",
        "Release: [`v1.0`](https://github.com/gulfemsolak/pet-adoption-site/releases/tag/v1.0) on `7ab476a`",
        "",
        "This PDF is the single hand-in report. Source sections stay in `docs/` so each owner can still edit their file.",
        "",
        "## Team",
        "",
        "| Person | Name | Report section |",
        "|--------|------|----------------|",
        "| P1 | Gülfem Solak | Delivery and release |",
        "| P2 | Ayşe Yılmaz | Final requirements |",
        "| P3 | Helin Harman | Architecture |",
        "| P4 | Ayşegül Yıldız | Kanban metrics (coordinator) |",
        "| P5 | Said Karahasanoğlu | Tests and evidence index |",
        "",
        "---",
        "",
        "# Part A — Integrated progress (PET-76)",
        "",
        read("integrated-progress-report.md"),
        "---",
        "",
        "# Part B — Person report sections (PET-59)",
        "",
        read("report-and-presentation-draft-pet-59.md"),
        "---",
        "",
        "# Part C — Kanban metrics pack (PET-28)",
        "",
        read("kanban-final-metrics-2026-12-08.md"),
        "Board screenshot: `docs/evidence/kanban-board-2026-12-08.png`",
        "",
        "---",
        "",
        "# Part D — PET-33 mutation check",
        "",
        read("pet-33-mutation-check.md"),
        "---",
        "",
        "# Part E — Evidence map",
        "",
        "- Evidence index: [`EVIDENCE-INDEX.md`](./EVIDENCE-INDEX.md)",
        "- Release notes: [`release-notes-v1.0.md`](./release-notes-v1.0.md)",
        "- SRS: [`SRS.md`](./SRS.md)",
        "- Defect log: [`defect-log.md`](./defect-log.md)",
        "- TDD: [`tdd-evidence.md`](./tdd-evidence.md)",
        "- Fault injection: [`fault-injection.md`](./fault-injection.md)",
        "",
    ]
    out = DOCS / "final-report.md"
    out.write_text("\n".join(parts), encoding="utf-8")
    print(f"wrote {out}")


if __name__ == "__main__":
    main()
