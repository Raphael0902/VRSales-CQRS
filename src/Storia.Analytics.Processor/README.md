# Storia.Analytics.Processor

## Visão Geral

O `Storia.Analytics.Processor` é um serviço de background (.NET Worker Service) que atua como o motor de ETL (Extract, Transform, Load) para o plano analítico da plataforma Storia. Sua função principal é consumir o fluxo de eventos de domínio do Kafka, transformá-los em modelos estruturados e otimizados para análise, e carregá-los no Data Warehouse (ClickHouse).

Este serviço é o coração do pipeline de dados analíticos, garantindo que os dados brutos do sistema transacional sejam convertidos em insights valiosos de forma eficiente e resiliente.

---

## Arquitetura e Padrões de Design

A arquitetura do `Storia.Analytics.Processor` foi projetada para alta taxa de transferência (high-throughput), resiliência e manutenibilidade.

### 1. Pipeline de Consumo Desacoplado com `System.Threading.Channels`

Para evitar que a velocidade de consumo do Kafka seja atrelada à velocidade de escrita no banco de dados (que é uma operação de I/O mais lenta), o serviço utiliza um padrão de produtor/consumidor em memória com `System.Threading.Channels`.

-   **O Produtor (`ConsumeFromKafka`):** Um `Task` de longa duração é responsável exclusivamente por consumir mensagens do Kafka o mais rápido possível e escrevê-las em um `Channel` em memória. Este `Channel` atua como um buffer.
-   **O Consumidor (`ProcessBatches`):** Um segundo `Task` lê as mensagens do `Channel`. Esta separação permite que o consumidor processe as mensagens em lotes (`batches`), o que é crucial para a performance de escrita em bancos de dados colunares como o ClickHouse.

Este desacoplamento proporciona **back-pressure** natural: se o processador não consegue acompanhar, o `Channel` (que é limitado em tamanho) ficará cheio, e o `Task` do Kafka irá pausar o consumo, evitando o consumo excessivo de memória.

### 2. Processamento em Lote (Batch Processing)

O `Task` de processamento não opera em uma única mensagem de cada vez. Ele aguarda até que um dos seguintes critérios seja atendido:
-   O lote atinge um tamanho máximo pré-definido (ex: 1000 mensagens).
-   Um tempo limite (`timeout`) é atingido (ex: 5 segundos).

Processar em lotes e usar a funcionalidade de `ClickHouseBulkCopy` para inserção em massa é ordens de magnitude mais performático do que inserir uma linha de cada vez.

### 3. Resiliência com Dead-Letter Queue (DLQ)

Mensagens malformadas ou que causam erros de desserialização (conhecidas como "poison pills") não devem parar todo o pipeline.

-   **`IDlqService`:** O serviço utiliza uma abstração para lidar com mensagens falhas.
-   **`KafkaDlqService`:** A implementação concreta publica a mensagem original, junto com os detalhes da exceção, em um tópico Kafka separado (`storia.analytics.events.dlq`).
-   Isso garante que o pipeline principal continue a operar, enquanto as mensagens problemáticas podem ser analisadas e reprocessadas posteriormente, sem perda de dados.

### 4. Camada de Transformação (`EventHydrator`)

O serviço separa a lógica de transformação em uma classe dedicada, o `EventHydrator`.

-   **Responsabilidade:** Este serviço recebe um lote de eventos e, com base no `EventType`, os transforma nos modelos de destino (ex: `FactSale`, `DimProduct`).
-   **Extensibilidade:** Para suportar a transformação de um novo tipo de evento, basta adicionar um novo `case` no `switch` dentro do `EventHydrator`. Eventos sem uma transformação específica são simplesmente ignorados (mas ainda são salvos na tabela `events_raw`).

---

## Fluxo de Dados

O fluxo de uma mensagem através do serviço é o seguinte:

1.  `ConsumeFromKafka` lê a `ConsumeResult` do Kafka.
2.  A `ConsumeResult` é escrita no `Channel` em memória.
3.  `ProcessBatches` lê um lote de `ConsumeResult`s do `Channel`.
4.  O lote é desserializado para `AnalyticsEventEnvelope`. Mensagens que falham são enviadas para a `IDlqService`.
5.  O lote de envelopes válidos é passado para o `EventHydrator`.
6.  O `EventHydrator` retorna listas de modelos transformados (ex: `List<FactSale>`, `List<RawEventDto>`).
7.  O `IAnalyticsRepository` é chamado para cada lista, executando uma inserção em massa (`BulkInsert`) no ClickHouse.
8.  **Apenas se a inserção no banco de dados for bem-sucedida**, o offset do Kafka para o lote inteiro é comitado. Se a inserção falhar, o offset não é comitado, e o lote inteiro será reprocessado na próxima vez que o serviço iniciar, garantindo a consistência dos dados.

---

## Configuração

As configurações principais para este serviço estão em `appsettings.json`.

```json
{
  "ConnectionStrings": {
    "ClickHouse": "Host=clickhouse;Protocol=http;Port=8123;Database=storia"
  },
  "Kafka": {
    "BootstrapServers": "kafka:9092",
    "GroupId": "storia-analytics-processor-group"
  }
}
```

-   `ConnectionStrings:ClickHouse`: A string de conexão para o ClickHouse.
-   `Kafka:BootstrapServers`: Os endereços dos brokers Kafka.
-   `Kafka:GroupId`: O ID do grupo de consumidores. Todos os instances deste serviço devem usar o mesmo ID para coordenar o consumo do tópico.
