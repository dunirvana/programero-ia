"""Sends the same prompt to several models and measures each answer."""

import time
from dataclasses import dataclass
from typing import Callable

from .pricing import cost_usd


@dataclass(frozen=True)
class RunResult:
    model: str
    effort: str | None
    seconds: float
    input_tokens: int
    output_tokens: int
    thinking_tokens: int
    cost: float
    text: str


def answer_text(response) -> str:
    # Thinking blocks are skipped: only the visible answer is kept.
    return "".join(block.text for block in response.content if block.type == "text")


def thinking_tokens(usage) -> int:
    details = getattr(usage, "output_tokens_details", None)
    return getattr(details, "thinking_tokens", None) or 0


def run_once(client, model: str, prompt: str, effort: str | None = None,
             max_tokens: int = 8_000, clock: Callable[[], float] = time.perf_counter) -> RunResult:
    request = {
        "model": model,
        "max_tokens": max_tokens,
        "messages": [{"role": "user", "content": prompt}],
    }
    if effort:
        request["output_config"] = {"effort": effort}

    started = clock()
    response = client.messages.create(**request)
    seconds = clock() - started

    usage = response.usage
    return RunResult(
        model=model,
        effort=effort,
        seconds=seconds,
        input_tokens=usage.input_tokens,
        output_tokens=usage.output_tokens,
        thinking_tokens=thinking_tokens(usage),
        cost=cost_usd(model, usage.input_tokens, usage.output_tokens),
        text=answer_text(response),
    )


def compare(client, models: list[str], prompt: str, effort: str | None = None,
            max_tokens: int = 8_000, clock: Callable[[], float] = time.perf_counter) -> list[RunResult]:
    return [run_once(client, model, prompt, effort, max_tokens, clock) for model in models]
