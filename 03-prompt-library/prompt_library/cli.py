"""Command line entry point: python -m prompt_library.cli list | check | show | render."""

from __future__ import annotations

import argparse
import sys
from pathlib import Path

from .library import PromptError, check_library, load_library


def parse_var(raw: str) -> tuple[str, str]:
    """Turn name=value into a pair. A value starting with @ is read from that file."""
    name, sep, value = raw.partition("=")
    if not sep or not name:
        raise PromptError(f"expected name=value, got '{raw}'")
    if value.startswith("@"):
        value = Path(value[1:]).read_text(encoding="utf-8")
    return name.strip(), value


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Reusable prompts kept as Markdown files.")
    parser.add_argument("--prompts", type=Path, default=Path("prompts"), help="folder with the prompt files")
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("list", help="list the prompts")
    commands.add_parser("check", help="validate every prompt file")
    show = commands.add_parser("show", help="print every section of a prompt")
    show.add_argument("name")
    render = commands.add_parser("render", help="fill a prompt and print it, ready to paste")
    render.add_argument("name")
    render.add_argument("--var", action="append", default=[], metavar="NAME=VALUE",
                        help="repeat for each variable; use NAME=@path to read the value from a file")
    args = parser.parse_args(argv)

    try:
        if args.command == "check":
            errors = check_library(args.prompts)
            for error in errors:
                print(error, file=sys.stderr)
            print("ok" if not errors else f"{len(errors)} invalid prompt file(s)")
            return 1 if errors else 0

        library = load_library(args.prompts)
        if args.command == "list":
            for template in library.values():
                print(f"{template.name:<24}{template.description}")
            return 0

        template = library.get(args.name)
        if template is None:
            raise PromptError(f"unknown prompt '{args.name}', try: {', '.join(library)}")
        if args.command == "show":
            for title, text in template.sections.items():
                print(f"## {title}\n\n{text}\n")
            return 0

        values = dict(parse_var(raw) for raw in args.var)
        print(template.render(values))
        return 0
    except (PromptError, OSError) as error:
        print(f"error: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
