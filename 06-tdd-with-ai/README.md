# 06 - tdd-with-ai

Cálculo de multa e juros de uma fatura em atraso, feito com TDD: a lista de cenários e os testes vêm antes, e a implementação é guiada por eles. O histórico do Git desta pasta mostra cada etapa num commit:

```bash
git log --oneline --reverse -- 06-tdd-with-ai
```

| Etapa | Commit | O que entra |
|-------|--------|-------------|
| Vermelho | `test: add late fee rules as failing tests` | lista de cenários, testes e só a assinatura de `LateFeeCalculator` |
| Verde | `feat: implement late fee calculator` | a implementação, sem tocar em `tests/` |
| Verificar | `test: add late fee invariants` | testes de propriedades que a implementação não conhecia |

O primeiro commit falha de propósito: todos os testes param em `NotImplementedException`. A pasta `workflow/` tem o prompt de cada etapa.

Regras:

- pagamento até o vencimento não tem encargos;
- vencimento em fim de semana ou feriado pode ser pago no próximo dia útil sem encargos;
- em atraso: multa única de 2% e juros simples de 1% ao mês, cobrados por dia (mês de 30 dias) desde o vencimento original;
- multa e juros são arredondados para centavos separadamente, com meio centavo para cima;
- valor zero ou negativo é recusado.

As taxas são do exemplo. Confira as do seu contrato antes de reaproveitar.

Post: https://programero.blogspot.com/2026/12/tdd-com-ia-testes-como-contrato.html

## Rodando os testes

```bash
docker compose run --rm tests
```

Os testes não usam chave de API nem internet. Com o SDK do .NET instalado, `dotnet test --project tests/Billing.Tests` também funciona.
