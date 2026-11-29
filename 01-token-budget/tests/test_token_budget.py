from pathlib import Path
from types import SimpleNamespace

import pytest

from token_budget.cli import main
from token_budget.counter import ClaudeTokenCounter, as_message
from token_budget.report import build_report
from token_budget.scanner import SourceFile, find_source_files


class FakeMessages:
    """Stands in for client.messages: roughly 1 token per 4 characters."""

    def __init__(self):
        self.calls = []

    def count_tokens(self, model, messages):
        self.calls.append({"model": model, "messages": messages})
        return SimpleNamespace(input_tokens=len(messages[0]["content"]) // 4)


class FakeClient:
    def __init__(self):
        self.messages = FakeMessages()


class FixedCounter:
    def __init__(self, tokens_by_path):
        self._tokens = tokens_by_path

    def count(self, file):
        return self._tokens[file.path.as_posix()]


@pytest.fixture
def sample_project(tmp_path: Path) -> Path:
    (tmp_path / "src").mkdir()
    (tmp_path / "src" / "OrderService.cs").write_text("public class OrderService { }", encoding="utf-8")
    (tmp_path / "src" / "billing.py").write_text("def total(items):\n    return sum(items)\n", encoding="utf-8")
    (tmp_path / "bin").mkdir()
    (tmp_path / "bin" / "Generated.cs").write_text("// build output", encoding="utf-8")
    (tmp_path / "logo.png").write_bytes(b"\x89PNG")
    return tmp_path


def test_scanner_skips_build_folders_and_unknown_extensions(sample_project):
    paths = [f.path.as_posix() for f in find_source_files(sample_project)]

    assert paths == ["src/OrderService.cs", "src/billing.py"]


def test_scanner_skips_files_that_are_not_utf8(tmp_path):
    (tmp_path / "legacy.cs").write_bytes(b"\xff\xfe\x00broken")

    assert find_source_files(tmp_path) == []


def test_message_wraps_file_with_its_path():
    message = as_message(SourceFile(Path("src/App.cs"), "class App {}"))

    assert message["role"] == "user"
    assert message["content"].startswith('<file path="src/App.cs">')
    assert "class App {}" in message["content"]


def test_claude_counter_sends_model_and_file_to_endpoint():
    client = FakeClient()
    counter = ClaudeTokenCounter(client, "claude-sonnet-5-5")

    tokens = counter.count(SourceFile(Path("a.py"), "x" * 400))

    assert tokens > 100
    assert client.messages.calls[0]["model"] == "claude-sonnet-5-5"
    assert "x" * 400 in client.messages.calls[0]["messages"][0]["content"]


def test_report_sums_tokens_and_checks_budget():
    files = [SourceFile(Path("a.cs"), ""), SourceFile(Path("b.cs"), "")]
    counter = FixedCounter({"a.cs": 600, "b.cs": 300})

    report = build_report(files, counter, context_window=1_000, reserved_tokens=200)

    assert report.total_tokens == 900
    assert report.available_tokens == 800
    assert not report.fits
    assert report.usage_percent == pytest.approx(112.5)
    assert [f.path for f in report.largest(1)] == ["a.cs"]


def test_report_rejects_reserve_bigger_than_window():
    with pytest.raises(ValueError):
        build_report([], FixedCounter({}), context_window=100, reserved_tokens=100)


def test_cli_prints_summary_with_fake_client(sample_project, capsys):
    client = FakeClient()

    exit_code = main([str(sample_project), "--context-window", "200000", "--reserve", "10000"], client=client)

    output = capsys.readouterr().out
    assert exit_code == 0
    assert "files counted:    2" in output
    assert "fits in context:  yes" in output
    assert len(client.messages.calls) == 2


def test_cli_returns_error_when_folder_has_no_source(tmp_path):
    assert main([str(tmp_path)], client=FakeClient()) == 1
