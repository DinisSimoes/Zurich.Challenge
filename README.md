# Zurich Insurance Challenge

API para cálculo e gerenciamento de seguros de veículos, construída com .NET e seguindo os princípios de Clean Architecture.

O objetivo deste projeto é demonstrar boas práticas de modelagem de domínio, organização de código e proteção das regras de negócio através de testes automatizados.

Este projeto prioriza a qualidade do domínio e a proteção das regras de negócio antes da construção das camadas externas.


## 📌 Status do Projeto

✅ Domínio modelado  
✅ Regras de negócio implementadas  
✅ Application Layer (Use Cases)  
✅ Testes de unidade  
✅ Documentação via Swagger  
✅ Health Checks  
✅ Versionamento de API  
✅ Tratamento global de erros  


## 🧠 Arquitetura

O projeto foi estruturado utilizando **Clean Architecture**, com foco em separação de responsabilidades e alta testabilidade.

### Camadas:

**Domain**
- Entidades
- Value Objects
- Regras de negócio
- Serviços de domínio
- Interfaces

**Application** 
- Casos de uso
- DTOs
- Orquestração do domínio

**Infrastructure** 
- Persistência de dados
- Integrações externas
- Implementações de repositórios
- Health checks

**API**
- Controllers
- Endpoints REST
- Injeção de dependências
- Versionamento
- Swagger/OpenAPI
- Middleware global de erros


## 🎯 Decisões Técnicas

Algumas decisões foram tomadas para garantir um código mais robusto e de fácil manutenção:

- Uso de **Clean Architecture** para desacoplamento entre camadas.
- **Encapsulamento das regras de negócio no domínio**, evitando lógica em controllers ou serviços externos.
- Entidades protegendo seus próprios invariantes.
- Uso de Value Objects para evitar Primitive Obsession em cálculos financeiros.
- Separação clara entre responsabilidades.
- Código orientado à testabilidade desde o início do projeto.
- Uso do .NET 10 por ser a versão mais recente da plataforma, aproveitando melhorias de performance e recursos modernos.

## 🔗 Simulação de Serviço Externo

Os dados do segurado são obtidos através de um serviço REST simulado, permitindo exercitar o comportamento da aplicação diante de dependências externas sem aumentar a complexidade da infraestrutura.

Em um cenário real, este serviço seria substituído por uma integração HTTP resiliente, utilizando políticas como retry e circuit breaker.

### CPFs de teste

| CPF | Comportamento |
|--------|----------------|
| 00000000000 | Segurado não encontrado |
| 11111111111 | Segurado menor de idade |

Os demais CPFs retornam um segurado válido.

## ✅ Testes de Unidade

O domínio possui testes automatizados para garantir a integridade das regras de cálculo do seguro.

Os testes cobrem cenários como:

- Cálculo correto do prêmio
- Validação de dados inválidos
- Proteção contra estados inconsistentes
- Garantia das regras de negócio

Essa abordagem reduz regressões e aumenta a confiabilidade do sistema.

## 🌐 Ambiente de Execução

A aplicação foi projetada para execução em containers Docker, garantindo consistência entre ambientes e facilidade de provisionamento.


## 🚀 Como executar o projeto

### Pré-requisitos:

- .NET 10
- Visual Studio / VS Code

### Rodar os testes:

```bash
dotnet test
````

### Rodar via Docker:
```bash
git clone <url-do-repositorio>
cd zurich-challenge
docker-compose up --build
````

Após a inicialização dos containers, a API estará disponível em:

API: http://localhost:5000

Swagger: http://localhost:5000/swagger

## 📊 Endpoints Principais

### Health Check
| Método | Endpoint |
|--------|------------|
| GET    | /health | 

Endpoint utilizado por orquestradores como Docker/Kubernetes para verificar se a aplicação está saudável e pronta para receber requisições.


### Insurances

| Método | Endpoint | Descrição |
|--------|------------|---|
|POST |  /api/v1/insurances|  Cria um novo seguro.|
|GET    |/api/v1/insurances/{id}  |Obtém um seguro pelo ID.|
|GET   | /api/v1/insurances  |Lista todos os seguros.|
|GET  |  /api/v1/insurances/report|Retorna o relatório com as médias aritméticas dos seguros.|
|GET  |  /api/v1/insurances/{id}/premium-breakdown  |Exibe o detalhamento do cálculo do prêmio.|

A documentação completa da API está disponível via Swagger após a inicialização da aplicação.

## 🔮 Melhorias Futuras
 - Cache para consultas mais frequentes
 - Circuit breaker para serviços externos
 - Autenticação e autorização
 - Observabilidade com OpenTelemetry
 - Testes de integração com TestContainers
 - Mensageria para processamento assíncrono
 - Rate limiting

## Trade-offs Arquiteturais

A infraestrutura foi mantida propositalmente enxuta.

O foco deste projeto é demonstrar:

 - Qualidade do Domínio
 - Organização Arquitetural
 - Testabilidade

Em um cenário real, camadas como segurança, tracing e resiliência seriam adicionadas.

## 👨‍💻 Autor

Desenvolvido por [DinisSimoes](https://github.com/DinisSimoes) como parte de um desafio técnico para demonstrar práticas modernas de engenharia de software e design orientado ao domínio.
