# 04 - context-pack

Um utilitário de linha de comando em C# que monta o contexto de uma tarefa para a IA a partir dos arquivos que **você** escolhe:

- cada arquivo vai dentro de `<documents>`, com `<document index="n">`, `<source>` e `<document_content>`;
- os documentos vêm primeiro e a tarefa por último, em `<instructions>` e `<task>`;
- `--plan` acrescenta a instrução de responder com um plano antes de escrever código;
- arquivos sensíveis são recusados (`.env`, certificados, `bin/`, `obj/`, `appsettings.Production.json`, `secrets.json` e conteúdo com senha ou chave privada);
- os arquivos saem sempre na mesma ordem, então a mesma seleção gera o mesmo texto, o que ajuda o prompt caching;
- um relatório no stderr mostra a estimativa de tokens por arquivo e recusa o contexto acima do orçamento (`--max-tokens`, padrão 30.000);
- `--request` imprime o corpo de uma chamada à Messages API, com `cache_control` no bloco dos documentos.

O utilitário não chama nenhuma API, então não precisa de chave. A estimativa de tokens é aproximada (caracteres / 3); para o número exato, use a contagem de tokens mostrada no post 01.

Post: https://programero.blogspot.com/2026/12/engenharia-de-contexto-o-que-mandar-para-a-ia.html

## Rodando os testes

```bash
docker compose run --rm tests
```

## Usando

O serviço `app` já vem configurado com o exemplo da pasta `samples/` (uma API de pedidos e a tarefa de limitar o desconto a 30%):

```bash
docker compose run --rm app
```

Para outros arquivos e tarefas, passe os argumentos depois de `app`:

```bash
docker compose run --rm app --root samples/OrderApi \
  --task "Explain how the discount is calculated." \
  Orders/DiscountPolicy.cs Orders/Order.cs

docker compose run --rm app --root samples/OrderApi --task @samples/tasks/max-discount.md \
  --request @samples/contexts/discount.txt > request.json
```

Opções:

| Opção | O que faz |
|-------|-----------|
| `--root <pasta>` | raiz do projeto; os caminhos dos arquivos são relativos a ela |
| `--task <texto>` ou `--task @arquivo` | a tarefa, em texto ou lida de um arquivo |
| `@lista.txt` | lista de arquivos, um por linha (`#` é comentário) |
| `--plan` | pede um plano numerado antes de qualquer código |
| `--max-tokens <n>` | orçamento estimado; acima dele a saída é recusada |
| `--request` | imprime o JSON da requisição em vez do prompt |

A pasta `samples/` é montada no container, então dá para criar listas e tarefas novas sem rebuild. Para usar no seu projeto, monte a pasta dele no `docker-compose.yml` ou rode sem Docker, com o SDK do .NET: `dotnet run --project src/ContextPack -- --root <pasta> --task "..." arquivos...`.

## Enviando para a API (opcional)

Com a sua chave em `ANTHROPIC_API_KEY`:

```bash
curl https://api.anthropic.com/v1/messages \
  -H "x-api-key: $ANTHROPIC_API_KEY" \
  -H "anthropic-version: 2026-10-21" \
  -H "content-type: application/json" \
  -d @request.json
```

Com o exemplo (cerca de mil tokens de entrada no modelo padrão, `claude-sonnet-5-5`), uma chamada custa bem menos de um centavo de dólar; o que pesa é a resposta. Em `usage`, `cache_creation_input_tokens` e `cache_read_input_tokens` mostram se o cache foi usado. Prompts abaixo do mínimo cacheável do modelo simplesmente não são cacheados, sem erro.
