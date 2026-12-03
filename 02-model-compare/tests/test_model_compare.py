from types import SimpleNamespace

import pytest

from model_compare.cli import main
from model_compare.pricing import cost_usd
from model_compare.runner import compare, run_once


def fake_response(text, input_tokens, output_tokens, thinking=None):
    details = SimpleNamespace(thinking_tokens=thinking) if thinking is not None else None
    return SimpleNamespace(
        content=[SimpleNamespace(type="thinking", thinking="..."), SimpleNamespace(type="text", text=text)],
        usage=SimpleNamespace(input_tokens=input_tokens, output_tokens=output_tokens,
                              output_tokens_details=details),
    )


class FakeMessages:
    """Stands in for client.messages and records every request."""

    def __init__(self, responses):
        self._responses = responses
        self.requests = []

    def create(self, **request):
        self.requests.append(request)
        return self._responses[request["model"]]


class FakeClient:
    def __init__(self, responses):
        self.messages = FakeMessages(responses)


def fake_clock(*ticks):
    values = iter(ticks)
    return lambda: next(values)


def test_cost_uses_input_and_output_rates():
    # 10k input at $2/MTok + 2k output at $10/MTok
    assert cost_usd("claude-sonnet-5-5", 10_000, 2_000) == pytest.approx(0.04)


def test_haiku_charges_more_above_prompt_threshold():
    short = cost_usd("claude-haiku-5-5", 100_000, 0)
    long = cost_usd("claude-haiku-5-5", 100_001, 0)

    assert short == pytest.approx(0.01)
    assert long == pytest.approx(100_001 * 0.50 / 1_000_000)


def test_unknown_model_has_no_price():
    with pytest.raises(KeyError):
        cost_usd("claude-unknown", 1, 1)


def test_run_once_measures_time_tokens_and_cost():
    client = FakeClient({"claude-opus-5-5": fake_response("done", 1_000, 3_000, thinking=2_500)})

    result = run_once(client, "claude-opus-5-5", "Refactor this", effort="high", clock=fake_clock(10.0, 14.5))

    assert result.seconds == pytest.approx(4.5)
    assert result.thinking_tokens == 2_500
    assert result.text == "done"
    assert result.cost == pytest.approx((1_000 * 4 + 3_000 * 20) / 1_000_000)
    assert client.messages.requests[0]["output_config"] == {"effort": "high"}


def test_run_once_without_effort_keeps_model_default():
    client = FakeClient({"claude-haiku-5-5": fake_response("ok", 50, 20)})

    result = run_once(client, "claude-haiku-5-5", "Hi", clock=fake_clock(0.0, 0.3))

    assert "output_config" not in client.messages.requests[0]
    assert result.thinking_tokens == 0
    assert result.effort is None


def test_compare_sends_same_prompt_to_every_model():
    client = FakeClient({
        "claude-haiku-5-5": fake_response("a", 100, 10),
        "claude-sonnet-5-5": fake_response("b", 100, 40),
    })

    results = compare(client, ["claude-haiku-5-5", "claude-sonnet-5-5"], "Same prompt",
                      clock=fake_clock(0, 1, 1, 3))

    assert [r.model for r in results] == ["claude-haiku-5-5", "claude-sonnet-5-5"]
    assert {r["messages"][0]["content"] for r in client.messages.requests} == {"Same prompt"}


def test_cli_prints_table_and_saves_answers(tmp_path, capsys):
    prompt = tmp_path / "task.md"
    prompt.write_text("Write a regex", encoding="utf-8")
    client = FakeClient({
        "claude-haiku-5-5": fake_response("haiku answer", 30, 200),
        "claude-opus-5-5": fake_response("opus answer", 30, 900, thinking=600),
    })

    exit_code = main([str(prompt), "--models", "claude-haiku-5-5", "claude-opus-5-5",
                      "--effort", "low", "--out", str(tmp_path / "answers")], client=client)

    output = capsys.readouterr().out
    assert exit_code == 0
    assert "claude-opus-5-5" in output and "low" in output
    assert (tmp_path / "answers" / "claude-haiku-5-5.md").read_text(encoding="utf-8") == "haiku answer"


def test_cli_rejects_empty_prompt(tmp_path):
    prompt = tmp_path / "empty.md"
    prompt.write_text("  ", encoding="utf-8")

    assert main([str(prompt)], client=FakeClient({})) == 1
