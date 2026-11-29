"""Finds source files worth sending to a model."""

from dataclasses import dataclass
from pathlib import Path

DEFAULT_EXTENSIONS = {".cs", ".csproj", ".py", ".ts", ".js", ".sql", ".json", ".md", ".yml", ".yaml"}
IGNORED_DIRS = {".git", "bin", "obj", "node_modules", ".venv", "venv", "__pycache__", "dist", "build"}
MAX_FILE_BYTES = 512_000


@dataclass(frozen=True)
class SourceFile:
    path: Path
    content: str


def find_source_files(root: Path, extensions: set[str] = DEFAULT_EXTENSIONS) -> list[SourceFile]:
    files = []
    for path in sorted(root.rglob("*")):
        if not path.is_file() or path.suffix.lower() not in extensions:
            continue
        if any(part in IGNORED_DIRS for part in path.relative_to(root).parts):
            continue
        if path.stat().st_size > MAX_FILE_BYTES:
            continue
        try:
            content = path.read_text(encoding="utf-8")
        except UnicodeDecodeError:
            continue
        files.append(SourceFile(path=path.relative_to(root), content=content))
    return files
