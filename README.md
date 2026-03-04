# PortfolioApp

Aplicação fullstack desenvolvida para demonstrar a construção de uma aplicação moderna utilizando **C# / .NET no backend** e **Vue.js no frontend**.

O projeto segue princípios de **Clean Architecture** e separação de responsabilidades.

---

# Arquitetura

Backend estruturado em camadas:

```
PortfolioApp.Api
   ↓
Core
   ↓
Infrastructure
```

### Core

Camada responsável pelas entidades, regras de negócio e contratos da aplicação.

### Infrastructure

Implementação de acesso a dados e integrações externas.

### API

Exposição dos endpoints REST.

---

# Tecnologias

Backend

* C#
* .NET
* ASP.NET Core
* Entity Framework Core

Frontend

* Vue.js
* JavaScript
* HTML
* CSS

---

# Funcionalidades

* Cadastro de informações de portfólio
* API REST para gerenciamento de dados
* Interface web em Vue.js
* Estrutura modular de backend

---

# Executando o backend

```
git clone https://github.com/Meliosam/PortfolioApp.git
```

```
cd PortfolioApp
```

```
dotnet restore
```

```
dotnet run --project PortfolioApp.Api
```

---

# Executando o frontend

```
cd portfolio-frontend
npm install
npm run dev
```

---

# Estrutura do projeto

```
PortfolioApp
 ├── PortfolioApp.Api
 ├── Core
 ├── Infrastructure
 └── portfolio-frontend
```

---

# Objetivo

Demonstrar integração entre:

* API em .NET
* arquitetura organizada
* frontend moderno com Vue.js

---

# Autor

Gabriel
Backend Developer — C# / .NET

GitHub
https://github.com/Meliosam
