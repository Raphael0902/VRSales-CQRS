# Guia de Scripting da Plataforma

Este guia fornece uma visão geral de como criar e usar scripts para estender a funcionalidade da plataforma.

## Visão Geral

A plataforma de scripting permite que você injete lógica de negócios personalizada em pontos específicos do sistema, conhecidos como "hooks". Você pode escrever scripts em JavaScript (ES5) ou Python.

## Estrutura de um Script

Todo script deve definir uma função chamada `handle`. Esta função recebe um objeto `context`, que contém os dados relevantes para o hook em que o script está sendo executado.

### Exemplo (JavaScript)

```javascript
function handle(context) {
    // Sua lógica aqui
    log.info('Script executado com sucesso!');
    return context;
}
```

### Exemplo (Python)

```python
def handle(context):
    # Sua lógica aqui
    log.info('Script executado com sucesso!')
    return context
```

### Exemplo (Lua)

```lua
function handle(context)
    -- Sua lógica aqui
    log:info('Script executado com sucesso!')
    return context
end
```

## A API Global

Todos os scripts têm acesso a um conjunto de funções globais para interagir com o sistema.

### Log

Você pode registrar mensagens usando o objeto `log` global.

- `log.info(message)`: Registra uma mensagem informativa.
- `log.warn(message)`: Registra um aviso.
- `log.error(message)`: Registra um erro.

*Nota para Lua: Use a sintaxe de método com dois pontos, por exemplo, `log:info('mensagem')`.*

### HTTP

Você pode fazer chamadas HTTP para domínios pré-aprovados usando o objeto `http` global.

- `http.get(url)`: Faz uma requisição GET para a URL especificada e retorna o corpo da resposta como uma string.
- `http.post(url, content)`: Faz uma requisição POST para a URL especificada com o corpo do conteúdo fornecido e retorna o corpo da resposta como uma string.

## O Objeto `context`

O objeto `context` é o principal meio de interação entre seu script e a plataforma. Ele contém os dados que estão sendo processados no momento em que o hook é acionado.

- **Hooks `before:*`**: Em hooks que são executados *antes* de uma operação (por exemplo, `before:CreateItem`), você pode modificar os dados no `context`. O objeto `context` modificado deve ser retornado pela sua função `handle`. Se você não retornar nada, as modificações não serão aplicadas. Se o script falhar ou lançar uma exceção, a operação principal será abortada.

- **Hooks `after:*`**: Em hooks que são executados *depois* de uma operação (por exemplo, `after:CreateItem`), o `context` contém os dados *resultantes* da operação. Modificações no `context` nestes hooks não terão efeito. Falhas nestes scripts serão registradas, mas não reverterão a operação principal.

## Pontos de Hook Disponíveis

Aqui está uma lista dos pontos de hook atualmente disponíveis na plataforma:

*   `before:CreateItem`: Acionado antes de um novo item ser criado. O objeto `context` contém os dados do `CreateItemCommand`. Você pode modificar as propriedades deste objeto.
*   `after:CreateItem`: Acionado após um novo item ter sido criado com sucesso. O objeto `context` contém a entidade `Item` recém-criada.

## Exemplos Práticos

### Exemplo 1: Adicionar um prefixo ao SKU de um novo item

Este script usa o hook `before:CreateItem` para adicionar o prefixo "SKU-" ao SKU de qualquer novo item, a menos que ele já comece com esse prefixo.

**JavaScript:**

```javascript
function handle(context) {
    var command = context.context; // O comando está aninhado dentro do objeto de contexto principal
    log.info('Executando script before:CreateItem para o item: ' + command.Sku);

    if (command.Sku && !command.Sku.startsWith('SKU-')) {
        log.info('Modificando SKU de "' + command.Sku + '" para "SKU-' + command.Sku + '"');
        command.Sku = 'SKU-' + command.Sku;
    }

    return context;
}
```

**Python:**

```python
def handle(context):
    command = context['context'] # O comando está aninhado dentro do objeto de contexto principal
    log.info('Executando script before:CreateItem para o item: ' + command.Sku)

    if command.Sku and not command.Sku.startswith('SKU-'):
        log.info('Modificando SKU de "' + command.Sku + '" para "SKU-' + command.Sku + '"')
        command.Sku = 'SKU-' + command.Sku

    return context
```

### Exemplo 2: Registrar um log após a criação de um item

Este script usa o hook `after:CreateItem` para registrar uma mensagem de log personalizada assim que um novo item é criado com sucesso.

**JavaScript:**

```javascript
function handle(context) {
    var item = context.context; // A entidade está aninhada dentro do objeto de contexto principal
    log.info('Item ' + item.Name + ' (ID: ' + item.Id + ') foi criado com sucesso com o SKU: ' + item.Sku);
    return context;
}
```

**Python:**

```python
def handle(context):
    item = context['context'] # A entidade está aninhada dentro do objeto de contexto principal
    log.info('Item ' + item.Name + ' (ID: ' + str(item.Id) + ') foi criado com sucesso com o SKU: ' + item.Sku)
    return context
```

**Lua:**

```lua
function handle(context)
    local item = context.context -- A entidade está aninhada dentro do objeto de contexto principal
    log:info('Item ' .. item.Name .. ' (ID: ' .. tostring(item.Id) .. ') foi criado com sucesso com o SKU: ' .. item.Sku)
    return context
end
```

### Exemplo 3: Buscar dados externos ao criar um item

Este script usa o hook `before:CreateItem` e a API `http` para buscar informações de um serviço externo (neste caso, a API do GitHub) e adicioná-las ao nome do item.

**JavaScript:**

```javascript
function handle(context) {
    var command = context.context;
    log.info('Buscando informações para o item ' + command.Name);

    try {
        var response = http.get('https://api.github.com/zen');
        command.Name = command.Name + ' - ' + response;
    } catch (e) {
        log.error('Falha ao buscar dados externos: ' + e.message);
    }

    return context;
}
```
