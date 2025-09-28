# 🐉 ProjetoDBZ - API Web com Swagger

Uma API REST completa para gerenciar personagens de Dragon Ball Z, desenvolvida com ASP.NET Core, Entity Framework e MySQL.

## 🚀 Funcionalidades

- ✅ CRUD completo de personagens (Create, Read, Update, Delete)
- ✅ Documentação automática com Swagger UI
- ✅ Banco de dados MySQL com Entity Framework
- ✅ Arquitetura limpa e bem documentada
- ✅ Programação assíncrona (async/await)
- ✅ Injeção de dependência
- ✅ Códigos de resposta HTTP apropriados

## 🛠️ Tecnologias Utilizadas

- **ASP.NET Core 9.0** - Framework web
- **Entity Framework Core** - ORM para banco de dados
- **MySQL** - Banco de dados relacional
- **Swagger/OpenAPI** - Documentação da API
- **C#** - Linguagem de programação

## 📦 Estrutura do Projeto

```
ProjetoDBZ/
├── Controllers/           # Controllers da API
│   └── PersonagensController.cs
├── Data/                 # Contexto do banco de dados
│   └── AppDbContext.cs
├── Models/               # Modelos de dados
│   └── Personagem.cs
├── Migrations/           # Migrações do banco
├── Properties/           # Configurações de execução
│   └── launchSettings.json
├── appsettings.json      # Configurações da aplicação
├── Program.cs            # Ponto de entrada da aplicação
└── README.md            # Este arquivo
```

## ⚙️ Configuração e Instalação

### Pré-requisitos

- .NET 9.0 SDK
- MySQL Server
- Visual Studio Code (recomendado)

### 1. Clone o repositório
```bash
git clone https://github.com/Mathluiz23/webapi_swagger_c-.git
cd webapi_swagger_c-
```

### 2. Configure o banco de dados
Crie um arquivo `appsettings.Local.json` na raiz do projeto:

```json
{
  "ConnectionStrings": {
    "AppDbConnectionString": "Server=localhost;Database=projetodbz;User=SEU_USUARIO;Password=SUA_SENHA;"
  }
}
```

### 3. Execute as migrações
```bash
dotnet ef database update
```

### 4. Execute o projeto
```bash
dotnet run
```

### 5. Acesse a documentação
Abra seu navegador em: http://localhost:5089

## 📋 Endpoints da API

### Personagens
- `GET /api/Personagens` - Lista todos os personagens
- `GET /api/Personagens/{id}` - Busca personagem por ID
- `POST /api/Personagens` - Cria novo personagem
- `PUT /api/Personagens/{id}` - Atualiza personagem existente
- `DELETE /api/Personagens/{id}` - Remove personagem

### Exemplo de Personagem
```json
{
  "id": 1,
  "nome": "Goku",
  "tipo": "Sayajin"
}
```

## 🔧 Desenvolvimento

### Comandos úteis
```bash
# Restaurar dependências
dotnet restore

# Compilar projeto
dotnet build

# Executar projeto
dotnet run

# Criar nova migration
dotnet ef migrations add NomeDaMigration

# Aplicar migrations
dotnet ef database update
```

### Estrutura de desenvolvimento
- **Models**: Definem as entidades de dados
- **Controllers**: Gerenciam requisições HTTP e respostas
- **Data**: Contexto do Entity Framework para acesso ao banco
- **Migrations**: Versionamento do esquema do banco de dados

## 🎯 Conceitos Demonstrados

Este projeto demonstra conceitos importantes de:

- **Programação Orientada a Objetos (POO)**
  - Classes e propriedades
  - Herança (ControllerBase)
  - Encapsulamento (campos privados)
  
- **Padrões de Arquitetura**
  - Repository Pattern (via Entity Framework)
  - Dependency Injection
  - RESTful API design
  
- **Boas Práticas**
  - Programação assíncrona
  - Validações de entrada
  - Códigos de status HTTP apropriados
  - Separação de responsabilidades

## 📚 Documentação Adicional

- [Explicação do IActionResult](EXPLICACAO_IACTIONRESULT.md)
- [Arquivos de Configuração](EXPLICACAO_ARQUIVOS_CONFIG.md)

## 🤝 Contribuição

1. Faça um Fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add: Amazing Feature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👨‍💻 Autor

**Matheus Luiz** 
- GitHub: [@Mathluiz23](https://github.com/Mathluiz23)

---

⭐ Se este projeto te ajudou, deixe uma estrela!