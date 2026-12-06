"""Load, check and render prompt templates stored as Markdown files."""

from __future__ import annotations

import re
from dataclasses import dataclass
from pathlib import Path

PLACEHOLDER = re.compile(r"\{\{\s*([a-z_][a-z0-9_]*)\s*\}\}")
REQUIRED_FIELDS = ("name", "description", "variables")
REQUIRED_SECTIONS = ("Before", "Prompt", "Example input", "Example output")


class PromptError(Exception):
    """Raised when a prompt file is malformed or cannot be rendered."""


@dataclass(frozen=True)
class PromptTemplate:
    name: str
    description: str
    variables: tuple[str, ...]
    sections: dict[str, str]

    @property
    def body(self) -> str:
        return self.sections["Prompt"]

    def placeholders(self) -> set[str]:
        return set(PLACEHOLDER.findall(self.body))

    def render(self, values: dict[str, str]) -> str:
        missing = [v for v in self.variables if not values.get(v, "").strip()]
        if missing:
            raise PromptError(f"{self.name}: missing value for {', '.join(missing)}")
        unknown = sorted(set(values) - set(self.variables))
        if unknown:
            raise PromptError(f"{self.name}: unknown variable {', '.join(unknown)}")
        # Single pass: braces inside the inserted code (C# has plenty) are never expanded.
        return PLACEHOLDER.sub(lambda match: values[match.group(1)].strip(), self.body)


def parse(text: str) -> PromptTemplate:
    text = text.replace("\r\n", "\n")  # files checked out on Windows
    if not text.startswith("---\n"):
        raise PromptError("file must start with front matter (---)")
    header, closed, content = text[4:].partition("\n---\n")
    if not closed:
        raise PromptError("front matter is not closed with ---")

    meta = _parse_front_matter(header)
    missing = [f for f in REQUIRED_FIELDS if not meta.get(f)]
    if missing:
        raise PromptError(f"front matter is missing {', '.join(missing)}")

    sections = _split_sections(content)
    absent = [s for s in REQUIRED_SECTIONS if not sections.get(s)]
    if absent:
        raise PromptError(f"missing or empty section: {', '.join(absent)}")

    variables = tuple(v.strip() for v in meta["variables"].split(",") if v.strip())
    template = PromptTemplate(meta["name"], meta["description"], variables, sections)
    _check_placeholders(template)
    return template


def _parse_front_matter(header: str) -> dict[str, str]:
    meta = {}
    for line in header.splitlines():
        if line.strip():
            key, _, value = line.partition(":")
            meta[key.strip()] = value.strip()
    return meta


def _split_sections(content: str) -> dict[str, str]:
    sections: dict[str, list[str]] = {}
    current = None
    in_fence = False
    for line in content.splitlines():
        if line.startswith("```"):
            in_fence = not in_fence
        if not in_fence and line.startswith("## "):
            current = line[3:].strip()
            sections[current] = []
        elif current is not None:
            sections[current].append(line)
    return {title: "\n".join(lines).strip() for title, lines in sections.items()}


def _check_placeholders(template: PromptTemplate) -> None:
    used = template.placeholders()
    declared = set(template.variables)
    if undeclared := sorted(used - declared):
        raise PromptError(f"placeholder not declared in variables: {', '.join(undeclared)}")
    if unused := sorted(declared - used):
        raise PromptError(f"variable declared but never used: {', '.join(unused)}")


def load(path: Path) -> PromptTemplate:
    try:
        template = parse(path.read_text(encoding="utf-8"))
    except PromptError as error:
        raise PromptError(f"{path.name}: {error}") from error
    if template.name != path.stem:
        raise PromptError(f"{path.name}: name '{template.name}' does not match the file name")
    return template


def load_library(folder: Path) -> dict[str, PromptTemplate]:
    return {t.name: t for t in (load(p) for p in sorted(folder.glob("*.md")))}


def check_library(folder: Path) -> list[str]:
    errors = []
    for path in sorted(folder.glob("*.md")):
        try:
            load(path)
        except PromptError as error:
            errors.append(str(error))
    return errors
