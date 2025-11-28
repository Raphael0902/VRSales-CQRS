# Storia.Analytics.Api

## Visão Geral

O `Storia.Analytics.Api` é um microserviço especializado que serve como a camada de consulta para o plano analítico da plataforma Storia. Sua principal responsabilidade é expor endpoints de API para relatórios OLAP (Online Analytical Processing) complexos e de baixa latência, consultando diretamente o Data Warehouse (DWH) do sistema, que é implementado em ClickHouse.

Este serviço é projetado para ser desacoplado do plano transacional principal (`StorIA-Lite.Api`), garantindo que consultas analíticas pesadas não impactem a performance do sistema principal.

---

## Arquitetura e Padrões de Design

A arquitetura deste serviço é baseada em princípios modernos de design de software para garantir escalabilidade, manutenibilidade e performance.

### 1. CQRS (Command Query Responsibility Segregation) com MediatR

A API adota o padrão CQRS para separar a lógica de consulta da interface da API.

-   **Queries:** Cada endpoint de relatório corresponde a uma `Query` (ex: `GetSalesSummaryQuery`). A query é um objeto imutável que define a requisição.
-   **Handlers:** Para cada `Query`, existe um `Handler` correspondente (ex: `GetSalesSummaryQueryHandler`). O handler contém a lógica para se conectar ao ClickHouse, executar a consulta OLAP otimizada (usando Dapper para performance), e mapear o resultado para um objeto de resposta.
-   **MediatR:** A biblioteca [MediatR](https://github.com/jbogard/MediatR) é utilizada como o dispatcher para enviar as `Queries` para seus respectivos `Handlers`, desacoplando a camada de API da lógica de negócio.

### 2. Pipeline de Cache Genérico (MediatR Pipeline Behavior)

Para maximizar a performance e reduzir a carga no ClickHouse, um mecanismo de cache genérico e reutilizável foi implementado usando um `IPipelineBehavior` do MediatR.

-   **`ICacheableQuery`:** Uma `Query` pode ser marcada como "cacheável" ao implementar esta interface, que define uma `CacheKey` e uma `CacheDuration`.
-   **`CachingPipelineBehavior`:** Este behavior intercepta todas as requisições enviadas via MediatR. Se a requisição implementa `ICacheableQuery`, o behavior primeiro tenta buscar o resultado do cache (configurado para usar Redis).
    -   **Cache Hit:** Se o dado é encontrado no cache, ele é retornado imediatamente, e o `Handler` da query nunca é executado.
    -   **Cache Miss:** Se o dado não está no cache, o behavior chama o `Handler` da query, armazena o resultado no cache, e então retorna o resultado.

Este padrão cria uma camada de cache *write-through* que é transparente para a lógica do handler e pode ser aplicada a qualquer query com o mínimo de esforço.

---

## Como Adicionar um Novo Relatório

O design da API torna a adição de novos relatórios um processo simples e padronizado:

1.  **Definir a Query e o Resultado:**
    -   Crie um novo arquivo em `Features/Reports`, por exemplo, `GetCustomerActivityQuery.cs`.
    -   Dentro deste arquivo, defina o `record` da query (ex: `GetCustomerActivityQuery`) e o `record` do resultado (ex: `Result`).
    -   Se o relatório deve ser cacheado, implemente a interface `ICacheableQuery` na sua query.

2.  **Criar o Handler:**
    -   No mesmo diretório, crie a classe `GetCustomerActivityQueryHandler.cs`.
    -   Esta classe deve implementar `IRequestHandler<GetCustomerActivityQuery, GetCustomerActivityQuery.Result>`.
    -   No método `Handle`, injete o `ClickHouseConnection` e escreva a consulta OLAP necessária para gerar os dados do relatório.

3.  **Expor o Endpoint:**
    -   Em `Program.cs`, adicione um novo endpoint `app.MapGet(...)`.
    -   Dentro do endpoint, injete o `IMediator`, crie uma instância da sua nova query, e envie-a com `await mediator.Send(query)`.

---

## Configuração

As configurações principais para este serviço estão em `appsettings.json`.

```json
{
  "ConnectionStrings": {
    "ClickHouse": "Host=clickhouse;Protocol=http;Port=8123;Database=storia",
    "Redis": "redis:6379"
  }
}
```

-   `ConnectionStrings:ClickHouse`: A string de conexão para o servidor ClickHouse.
-   `ConnectionStrings:Redis`: A string de conexão para o servidor Redis, usado pela camada de cache.
