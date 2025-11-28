# Runbook de Operações da API StorIA-LITE

Este documento serve como um guia para diagnosticar e mitigar alertas e incidentes operacionais comuns relacionados à API StorIA-LITE.

## Princípios Fundamentais

- **Correlação Total**: Cada log de evento gerado pela aplicação contém um `TraceId` e um `SpanId`. Use sempre o `TraceId` como seu ponto de partida para qualquer investigação. Ele permite rastrear uma requisição completa através de todos os serviços.
- **Fail-Fast**: A aplicação é projetada para falhar na inicialização se configurações críticas estiverem ausentes ou inválidas. Verifique os logs de startup em caso de falhas de implantação.

---

## Template de Alerta

Use a estrutura a seguir para documentar novos alertas e seus procedimentos de resolução.

### Alerta: [Nome do Alerta]

- **Nível de Severidade**: `Crítico` / `Erro` / `Aviso`
- **Ferramenta de Monitoramento**: `Prometheus` / `Grafana` / `Loki`
- **Métrica/Query do Alerta**: [Ex: `(sum(rate(http_requests_total{status=~"5.*"}[5m])) / sum(rate(http_requests_total[5m]))) > 0.05`]

#### Causa Provável

[Breve descrição das causas mais comuns para este alerta. Ex: "O banco de dados está indisponível", "Um serviço downstream está lento", "Uma nova implantação introduziu um bug".]

#### Passos de Diagnóstico

1.  **Encontre um `TraceId` de Exemplo**:
    -   Vá para o Loki/Grafana e encontre um log de erro recente correspondente ao alerta.
    -   Copie o valor do campo `TraceId` do log. Exemplo de query no Loki: `{app="storia-lite-api"} |= "level=error"`.

2.  **Filtre por `TraceId`**:
    -   Use o `TraceId` copiado para filtrar todos os logs e traces relacionados a essa requisição específica.
    -   **No Loki**: `{app="storia-lite-api"} |= "TraceId=0x123456789abcdef"`
    -   **No Jaeger**: Cole o `TraceId` na caixa de busca da UI do Jaeger.

3.  **Analise a Trilha Completa**:
    -   Analise a visualização do trace no Jaeger. Procure por spans com erros (marcados em vermelho), latências altas ou eventos inesperados.
    -   Leia os logs correspondentes no Loki para obter o contexto detalhado do erro, incluindo stack traces e valores de variáveis.

4.  **Verifique o Status dos Serviços**:
    -   Verifique o endpoint `/health` da API para garantir que seus componentes principais (como o banco de dados) estão saudáveis.

#### Passos de Mitigação

- **Ação Imediata (Curto Prazo)**:
  - [Descreva a ação para restaurar o serviço o mais rápido possível. Ex: "Reiniciar o pod da aplicação", "Realizar rollback da última implantação", "Escalonar o pool de conexões do banco de dados".]

- **Ação de Acompanhamento (Longo Prazo)**:
  - [Descreva as ações para prevenir a recorrência do problema. Ex: "Adicionar mais testes de integração para a funcionalidade X", "Otimizar a query Y", "Criar um novo alerta para monitorar a métrica Z".]

---

## Exemplos de Alertas

### Alerta: Taxa de Erros 5xx Elevada

- **Nível de Severidade**: `Crítico`
- **Ferramenta de Monitoramento**: `Prometheus`
- **Métrica/Query do Alerta**: `(sum(rate(http_requests_total{status=~"5.*"}[5m])) / sum(rate(http_requests_total[5m]))) > 0.05`

#### Causa Provável

- Uma exceção não tratada foi introduzida no código.
- Uma dependência crítica (banco de dados, serviço externo) está indisponível ou retornando erros.
- A aplicação está sobrecarregada (CPU, memória).

#### Passos de Diagnóstico

1.  **Encontre um `TraceId` de Exemplo**:
    -   Vá para o Loki e execute a query: `{app="storia-lite-api"} |= "level=error"`.
    -   Encontre um log com uma exceção e copie o `TraceId`.

2.  **Filtre por `TraceId`**:
    -   Use o `TraceId` para filtrar no Loki e no Jaeger.

3.  **Analise a Trilha Completa**:
    -   No Jaeger, procure o span vermelho que indica onde a exceção foi lançada.
    -   No Loki, leia o log completo do erro para ver o stack trace da exceção. Isso apontará para a linha exata do código que está falhando.

4.  **Verifique o Status dos Serviços**:
    -   Acesse o endpoint `/health` e verifique se o status do banco de dados está `Healthy`.

#### Passos de Mitigação

- **Ação Imediata (Curto Prazo)**:
  - Se o erro foi introduzido por uma nova implantação, realize o **rollback** para a versão estável anterior.
  - Se uma dependência estiver indisponível, investigue e restaure essa dependência.

- **Ação de Acompanhamento (Longo Prazo)**:
  - Crie um ticket de bug com o `TraceId` e os logs de erro completos.
  - Adicione um teste de integração que replique a condição de falha para prevenir regressões futuras.
