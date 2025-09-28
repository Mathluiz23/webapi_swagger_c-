# 📁 EXPLICAÇÃO DOS ARQUIVOS DE CONFIGURAÇÃO

## 📄 appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "AppDbConnectionString": "server=localhost;database=projetodbz;user=root;password=senha123"
  }
}
```

**O que é:** Arquivo de configuração principal da aplicação (formato JSON)
**Para que serve:** Armazena configurações que podem mudar entre ambientes (desenvolvimento, produção)

### Seções explicadas:

1. **"Logging":** Controla o que será registrado nos logs
   - "Default": "Information" = Mostra logs de nível informação ou superior
   - "Microsoft.AspNetCore": "Warning" = Para logs do ASP.NET, só mostra avisos e erros

2. **"AllowedHosts":** Define quais domínios podem acessar sua aplicação
   - "*" = Permite qualquer domínio (só para desenvolvimento!)

3. **"ConnectionStrings":** Dados para conectar no banco de dados
   - server=localhost = Banco está no mesmo computador
   - database=projetodbz = Nome do banco MySQL
   - user=root = Usuário do banco
   - password=senha123 = Senha do banco

---

## 📄 appsettings.Development.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**O que é:** Configurações específicas para o ambiente de desenvolvimento
**Para que serve:** Sobrescreve configurações do appsettings.json quando estamos desenvolvendo

### Como funciona:
1. ASP.NET carrega primeiro appsettings.json
2. Se estiver em Development, carrega appsettings.Development.json por cima
3. As configurações do Development.json têm prioridade

---

## 📄 Properties/launchSettings.json
```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5089",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project", 
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7067;http://localhost:5089",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

**O que é:** Configurações de como executar a aplicação durante desenvolvimento
**Para que serve:** Define portas, URLs, variáveis de ambiente para `dotnet run`

### Explicação dos profiles:

**Profile "http":**
- commandName: "Project" = Executa o projeto diretamente
- launchBrowser: true = Abre navegador automaticamente
- applicationUrl: "http://localhost:5089" = Aplicação roda nesta URL
- ASPNETCORE_ENVIRONMENT: "Development" = Define ambiente como desenvolvimento

**Profile "https":**
- Igual ao http, mas com HTTPS habilitado
- Roda em duas portas: 7067 (HTTPS) e 5089 (HTTP)

---

## 📄 ProjetoDBZ.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="7.0.7" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="7.0.7">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="7.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.8.1" />
  </ItemGroup>
</Project>
```

**O que é:** Arquivo de projeto (.csproj = C# Project)
**Para que serve:** Define configurações do projeto e dependências (bibliotecas externas)

### Seções explicadas:

**PropertyGroup:**
- Sdk="Microsoft.NET.Sdk.Web" = Tipo de projeto (aplicação web)
- TargetFramework: net9.0 = Versão do .NET que usaremos
- Nullable: enable = Ativa verificação de valores nulos
- ImplicitUsings: enable = Importa automaticamente bibliotecas comuns

**ItemGroup (PackageReference):**
Lista de bibliotecas (pacotes NuGet) que o projeto usa:

1. **Microsoft.AspNetCore.OpenApi**: Gera especificação OpenAPI da API
2. **Microsoft.EntityFrameworkCore**: ORM para trabalhar com banco de dados
3. **Microsoft.EntityFrameworkCore.Tools**: Ferramentas CLI do EF (migrations)
4. **Pomelo.EntityFrameworkCore.MySql**: Driver para conectar no MySQL
5. **Swashbuckle.AspNetCore**: Gera interface visual do Swagger

### Como funciona:
- Quando você roda `dotnet restore`, baixa todas essas bibliotecas
- Elas ficam disponíveis para usar no código (via `using`)
- São como "dependências" que seu projeto precisa para funcionar

---

## 🔄 COMO TUDO SE CONECTA:

1. **ProjetoDBZ.csproj** define quais bibliotecas usar
2. **appsettings.json** define configurações como string de conexão
3. **launchSettings.json** define como executar (portas, ambiente)
4. **Program.cs** lê essas configurações e configura a aplicação
5. **Controllers** usam as configurações para acessar banco de dados
6. **Models** representam os dados
7. **AppDbContext** usa a string de conexão para conectar no MySQL

É como uma orquestra - cada arquivo tem seu papel, mas todos trabalham juntos! 🎵