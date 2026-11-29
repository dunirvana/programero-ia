"""Token counting backed by the Claude token counting endpoint."""

from typing import Protocol

from .scanner import SourceFile


class TokenCounter(Protocol):
    def count(self, file: SourceFile) -> int: ...


def as_message(file: SourceFile) -> dict:
    # Same shape you would use to paste a file into a real prompt.
    text = f'<file path="{file.path.as_posix()}">\n{file.content}\n</file>'
    return {"role": "user", "content": text}


class ClaudeTokenCounter:
    def __init__(self, client, model: str):
        self._client = client
        self._model = model

    def count(self, file: SourceFile) -> int:
        response = self._client.messages.count_tokens(
            model=self._model,
            messages=[as_message(file)],
        )
        return response.input_tokens
