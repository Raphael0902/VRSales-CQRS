# API.Ml.Trainer

## Visão Geral

O `API.Ml.Trainer` é uma aplicação de console C#/.NET que encapsula o pipeline de treinamento de um modelo de Machine Learning. Este projeto representa o "plano de treinamento offline" do pilar de IA/ML da plataforma Storia.

Sua responsabilidade é executar um processo de ponta a ponta que:
1.  Carrega dados de treinamento de uma fonte (o Data Lake, neste caso MinIO).
2.  Treina um modelo de ML usando o framework ML.NET.
3.  Avalia a performance do modelo.
4.  Registra o modelo treinado, junto com seus parâmetros e métricas, no **MLflow**, que atua como o Model Registry central.

Este processo é tipicamente executado de forma agendada (ex: semanalmente) ou disparado por um gatilho em um ambiente de CI/CD (como Argo Workflows, Kubeflow Pipelines, ou GitHub Actions) para retreinar o modelo com novos dados.

---

## Fluxo do Pipeline de Treinamento

O `Program.cs` orquestra as seguintes etapas em sequência:

1.  **Geração e Upload de Dados (Placeholder):**
    -   Atualmente, o pipeline gera um conjunto de dados de exemplo (`dummy data`) e faz o upload para um bucket no MinIO. Em um cenário real, esta etapa seria substituída pela leitura de dados brutos pré-processados do Data Lake.

2.  **Carregamento dos Dados:**
    -   O serviço se conecta ao MinIO, baixa o arquivo de dados de treinamento para um local temporário, e o carrega em uma `IDataView` do ML.NET.

3.  **Definição do Pipeline e Treinamento:**
    -   Um pipeline do ML.NET é definido, especificando as transformações de features (ex: `Concatenate`) e o algoritmo de treinamento a ser usado (ex: `FastTree`).
    -   O método `pipeline.Fit(dataView)` é chamado para treinar o modelo.

4.  **Avaliação do Modelo:**
    -   O modelo treinado é usado para fazer predições no mesmo conjunto de dados de treinamento, e as métricas de performance (ex: Acurácia, AUC) são calculadas.

5.  **Persistência e Registro no MLflow:**
    -   O modelo treinado é salvo localmente como um arquivo `.zip`.
    -   Uma conexão é feita com o servidor MLflow para:
        -   Criar um "Experimento" e um "Run".
        -   Logar os parâmetros do treinamento (ex: `model_type`).
        -   Logar as métricas de performance (ex: `accuracy`).
        -   Fazer o upload do arquivo `.zip` do modelo como um "Artefato" associado ao "Run".
        -   Criar ou atualizar um "Registered Model", e criar uma nova "Model Version" apontando para o artefato recém-publicado.

Este último passo é o mais crítico, pois torna o modelo treinado detectável e utilizável pelo `API.Ml.Inference`.

---

## Como Executar o Pipeline

O `API.Ml.Trainer` é uma aplicação de console e é projetado para ser executado em um ambiente containerizado.

1.  **Construir a Imagem Docker:**
    ```bash
    docker build -t storia-ml-trainer .
    ```

2.  **Executar o Contêiner:**
    -   A execução requer que as seguintes variáveis de ambiente sejam configuradas para apontar para os serviços de MLOps (MLflow e MinIO).

    ```bash
    docker run --rm \
      -e MLFLOW_TRACKING_URI="http://<mlflow-host>:<port>" \
      -e MLFLOW_S3_ENDPOINT_URL="http://<minio-host>:<port>" \
      -e AWS_ACCESS_KEY_ID="<your-minio-key>" \
      -e AWS_SECRET_ACCESS_KEY="<your-minio-secret>" \
      storia-ml-trainer
    ```

---

## Configuração

Assim como o serviço de inferência, a configuração é feita exclusivamente via variáveis de ambiente.

-   `MLFLOW_TRACKING_URI`: A URL do servidor MLflow.
-   `MLFLOW_S3_ENDPOINT_URL`: A URL do Artifact Store (MinIO).
-   `AWS_ACCESS_KEY_ID`: A chave de acesso para o MinIO.
-   `AWS_SECRET_ACCESS_KEY`: A chave secreta para o MinIO.

Se não fornecidas, o serviço usará valores padrão adequados para um ambiente de desenvolvimento local com `docker-compose`.
