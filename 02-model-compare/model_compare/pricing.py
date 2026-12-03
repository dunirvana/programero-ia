"""Per-model prices used to turn token usage into dollars."""

from dataclasses import dataclass

MILLION = 1_000_000


@dataclass(frozen=True)
class Price:
    input_per_mtok: float
    output_per_mtok: float


@dataclass(frozen=True)
class ModelPricing:
    standard: Price
    # Some models charge more when the prompt crosses a size threshold.
    long_prompt: Price | None = None
    long_prompt_threshold: int | None = None

    def price_for(self, input_tokens: int) -> Price:
        if self.long_prompt and input_tokens > self.long_prompt_threshold:
            return self.long_prompt
        return self.standard


# USD per million tokens, from the official pricing page. Prices change: check before trusting the totals.
PRICING: dict[str, ModelPricing] = {
    "claude-haiku-5-5": ModelPricing(Price(0.10, 0.50), long_prompt=Price(0.50, 2.50),
                                     long_prompt_threshold=100_000),
    "claude-sonnet-5-5": ModelPricing(Price(2.00, 10.00)),
    "claude-opus-5-5": ModelPricing(Price(4.00, 20.00)),
    "claude-fable-5-2": ModelPricing(Price(8.00, 40.00)),
}


def cost_usd(model: str, input_tokens: int, output_tokens: int) -> float:
    """Output tokens already include thinking tokens, which are billed at the output rate."""
    if model not in PRICING:
        raise KeyError(f"no price configured for {model}")
    price = PRICING[model].price_for(input_tokens)
    return (input_tokens * price.input_per_mtok + output_tokens * price.output_per_mtok) / MILLION
