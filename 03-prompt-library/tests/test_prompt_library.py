from pathlib import Path

import pytest

from prompt_library.cli import main
from prompt_library.library import PromptError, check_library, load_library, parse

PROMPTS = Path(__file__).parent.parent / "prompts"

VALID = """---
name: sample
description: Sample prompt.
variables: code
---

## Before

Fix this.

## Prompt

<code>
{{code}}
</code>

## Example input

Some code.

## Example output

Some answer.
"""


def test_every_prompt_in_the_library_is_valid():
    assert check_library(PROMPTS) == []
    assert set(load_library(PROMPTS)) == {"csharp-code-review", "explain-legacy-code", "xunit-tests"}


def test_render_fills_every_placeholder():
    template = load_library(PROMPTS)["csharp-code-review"]

    text = template.render({"context": "Checkout service.", "code": "public class Cart { }"})

    assert "<context>\nCheckout service.\n</context>" in text
    assert "public class Cart { }" in text
    assert "{{" not in text


def test_render_does_not_expand_braces_inside_values():
    code = 'var json = $"{{\\"id\\": {id}}}"; // {{code}}'

    text = parse(VALID).render({"code": code})

    assert code in text


def test_render_rejects_missing_or_blank_value():
    template = parse(VALID)

    with pytest.raises(PromptError, match="missing value for code"):
        template.render({})
    with pytest.raises(PromptError, match="missing value for code"):
        template.render({"code": "   "})


def test_render_rejects_unknown_variable():
    with pytest.raises(PromptError, match="unknown variable language"):
        parse(VALID).render({"code": "x", "language": "C#"})


def test_parse_rejects_placeholder_not_declared():
    text = VALID.replace("{{code}}", "{{code}}\n{{context}}")

    with pytest.raises(PromptError, match="not declared in variables: context"):
        parse(text)


def test_parse_rejects_declared_variable_never_used():
    text = VALID.replace("variables: code", "variables: code, rules")

    with pytest.raises(PromptError, match="never used: rules"):
        parse(text)


def test_parse_rejects_missing_section():
    text = VALID.replace("## Example output\n\nSome answer.\n", "")

    with pytest.raises(PromptError, match="Example output"):
        parse(text)


def test_parse_accepts_windows_line_endings():
    template = parse(VALID.replace("\n", "\r\n"))

    assert template.variables == ("code",)


def test_heading_inside_code_fence_does_not_start_a_section():
    text = VALID.replace("Some answer.", "```markdown\n## Not a section\n```")

    sections = parse(text).sections

    assert "Not a section" not in sections
    assert "## Not a section" in sections["Example output"]


def test_cli_render_reads_value_from_file(tmp_path, capsys):
    (tmp_path / "sample.md").write_text(VALID, encoding="utf-8")
    source = tmp_path / "Cart.cs"
    source.write_text("public class Cart { }", encoding="utf-8")

    exit_code = main(["--prompts", str(tmp_path), "render", "sample", "--var", f"code=@{source}"])

    assert exit_code == 0
    assert "public class Cart { }" in capsys.readouterr().out


def test_cli_check_reports_invalid_file(tmp_path, capsys):
    (tmp_path / "broken.md").write_text(VALID.replace("name: sample", "name: broken")
                                        .replace("{{code}}", "{{source}}"), encoding="utf-8")

    exit_code = main(["--prompts", str(tmp_path), "check"])

    assert exit_code == 1
    assert "broken.md: placeholder not declared in variables: source" in capsys.readouterr().err
