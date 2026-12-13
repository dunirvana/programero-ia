# 05 - workflow-feature

Uma feature pequena (cancelamento de pedido) numa API ASP.NET Core, feita em etapas: explorar, planejar, implementar e verificar. O histórico do Git desta pasta mostra cada etapa num commit:

```bash
git log --oneline --reverse -- 05-workflow-feature
```

| Etapa | Commit | O que entra |
|-------|--------|-------------|
| Ponto de partida | `feat: add order api baseline for workflow sample` | API de pedidos com `pay` e `ship`, sem cancelamento |
| Explorar e planejar | `docs: add exploration notes and cancellation plan` | `workflow/01-explore.md` e `workflow/02-plan.md` |
| Implementar (regra) | `feat: add order cancellation rule` | `Order.Cancel` e os testes de unidade |
| Implementar (endpoint) | `feat: add cancel order endpoint` | `POST /orders/{id}/cancel` e os testes de endpoint |
| Verificar | `test: cover repeated cancellation through the endpoint` | o teste que faltava e `workflow/04-verify.md` |

A pasta `workflow/` tem os prompts de cada etapa, prontos para adaptar ao seu projeto. Eles não dependem de ferramenta: funcionam no Claude Code, no chat ou em outro assistente que leia arquivos do projeto.

Regras do cancelamento:

- pedidos `Pending` e `Paid` podem ser cancelados; `Shipped` não (retorna 409);
- o motivo é obrigatório (400 sem motivo);
- cancelar um pedido pago registra o estorno do total em `refundAmount`;
- cancelar de novo devolve 200 com o pedido como estava, sem segundo estorno.

Post: https://programero.blogspot.com/2026/12/explorar-planejar-implementar-verificar.html

## Rodando os testes

```bash
docker compose run --rm tests
```

Os testes não usam chave de API nem internet.

## Chamando a API

```bash
docker compose up app
```

Em outro terminal:

```bash
id=$(curl -s -X POST localhost:8080/orders -H "content-type: application/json" \
  -d '{"customerEmail":"ana@example.com","total":250}' | sed 's/.*"id":"\([^"]*\)".*/\1/')

curl -s -X POST localhost:8080/orders/$id/pay
curl -s -X POST localhost:8080/orders/$id/cancel -H "content-type: application/json" \
  -d '{"reason":"Out of stock"}'
```

Os pedidos ficam em memória e somem quando o container para.
