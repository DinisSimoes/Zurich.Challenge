# Zurich Insurance Challenge

API para cálculo e gerenciamento de seguros de veículos, construída com .NET e seguindo os princípios de Clean Architecture.

O objetivo deste projeto é demonstrar boas práticas de modelagem de domínio, organização de código e proteção das regras de negócio através de testes automatizados.

Este projeto prioriza a qualidade do domínio e a proteção das regras de negócio antes da construção das camadas externas.

---

## 📌 Status do Projeto

🚧 Em desenvolvimento.

✔ Domínio modelado  
✔ Regras de negócio implementadas
✔ Application layer (use cases)
✔ Testes de unidade  
✔ Documentação inicial  

---

## 🧠 Arquitetura

O projeto foi estruturado utilizando **Clean Architecture**, com foco em separação de responsabilidades e alta testabilidade.

### Camadas:

**Domain**
- Entidades
- Value Objects
- Regras de negócio
- Serviços de domínio
- Interfaces

**Application** *(em construção)*
- Casos de uso
- DTOs
- Orquestração do domínio

**Infrastructure** *(em construção)*
- Persistência de dados
- Integrações externas
- Configurações

**API** *(em construção)*
- Controllers
- Endpoints REST
- Injeção de dependências

---

## 🎯 Decisões Técnicas

Algumas decisões foram tomadas para garantir um código mais robusto e de fácil manutenção:

- Uso de **Clean Architecture** para desacoplamento entre camadas.
- **Encapsulamento das regras de negócio no domínio**, evitando lógica em controllers ou serviços externos.
- Entidades protegendo seus próprios invariantes.
- Uso de Value Objects para evitar Primitive Obsession em cálculos financeiros.
- Separação clara entre responsabilidades.
- Código orientado à testabilidade desde o início do projeto.
- Uso do .NET 10 por ser a versão mais recente da plataforma, aproveitando melhorias de performance e recursos modernos.

---

## ✅ Testes de Unidade

O domínio possui testes automatizados para garantir a integridade das regras de cálculo do seguro.

Os testes cobrem cenários como:

- Cálculo correto do prêmio
- Validação de dados inválidos
- Proteção contra estados inconsistentes
- Garantia das regras de negócio

Essa abordagem reduz regressões e aumenta a confiabilidade do sistema.

---

## 🚀 Como executar o projeto

### Pré-requisitos:

- .NET 10
- Visual Studio / VS Code

### Rodar os testes:

```bash
dotnet test
````