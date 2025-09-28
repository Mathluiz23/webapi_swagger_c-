// ENTITY FRAMEWORK: Biblioteca que permite trabalhar com banco de dados de forma orientada a objetos
using Microsoft.EntityFrameworkCore;
// Importa nosso modelo Personagem que criamos
using ProjetoDBZ.Models;

namespace ProjetoDBZ.Data
{
    // HERANÇA (POO): AppDbContext HERDA de DbContext
    // Herança significa que nossa classe "pega" todas as funcionalidades da classe pai (DbContext)
    // É como um filho que herda características dos pais
    // DbContext é uma classe do Entity Framework que gerencia a conexão com o banco
    public class AppDbContext : DbContext
    {
        // CONSTRUTOR: Método especial que é executado quando criamos uma instância desta classe
        // PARÂMETROS: O construtor recebe "options" que contém as configurações do banco
        // BASE(options): Chama o construtor da classe pai (DbContext) passando as opções
        public AppDbContext(DbContextOptions options) : base(options)
        {
            // Construtor vazio - toda configuração é feita automaticamente pelo Entity Framework
        }

        // DbSet: Representa uma TABELA no banco de dados
        // É como uma "coleção" de personagens que podemos consultar, adicionar, remover, etc.
        // DBZ: É o nome da tabela que será criada no banco de dados MySQL
        // Personagem: É o tipo de objeto que esta tabela armazenará
        // 
        // MAPEAMENTO OBJETO-RELACIONAL (ORM):
        // - No C# trabalhamos com OBJETOS (Personagem)
        // - No banco trabalhamos com TABELAS (DBZ)
        // - O Entity Framework faz a "tradução" entre eles automaticamente
        public DbSet<Personagem> DBZ { get; set; }
        
        // RESUMO DO QUE ACONTECE:
        // 1. Criamos objetos Personagem no C# (ex: var goku = new Personagem())
        // 2. Adicionamos ao DbSet (ex: DBZ.Add(goku))
        // 3. Entity Framework traduz para SQL e salva na tabela DBZ do MySQL
        // 4. Quando consultamos, ele busca na tabela e converte de volta para objetos C#
    }
}