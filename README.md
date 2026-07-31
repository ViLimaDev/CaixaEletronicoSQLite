# Caixa Eletrônico SQLite - C#

Aplicação de console desenvolvida em **C#** utilizando **SQLite** para simular um sistema de caixa eletrônico, permitindo operações bancárias com persistência de dados entre as execuções da aplicação.

---

# Objetivo

Este projeto foi desenvolvido como desafio prático para consolidar conhecimentos em:

* Programação Orientada a Objetos (POO)
* Arquitetura em Camadas
* Repository Pattern
* Persistência de dados com SQLite
* Boas práticas de organização de código
* Validação de regras de negócio

---

## Demonstração

### Menu Principal

Tela inicial da aplicação.

![Menu Principal](assets/screenshots/menu-principal.png)

---

### Criação de Conta

Exemplo de criação de uma nova conta bancária.

![Criar Conta](assets/screenshots/criar-conta.png)

---

### Consulta de Saldo

Consulta do saldo atual da conta.

![Consultar Saldo](assets/screenshots/consultar-saldo.png)

---

### Histórico de Transações

Exemplo do extrato contendo depósito, saque e transferência.

![Histórico](assets/screenshots/historico.png)

---

# Funcionalidades

* Criar contas bancárias
* Depositar valores
* Sacar valores
* Transferir valores entre contas
* Consultar saldo
* Consultar histórico de transações
* Persistência completa utilizando SQLite
* Numeração automática de contas

---

# Tecnologias Utilizadas

* C#
* .NET
* SQLite
* Microsoft.Data.Sqlite

---

# Banco de Dados

O projeto utiliza SQLite como banco local.

As principais tabelas são:

### Contas

Responsável por armazenar:

* Número da conta
* Nome do titular
* Saldo


### Transacoes

Responsável por armazenar:

* Tipo da operação
* Valor
* Data e hora
* Conta de origem
* Conta de destino

---

# Arquitetura

O projeto foi organizado seguindo uma arquitetura em camadas para separar responsabilidades e facilitar manutenção e evolução.

```text
Menu
  ↓
Services
  ↓
Repositories
  ↓
SQLite
```

### Camadas

**Menus**

Responsável pela interação com o usuário através do Console.

**Services**

Contém todas as regras de negócio da aplicação.

Exemplos:

* validações
* depósitos
* saques
* transferências
* consulta de saldo
* consulta de histórico

**Repositories**

Responsáveis exclusivamente pelo acesso aos dados.

Toda comunicação com o SQLite acontece nesta camada.

**Models**

Representam as entidades do domínio.

* Conta
* Transacao

**Data**

Responsável pela criação e inicialização do banco SQLite.

**Utils**

Classes auxiliares para:

* leitura de dados
* formatação do console
* validações
* limpeza de tela
* pausa da aplicação

---

# Repository Pattern

O projeto utiliza o **Repository Pattern**, separando completamente o acesso ao banco de dados das regras de negócio.

Dessa forma:

* Services não conhecem SQL.
* Repositories não possuem regras de negócio.
* O Menu não acessa diretamente o banco.

Essa separação torna o código mais organizado, reutilizável e de fácil manutenção.

---

# Estrutura do Projeto

```text
CaixaEletronico
│
├── Data
├── Menus
├── Models
│   └── Enums
├── Repositories
├── Services
├── Utils
│
├── assets
│   └── screenshots
│       ├── menu-principal.png
│       ├── criar-conta.png
│       ├── consultar-saldo.png
│       └── historico.png
│
├── Program.cs
└── README.md
```

---

# Regras de Negócio

* Cada conta possui um número único gerado automaticamente.
* O saldo nunca pode ficar negativo.
* Depósitos devem possuir valor positivo.
* Saques devem possuir valor positivo.
* Transferências exigem saldo suficiente.
* Não é permitido transferir para a mesma conta.
* Todas as operações são registradas no histórico.
* Os dados permanecem salvos após fechar a aplicação.

---

# Como Executar

Clone o repositório:

```bash
git clone https://github.com/ViLimaDev/CaixaEletronicoSQLite.git
```

Entre na pasta do projeto:

```bash
cd CaixaEletronicoSQLite
```

Restaure as dependências:

```bash
dotnet restore
```

Execute:

```bash
dotnet run
```

O banco SQLite é criado automaticamente na primeira execução da aplicação através do DatabaseInitializer.

---

# Aprendizados

Durante o desenvolvimento deste projeto foram praticados conceitos como:

* Programação Orientada a Objetos
* Repository Pattern
* Arquitetura em Camadas
* Persistência de dados com SQLite
* Conversão entre REAL (SQLite) e decimal (C#)
* Armazenamento de datas utilizando o padrão ISO 8601
* Validação centralizada das regras de negócio
* Organização e reutilização de código

---

# Melhorias Futuras

* Exclusão de contas
* Filtro do histórico por período
* Login de usuários
* Interface gráfica
* API REST utilizando ASP.NET Core
* Testes automatizados

---

# Autor

Vinicius Lima

GitHub: https://github.com/ViLimaDev