# 🚀 Desafio Trabalhando com ASP.NET Minimal APIs

Este repositório contém a implementação do desafio **Trabalhando com ASP.NET Minimal APIs** da Digital Innovation One (DIO).  
O objetivo é criar uma API simples utilizando o conceito de **Minimal APIs** do ASP.NET Core, com operações CRUD para gerenciamento de produtos.

---

## 📖 Objetivos do Projeto
- Criar endpoints usando **Minimal API** no ASP.NET Core
- Implementar operações **CRUD** para produtos
- Persistir dados com **Entity Framework Core + SQLite**
- Documentar a API com **Swagger**

---

## 🛠 Tecnologias Utilizadas
- [.NET 7](https://dotnet.microsoft.com/en-us/download/dotnet/7.0)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- SQLite
- Swagger (Swashbuckle)

---

## 📂 Estrutura do Projeto
MinimalApiProject/
│ Program.cs
│ MinimalApiProject.csproj
│ appsettings.json
│
├── Models/
│ └── Produto.cs
│
├── Data/
│ └── AppDbContext.cs
│
└── README.md
---
### ▶️ Como Executar o Projeto

### 1️⃣ Clonar o repositório
```bash
git clone https://github.com/Wricardo81/minimal-api-desafio.git
cd minimal-api-desafio

### 2️⃣ Restaurar pacotes
dotnet restore

### 3️⃣ Criar o banco de dados
dotnet ef migrations add InitialCreate
dotnet ef database update

### 4️⃣ Executar o projeto
dotnet run
