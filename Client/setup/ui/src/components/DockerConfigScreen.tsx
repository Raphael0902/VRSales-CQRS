import React, { useState } from 'react';
import '../App.css';
import { Screen } from '../App';
import { GenerateDockerCompose } from '../../wailsjs/go/main/Application';

interface Props {
    onNavigate: (screen: Screen) => void;
}

const services = [
    {
        id: 'zeebe',
        name: 'Camunda Zeebe (Workflow Engine)',
        description: 'Orquestra processos de negócios complexos. Alternativa Nativa: Processamento Síncrono / Eventos Simples.',
        enabled: false,
    },
    {
        id: 'elasticsearch',
        name: 'Elasticsearch',
        description: 'Realiza buscas textuais avançadas e indexação de logs. Alternativa Nativa: Busca SQL.',
        enabled: false,
    },
    {
        id: 'redis',
        name: 'Redis',
        description: 'Cache distribuído para sessões e queries. Alternativa Nativa: In-Memory Cache (RAM).',
        enabled: false,
    },
    {
        id: 'rabbitmq',
        name: 'RabbitMQ',
        description: 'Barramento de mensagens para comunicação assíncrona. Alternativa Nativa: Processamento em Memória.',
        enabled: false,
    },
    {
        id: 'vault',
        name: 'HashiCorp Vault',
        description: 'Gerenciamento de chaves de criptografia. Alternativa Nativa: Configuração Local / Variáveis de Ambiente.',
        enabled: false,
    },
    {
        id: 'clickhouse_kafka',
        name: 'ClickHouse + Kafka',
        description: 'Processamento de dados em massa para analytics. Alternativa Nativa: Consultas diretas ao banco de dados.',
        enabled: false,
    },
];

function DockerConfigScreen({ onNavigate }: Props) {
    const [serviceConfig, setServiceConfig] = useState(services);
    const [isBuilding, setIsBuilding] = useState(false);

    const toggleService = (id: string) => {
        setServiceConfig(prevConfig =>
            prevConfig.map(service =>
                service.id === id ? { ...service, enabled: !service.enabled } : service
            )
        );
    };

    const handleBuild = () => {
        setIsBuilding(true);
        const selectedServices = serviceConfig
            .filter(service => service.enabled)
            .map(service => service.id);

        GenerateDockerCompose(selectedServices)
            .then(() => {
                alert('docker-compose.generated.yml created successfully in the build directory!');
                setIsBuilding(false);
            })
            .catch(error => {
                alert(`Error generating file: ${error}`);
                setIsBuilding(false);
            });
    };

    return (
        <div id="App" className="docker-config">
            <h1>Configure Docker Images</h1>
            <p>Select the services you want to include:</p>
            <div className="service-list">
                {serviceConfig.map(service => (
                    <div key={service.id} className="service-item">
                        <div className="service-info">
                            <h3>{service.name}</h3>
                            <p>{service.description}</p>
                        </div>
                        <label className="switch">
                            <input
                                type="checkbox"
                                checked={service.enabled}
                                onChange={() => toggleService(service.id)}
                                disabled={isBuilding}
                            />
                            <span className="slider round"></span>
                        </label>
                    </div>
                ))}
            </div>
            <div className="button-container">
                <button className="btn" onClick={() => onNavigate('main')} disabled={isBuilding}>
                    Back
                </button>
                <button className="btn" onClick={handleBuild} disabled={isBuilding}>
                    {isBuilding ? 'Building...' : 'Build'}
                </button>
            </div>
        </div>
    );
}

export default DockerConfigScreen;
