# 03 - prompt-library

Uma biblioteca de prompts reutilizáveis para o dia a dia de quem trabalha com .NET: revisão de código C#, testes xUnit e explicação de código legado. Cada prompt é um arquivo Markdown em `prompts/` com:

- front matter com `name`, `description` e `variables`;
- `## Before`: o pedido vago que todo mundo faz, para comparação;
- `## Prompt`: o prompt de verdade, com `{{placeholders}}` para o que muda a cada uso;
- `## Example input` e `## Example output`: um exemplo de entrada e do tipo de resposta esperada.

Junto vem um utilitário pequeno em Python que valida os arquivos (seções obrigatórias, placeholders declarados e usados) e preenche o prompt para você colar no Claude, no Claude Code ou onde preferir. Não chama nenhuma API, então não precisa de chave.

Post: https://programero.blogspot.com/2026/12/prompt-de-dev-nao-e-pergunta-de-google.html

## Rodando os testes

```bash
docker compose run --rm tests
```

Os testes conferem que todo prompt da pasta é válido e cobrem o preenchimento, os erros de variável e o caso de código com chaves (`{{` em string interpolada de C#), que não pode ser expandido de novo.

## Usando a biblioteca

```bash
docker compose run --rm app list
docker compose run --rm app check
docker compose run --rm app show xunit-tests
docker compose run --rm app render csharp-code-review \
  --var context="Checkout service of an online store." \
  --var code=@samples/InstallmentCalculator.cs
```

`--var nome=@arquivo` lê o valor de um arquivo. As pastas `prompts/` e `samples/` são montadas no container, então dá para editar e testar sem rebuild. Para usar com o seu código, coloque o arquivo em `samples/` (ou monte outra pasta no `docker-compose.yml`).

Sem Docker, com Python instalado: `python -m prompt_library.cli list`.

## Criando um prompt novo

Copie um dos arquivos de `prompts/`, troque o `name` (igual ao nome do arquivo), escreva o `## Before` e o `## Prompt`, declare em `variables` cada placeholder usado e rode `check`. Versione a pasta junto com o projeto: prompt bom é ativo do time, não anotação pessoal.
