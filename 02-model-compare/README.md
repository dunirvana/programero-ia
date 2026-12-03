# 02 - model-compare

Manda o mesmo pedido para modelos diferentes da Claude (por padrão Haiku, Sonnet e Opus) e mostra, lado a lado, o tempo de resposta, os tokens de entrada e de saída, quanto da saída foi raciocínio (thinking) e o custo estimado em dólar. As respostas ficam salvas em `answers/`, uma por modelo, para você comparar a qualidade.

Post: https://programero.blogspot.com/2026/12/haiku-sonnet-ou-opus-qual-modelo-usar.html

## Rodando os testes

Os testes usam um cliente falso e um relógio falso, então não precisam de chave nem de rede:

```bash
docker compose run --rm tests
```

## Rodando com a sua chave

1. Copie `.env.example` para `.env` e coloque a sua `ANTHROPIC_API_KEY`.
2. Escolha um dos pedidos em `tasks/` (ou crie o seu) e rode:

```bash
docker compose run --rm app tasks/simple-regex.md
docker compose run --rm app tasks/refactor.md --effort low
docker compose run --rm app tasks/architecture.md --models claude-sonnet-5-5 claude-opus-5-5 --effort high
```

- `--models`: quais modelos comparar (os que têm preço em `model_compare/pricing.py`).
- `--effort`: `low`, `medium`, `high`, `xhigh` ou `max`. Sem ele, cada modelo usa o próprio padrão.
- `--max-tokens`: teto de saída, somando raciocínio e resposta (padrão 8000).

## Custo

Cada execução faz uma chamada por modelo. Com os três pedidos de exemplo e os modelos padrão, uma rodada custa poucos centavos de dólar; o Opus com esforço alto em `architecture.md` é o que mais pesa, porque o raciocínio é cobrado como saída. A tabela de preços está em `model_compare/pricing.py`: confira a página oficial de preços antes de confiar nos totais, porque os valores mudam.
