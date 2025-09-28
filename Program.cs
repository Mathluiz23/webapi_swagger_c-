// IMPORTAÇÕES necessárias para o programa funcionar
using Microsoft.EntityFrameworkCore; // Para trabalhar com banco de dados
using ProjetoDBZ.Data; // Nosso contexto de dados

// ===== CONFIGURAÇÃO DOS SERVIÇOS (DEPENDENCY INJECTION CONTAINER) =====
// WebApplicationBuilder: É como um "construtor de aplicação web"
// Permite configurar todos os serviços que a aplicação vai usar
var builder = WebApplication.CreateBuilder(args);

// ===== CONFIGURAÇÃO SEGURA - CARREGA ARQUIVO LOCAL =====
// Adiciona o arquivo Local.json se existir (contém senhas e dados sensíveis)
// Este arquivo NÃO vai para o GitHub por segurança
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// ADICIONANDO SERVIÇOS AO CONTAINER DE INJEÇÃO DE DEPENDÊNCIA:
// Container DI: É como uma "fábrica" que cria e gerencia objetos automaticamente

// AddControllers(): Registra todos os controllers (como PersonagensController)
// Quando alguém fizer uma requisição HTTP, o sistema saberá quais controllers usar
builder.Services.AddControllers();

// AddOpenApi(): Registra o serviço de documentação da API (OpenAPI/Swagger)
// Gera automaticamente documentação sobre quais endpoints nossa API tem
builder.Services.AddOpenApi();

// ===== CONFIGURAÇÃO DO BANCO DE DADOS =====
// GetConnectionString(): Busca a string de conexão do arquivo appsettings.json
// É onde fica salvo o endereço, usuário e senha do banco MySQL
var connectionString = builder.Configuration.GetConnectionString("AppDbConnectionString");

// AddDbContext(): Registra o contexto do banco no container DI
// Quando um controller precisar de AppDbContext, o sistema criará automaticamente
// UseMySql(): Especifica que usaremos MySQL como banco de dados
// ServerVersion.AutoDetect(): Detecta automaticamente a versão do MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ===== CONSTRUÇÃO DA APLICAÇÃO =====
// Build(): Pega todas as configurações e constrói a aplicação web
var app = builder.Build();

// ===== CONFIGURAÇÃO DO PIPELINE DE REQUISIÇÕES (MIDDLEWARE) =====
// Pipeline: Sequência de "filtros" que toda requisição HTTP passa
// Cada middleware pode processar, modificar ou bloquear uma requisição

// IsDevelopment(): Verifica se estamos no ambiente de desenvolvimento
// Só ativa certas funcionalidades quando estamos desenvolvendo (não em produção)
if (app.Environment.IsDevelopment())
{
    // MapOpenApi(): Cria um endpoint que retorna a especificação da API em JSON
    // Disponível em: /openapi/v1.json
    app.MapOpenApi();
    
    // UseSwaggerUI(): Ativa a interface visual do Swagger
    // É aquela página bonita onde podemos testar nossa API
    app.UseSwaggerUI(options =>
    {
        // SwaggerEndpoint(): Define onde buscar a especificação da API
        options.SwaggerEndpoint("/openapi/v1.json", "ProjetoDBZ API V1");
        // RoutePrefix = string.Empty: Swagger fica na raiz (/) ao invés de /swagger
        options.RoutePrefix = string.Empty;
    });
}

// ===== MIDDLEWARES SEMPRE ATIVOS =====

// UseHttpsRedirection(): Força todas as requisições HTTP a virarem HTTPS (segurança)
// Se alguém acessar http://..., será redirecionado para https://...
app.UseHttpsRedirection();

// UseAuthorization(): Ativa o sistema de autorização
// Verifica se o usuário tem permissão para acessar determinados endpoints
app.UseAuthorization();

// MapControllers(): Conecta as URLs aos métodos dos controllers
// Quando alguém faz GET /api/Personagens, direciona para GetAllPersonagens()
app.MapControllers();

// ===== INÍCIO DA APLICAÇÃO =====
// Run(): Inicia o servidor web e fica "escutando" requisições HTTP
// A partir daqui, a aplicação está rodando e pode receber chamadas de APIs
app.Run();

// FLUXO COMPLETO DE UMA REQUISIÇÃO:
// 1. Cliente faz GET /api/Personagens
// 2. Pipeline processa (HTTPS, autorização, etc.)
// 3. MapControllers() direciona para PersonagensController.GetAllPersonagens()
// 4. Controller usa AppDbContext (injetado automaticamente)
// 5. Busca dados no MySQL via Entity Framework
// 6. Retorna JSON para o cliente
