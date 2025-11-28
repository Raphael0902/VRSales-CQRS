# API.Ml.Inference

## Visão Geral

O `API.Ml.Inference` é um microserviço C#/.NET cujo único propósito é servir modelos de Machine Learning para inferência em tempo real (ou "online"). Ele atua como a ponte entre os modelos treinados (armazenados em um Model Registry) e os outros serviços da plataforma Storia que precisam de previsões para tomar decisões de negócio.

Por exemplo, no fluxo de automação do Zeebe, um worker pode chamar esta API para obter um score de fraude para um novo pedido antes de decidir se o aprova automaticamente ou o envia para revisão manual.

---

## Arquitetura e Padrões de Design

### 1. Carregamento Dinâmico de Modelos com MLflow

A principal característica deste serviço é sua capacidade de carregar dinamicamente modelos de ML sem a necessidade de um novo deploy.

-   **`IHostedService` (`MlflowModelService`):** Ao iniciar, o serviço executa um processo em background que se conecta à API REST do **MLflow**.
-   **Consulta ao Model Registry:** O serviço consulta o MLflow periodicamente pelo "último" modelo associado a um estágio específico (ex: `"Production"`).
-   **Download do Artefato:** Uma vez que a versão do modelo é identificada, o serviço obtém sua localização no "Artifact Store" (que, no nosso caso, é o MinIO) e faz o download do artefato do modelo (o arquivo `.zip` gerado pelo `API.Ml.Trainer`).
-   **Carregamento em Memória:** O modelo é carregado em memória como um `ITransformer` do ML.NET, e um `PredictionEngine` é criado e mantido em um singleton para uso em todas as requisições de inferência.
-   **Resiliência:** Se o MLflow ou o MinIO estiverem indisponíveis na inicialização, o serviço continuará tentando se conectar em intervalos regulares até conseguir carregar o modelo.

### 2. Health Check Inteligente

A API expõe um endpoint `/health` que faz mais do que apenas informar se o serviço está rodando. Ele também informa o **estado do modelo**:

-   **503 Service Unavailable:** Se o modelo ainda não foi carregado, o health check retorna um status 503, indicando que o serviço está "degradado" e ainda não está pronto para servir predições.
-   **200 OK:** Uma vez que o modelo é carregado com sucesso, o health check retorna 200 OK, junto com a versão do modelo que está atualmente em memória.

Isso permite que sistemas de orquestração (como Kubernetes) e consumidores da API saibam exatamente quando o serviço está pronto para operar.

---

## Endpoints da API

-   `GET /health`:
    -   Retorna o status de saúde do serviço, incluindo se o modelo de ML está carregado e qual a sua versão.

-   `POST /v1/predict/fraud`:
    -   Recebe um payload JSON com os dados de entrada para a predição (ex: `OrderData`).
    -   Usa o `PredictionEngine` carregado em memória para executar a inferência.
    -   Retorna a predição (ex: `FraudPrediction`), que geralmente inclui um score de probabilidade e o rótulo previsto.
    -   Se o modelo não estiver carregado, retorna 503.

---

## Configuração

Este serviço depende inteiramente de variáveis de ambiente para sua configuração, alinhando-se com as melhores práticas de doze fatores para aplicações em contêineres.

-   `MLFLOW_TRACKING_URI`: A URL do servidor MLflow (ex: `http://mlflow:5000`).
-   `MLFLOW_S3_ENDPOINT_URL`: A URL do Artifact Store, que é o MinIO (ex: `http://minio:9000`).
-   `AWS_ACCESS_KEY_ID`: A chave de acesso para o MinIO.
-   `AWS_SECRET_ACCESS_KEY`: A chave secreta para o MinIO.

Se estas variáveis não forem fornecidas, o serviço usará valores padrão adequados para um ambiente de desenvolvimento local com `docker-compose`.
