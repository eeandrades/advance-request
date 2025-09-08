# ReceivableAdvance API

API para gestão de solicitações de antecipação de valores, permitindo que criadores solicitem parte de seus recebíveis futuros antes do prazo, mediante taxa.

**Tecnologias:** .NET 9, Minimal API, C# 13, SQLite (Dapper), Clean Architecture / DDD, Swagger/OpenAPI, xUnit/Moq para testes.

## Como executar

Existe um banco de dados template (`receivable-advance-db.sqlite`) na pasta `src\ReceivableAdvance.Setup\Data`. 
Ele será copiado automaticamente junto com os binários no build do projeto

1. Compilar 

```bash
dotnet build
```
2. Testes 
```bash
dotnet test
```
4. Executar
```bash
dotnet run --project ./src/ReceivableAdvance.WebApi/ReceivableAdvance.WebApi.csproj --urls "http://localhost:2322"
```
5. Swagger (Após executar)
```
http://localhost:2322/swagger/index.html
```

# Principais Decisões de Projeto

## 1) Base de Dados
Optei por uma modelagem simples com apenas duas tabelas: a tabela principal `receivable_advance_request`, que armazena os dados da requisição, e a tabela `request_status`, que mantém a consistência dos status. Quando o status é alterado para **aprovado** ou **rejeitado**, é realizado um `UPDATE` na tabela principal.  

Em um cenário de aplicação real, dependendo dos requisitos, eu provavelmente criaria uma terceira tabela (`receivable_advance_request_status`) com relacionamento 1:N para `receivable_advance_request`, registrando o histórico completo de todas as alterações de status. Assim, em vez de atualizar o status, seria feito apenas `INSERT` no histórico, preservando todas as alterações ao longo do tempo.

---

## 2) Tratamento de Erros com DomainNotification
Utilizei o padrão **DomainNotification** para gerenciar erros e validações de negócio de forma centralizada, evitando o uso excessivo de exceções.  

O **DomainNotification** funciona como um mecanismo para registrar notificações de domínio durante a execução de regras de negócio. Em vez de interromper o fluxo com exceções, cada evento ou validação que não atende a uma regra adiciona uma notificação a uma coleção centralizada.  

**Observação:** nesta implementação, simplifiquei o padrão, registrando apenas uma notificação por vez, em vez de manter uma lista completa de notificações como no padrão original. Essa simplificação foi adotada para reduzir complexidade no projeto, mantendo a ideia principal de separar tratamento de erros da lógica de negócio.  

Isso permite:  
- Acumular erros ou alertas (mesmo que apenas um, nesta versão simplificada);  
- Separar o tratamento de erros da lógica de negócio;  
- Retornar mensagens de validação claras e consistentes para a camada de aplicação ou interface do usuário;  
- Facilitar testes unitários, pois é possível verificar as notificações geradas sem depender de exceções;  

Essa abordagem mantém o código mais limpo, legível e fácil de manter, mesmo em cenários complexos com múltiplas regras de negócio.

---

## 3) Política de Taxa (Fee Policy)
Desacoplei a política de taxa da regra de cálculo do valor líquido por meio da interface `IReceivableAdvanceFeePolicy` e sua implementação simples `StandardReceivableAdvanceFeePolicy`, que retorna uma taxa fixa de 5%.  

Essa decisão permite futuras evoluções, como: taxas diferenciadas para clientes específicos, ajustes sazonais ou até testes A/B. Além disso, aplicou-se conceitos do **SOLID**, como:  

- **Princípio da Responsabilidade Única (SRP)**: a lógica de obtenção de taxas fica isolada em uma classe específica.  
- **Princípio Aberto-Fechado (OCP)**: novas regras de cálculo podem ser implementadas sem alterar a entidade `ReceivableAdvanceRequest`.  
- **Facilidade de Testes Unitários**: como a lógica de cálculo de taxas está desacoplada, é possível testar cada política de forma isolada, garantindo maior cobertura e confiabilidade dos testes.



# 📊 Agrregate Receivable Advance Request

