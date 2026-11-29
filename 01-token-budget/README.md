# 01 - token-budget

Script em Python que percorre uma pasta de código, conta os tokens de cada arquivo com o endpoint de contagem de tokens da Claude API e mostra quanto do projeto cabe na janela de contexto, já descontando uma reserva para instruções, conversa e resposta.

Post: https://programero.blogspot.com/2026/11/o-que-acontece-quando-voce-manda-um-prompt.html

## Rodando os testes

Os testes usam um cliente falso, então não precisam de chave nem de rede:

```bash
docker compose run --rm tests
```

## Rodando com a sua chave

1. Copie `.env.example` para `.env` e coloque a sua `ANTHROPIC_API_KEY`.
2. Aponte `PROJECT_PATH` para a pasta que quer medir e rode o serviço `app`:

```bash
PROJECT_PATH=/caminho/do/seu/projeto docker compose run --rm app
```

Opções úteis (passe depois de `/code`):

```bash
PROJECT_PATH=../meu-erp docker compose run --rm app /code --model claude-opus-5-5 --reserve 100000 --top 20
```

## Custo

O endpoint de contagem de tokens é gratuito; ele só tem limite de requisições por minuto, separado do limite de criação de mensagens. O script faz uma chamada por arquivo, então um projeto com milhares de arquivos pode bater nesse limite.

A contagem é uma estimativa e muda conforme o modelo: modelos mais novos usam um tokenizador diferente, então meça com o modelo que você vai usar de verdade.
