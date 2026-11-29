"""Command line entry point: python -m token_budget.cli <path>."""

import argparse
import sys
from pathlib import Path

from .counter import ClaudeTokenCounter
from .report import BudgetReport, build_report
from .scanner import find_source_files


def format_report(report: BudgetReport, top: int) -> str:
    lines = [f"{'tokens':>10}  file"]
    lines += [f"{f.tokens:>10,}  {f.path}" for f in report.largest(top)]
    lines.append("")
    lines.append(f"files counted:    {len(report.files)}")
    lines.append(f"total tokens:     {report.total_tokens:,}")
    lines.append(f"available budget: {report.available_tokens:,} "
                 f"({report.context_window:,} window - {report.reserved_tokens:,} reserved)")
    lines.append(f"budget used:      {report.usage_percent:.1f}%")
    lines.append("fits in context:  " + ("yes" if report.fits else "no, pick the files that matter"))
    return "\n".join(lines)


def main(argv: list[str] | None = None, client=None) -> int:
    parser = argparse.ArgumentParser(description="How much of a codebase fits in Claude's context window.")
    parser.add_argument("path", type=Path)
    parser.add_argument("--model", default="claude-sonnet-5-5")
    parser.add_argument("--context-window", type=int, default=1_000_000)
    parser.add_argument("--reserve", type=int, default=64_000,
                        help="tokens kept free for instructions, conversation and the answer")
    parser.add_argument("--top", type=int, default=10)
    args = parser.parse_args(argv)

    if client is None:
        import anthropic  # reads ANTHROPIC_API_KEY from the environment
        client = anthropic.Anthropic()

    files = find_source_files(args.path)
    if not files:
        print("no source files found", file=sys.stderr)
        return 1

    report = build_report(files, ClaudeTokenCounter(client, args.model),
                          args.context_window, args.reserve)
    print(format_report(report, args.top))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