```mermaid
classDiagram
    direction LR

    class Money {
        +decimal Amount
        +Money(decimal amount)
        +implicit operator Money(decimal)
        +implicit operator decimal(Money)
    }

    class Percentage {
        +decimal Value
        +Percentage(decimal value)
        +static Percentage FromPercent(decimal percent)
        +implicit operator decimal(Percentage)
        +implicit operator Percentage(decimal)
    }

    class ReceivableAdvanceFeePolicyArgs {
        +Guid CreatorId
        +Money RequestValue
        +DateTime RequestDate
    }

    class IReceivableAdvanceFeePolicy {
        +Task<Percentage> GetFeeFor(ReceivableAdvanceFeePolicyArgs args)
    }

    class StandardReceivableAdvanceFeePolicy {
        +Task<Percentage> GetFeeFor(ReceivableAdvanceFeePolicyArgs args)
    }

    class ReceivableAdvanceRequest {
        +Guid Id
        +Guid CreatorId
        +Money RequestValue
        +Money NetValue
        +DateTime RequestDate
        +RequestStatus Status
        +DateTime? FinishDate
        +static Task<ReceivableAdvanceRequest> CreatePending(Guid, Money, IReceivableAdvanceFeePolicy)
        +Notification Approve(DateTime)
        +Notification Reject(DateTime)
    }

    class IReceivableAdvanceRequestRepository {
        +Task InsertAsync(ReceivableAdvanceRequest request)
        +Task<ReceivableAdvanceRequest?> GetByIdAsync(Guid id)
        +Task<ReceivableAdvanceRequest?> GetPendingByCreatorAsync(Guid creatorId)
        +Task UpdateAsync(ReceivableAdvanceRequest request)
        +Task<IEnumerable<ReceivableAdvanceRequest>> ListByCreatorIdAsync(Guid creatorId)
    }

    class RequestStatus {
        <<enum>>
        Pending
        Approved
        Rejected
    }

    class Notification {
        <<record>>
        +string Message
        +Levels Level
    }

    class RequestAlreadyFinished {
        <<record>>
        +Guid RequestId
    }

    class RequestFinishedSuccess {
        <<record>>
        +Guid RequestId
        +RequestStatus NewStatus
    }

    %% Relacionamentos
    IReceivableAdvanceFeePolicy <|.. StandardReceivableAdvanceFeePolicy
    ReceivableAdvanceRequest --> IReceivableAdvanceFeePolicy : usa
    ReceivableAdvanceRequest --> Money
    ReceivableAdvanceRequest --> Percentage
    ReceivableAdvanceRequest --> RequestStatus
    ReceivableAdvanceRequest --> Notification
    ReceivableAdvanceFeePolicyArgs --> Money
    IReceivableAdvanceRequestRepository --> ReceivableAdvanceRequest
    RequestAlreadyFinished --> Notification
    RequestFinishedSuccess --> Notification
```

# 📊 Database ER Diagram

```mermaid
flowchart LR
  %% styling opcional
  style REQUEST_STATUS fill:#f8f9fa,stroke:#333,stroke-width:1px
  style RECEIVABLE_ADVANCE_REQUEST fill:#ffffff,stroke:#333,stroke-width:1px

  REQUEST_STATUS["REQUEST_STATUS\n- request_status_id (PK)\n- request_status_name"]
  RECEIVABLE_ADVANCE_REQUEST["RECEIVABLE_ADVANCE_REQUEST\n- receivable_advance_request_uid (PK)\n- creator_uuid\n- request_date\n- request_amount\n- net_amount\n- request_status_id (FK)\n- finish_date"]

  REQUEST_STATUS -->|1 : N| RECEIVABLE_ADVANCE_REQUEST



```

## Table: request_status
| Column                | Type        | Key | Description                              |
| --------------------- | ----------- | --- | ---------------------------------------- |
| request\_status\_id   | INT         | PK  | Unique identifier for the request status |
| request\_status\_name | VARCHAR(15) | -   | Status name (e.g., Pending, Approved)    |

## receivable_advance_request

| Column                            | Type          | Key | Description                                                             |
| --------------------------------- | ------------- | --- | ----------------------------------------------------------------------- |
| receivable\_advance\_request\_uid | VARCHAR(36)   | PK  | Unique identifier (UUID) for the advance request                        |
| creator\_uuid                     | VARCHAR(36)   | -   | Identifier of the creator requesting the advance                        |
| request\_date                     | DATE          | -   | Date when the request was created                                       |
| request\_amount                   | DECIMAL(10,2) | -   | Requested amount for advance                                            |
| net\_amount                       | DECIMAL(10,2) | -   | Net amount after deduction of applicable fees                           |
| request\_status\_id               | INT           | FK  | Status reference (1=Pending, 2=Approved, 3=Rejected)                    |
| finish\_date                      | DATE          | -   | Date when the request was completed (null if still pending or rejected) |
