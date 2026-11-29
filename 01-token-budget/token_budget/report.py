"""Turns per-file token counts into a context budget report."""

from dataclasses import dataclass

from .counter import TokenCounter
from .scanner import SourceFile


@dataclass(frozen=True)
class FileTokens:
    path: str
    tokens: int


@dataclass(frozen=True)
class BudgetReport:
    files: list[FileTokens]
    context_window: int
    reserved_tokens: int

    @property
    def total_tokens(self) -> int:
        return sum(f.tokens for f in self.files)

    @property
    def available_tokens(self) -> int:
        return self.context_window - self.reserved_tokens

    @property
    def usage_percent(self) -> float:
        return 100 * self.total_tokens / self.available_tokens

    @property
    def fits(self) -> bool:
        return self.total_tokens <= self.available_tokens

    def largest(self, top: int) -> list[FileTokens]:
        return sorted(self.files, key=lambda f: f.tokens, reverse=True)[:top]


def build_report(files: list[SourceFile], counter: TokenCounter,
                 context_window: int, reserved_tokens: int) -> BudgetReport:
    if reserved_tokens >= context_window:
        raise ValueError("reserved_tokens must be smaller than context_window")
    counted = [FileTokens(f.path.as_posix(), counter.count(f)) for f in files]
    return BudgetReport(counted, context_window, reserved_tokens)
