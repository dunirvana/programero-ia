"""Command line entry point: python -m model_compare.cli tasks/refactor.md."""

import argparse
import sys
from pathlib import Path

from .pricing import PRICING
from .runner import RunResult, compare

DEFAULT_MODELS = ["claude-haiku-5-5", "claude-sonnet-5-5", "claude-opus-5-5"]
EFFORT_LEVELS = ["low", "medium", "high", "xhigh", "max"]


def format_table(results: list[RunResult]) -> str:
    lines = [f"{'model':<20}{'effort':>8}{'seconds':>9}{'input':>8}{'output':>8}{'thinking':>10}{'cost US$':>11}"]
    for r in results:
        lines.append(f"{r.model:<20}{r.effort or 'default':>8}{r.seconds:>9.1f}{r.input_tokens:>8,}"
                     f"{r.output_tokens:>8,}{r.thinking_tokens:>10,}{r.cost:>11.5f}")
    return "\n".join(lines)


def write_answers(results: list[RunResult], folder: Path) -> None:
    folder.mkdir(parents=True, exist_ok=True)
    for r in results:
        (folder / f"{r.model}.md").write_text(r.text, encoding="utf-8")


def main(argv: list[str] | None = None, client=None) -> int:
    parser = argparse.ArgumentParser(description="Send the same prompt to several Claude models and compare them.")
    parser.add_argument("prompt_file", type=Path)
    parser.add_argument("--models", nargs="+", default=DEFAULT_MODELS, choices=sorted(PRICING))
    parser.add_argument("--effort", choices=EFFORT_LEVELS, help="omit to use each model's default")
    parser.add_argument("--max-tokens", type=int, default=8_000)
    parser.add_argument("--out", type=Path, default=Path("answers"),
                        help="folder where each model's answer is saved for side-by-side reading")
    args = parser.parse_args(argv)

    prompt = args.prompt_file.read_text(encoding="utf-8").strip()
    if not prompt:
        print("prompt file is empty", file=sys.stderr)
        return 1

    if client is None:
        import anthropic  # reads ANTHROPIC_API_KEY from the environment
        client = anthropic.Anthropic()

    results = compare(client, args.models, prompt, args.effort, args.max_tokens)
    print(format_table(results))
    write_answers(results, args.out)
    print(f"\nanswers saved to {args.out}/")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
