// IMPORTAÇÕES (using): Trazem funcionalidades de outras bibliotecas para nosso código
using Microsoft.AspNetCore.Mvc; // Para criar APIs web (controllers, actions, HTTP responses)
using Microsoft.EntityFrameworkCore; // Para trabalhar com banco de dados
using ProjetoDBZ.Data; // Nosso contexto de banco de dados
using ProjetoDBZ.Models; // Nosso modelo Personagem

namespace ProjetoDBZ.Controllers
{
    // ATRIBUTOS/ANNOTATIONS: Fornecem metadados sobre a classe
    // [ApiController]: Diz ao ASP.NET que esta é uma classe controladora de API
    //                  Ativa validações automáticas e formatação de respostas
    [ApiController]
    // [Route]: Define o padrão da URL para acessar este controller
    // "api/[controller]" vira "api/Personagens" (nome da classe sem "Controller")
    [Route("api/[controller]")]
    
    // HERANÇA: PersonagensController herda de ControllerBase
    // ControllerBase fornece métodos como Ok(), BadRequest(), NotFound(), etc.
    public class PersonagensController : ControllerBase
    {
        // CAMPO PRIVADO: Armazena a conexão com o banco de dados
        // READONLY: Só pode ser definido no construtor, não pode ser alterado depois
        // PRIVATE: Só esta classe pode acessar este campo (ENCAPSULAMENTO)
        // _ (underscore): Convenção para campos privados em C#
        private readonly AppDbContext _appDbContext;

        // CONSTRUTOR: Executado quando uma instância do controller é criada
        // INJEÇÃO DE DEPENDÊNCIA: O ASP.NET automaticamente "injeta" um AppDbContext
        //                        Não precisamos criar manualmente, o sistema faz isso
        public PersonagensController(AppDbContext appDbContext)
        {
            // Guarda a referência do contexto do banco para usar nos métodos
            _appDbContext = appDbContext;
        }

        // ===== MÉTODO POST - CRIAR PERSONAGEM =====
        // [HttpPost]: Especifica que este método responde a requisições HTTP POST
        // ASYNC/AWAIT: Programação assíncrona - permite que outras operações aconteçam
        //             enquanto esperamos o banco de dados responder
        [HttpPost]
        public async Task<IActionResult> CreatePersonagem(Personagem personagem)
        {
            // VALIDAÇÃO: Verifica se os dados recebidos são válidos
            if (personagem == null)
            {
                // BadRequest(): Retorna erro 400 (requisição inválida)
                return BadRequest();
            }

            // ADICIONA o personagem na "fila" para ser salvo no banco
            // Ainda não salvou, apenas preparou para salvar
            _appDbContext.DBZ.Add(personagem);
            
            // AWAIT: Espera a operação do banco terminar antes de continuar
            // SaveChangesAsync(): Realmente salva no banco de dados (INSERT na tabela)
            await _appDbContext.SaveChangesAsync();

            // Ok(): Retorna sucesso 200 com os dados do personagem criado
            return Ok(personagem);
        }

        // ===== MÉTODO GET - BUSCAR TODOS OS PERSONAGENS =====
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetAllPersonagens()
        {
            // ToListAsync(): Busca TODOS os registros da tabela DBZ
            // Converte para uma lista de objetos Personagem
            var personagens = await _appDbContext.DBZ.ToListAsync();
            
            // Retorna a lista com status 200 (sucesso)
            return Ok(personagens);
        }

        // ===== MÉTODO GET POR ID - BUSCAR UM PERSONAGEM ESPECÍFICO =====
        // {id}: Parâmetro da URL - api/Personagens/1, api/Personagens/2, etc.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPersonagemById(int id)
        {
            // FindAsync(): Busca um registro pela chave primária (Id)
            // É como fazer "SELECT * FROM DBZ WHERE Id = ?"
            var personagem = await _appDbContext.DBZ.FindAsync(id);
            
            // Se não encontrou o personagem
            if (personagem == null)
            {
                // NotFound(): Retorna erro 404 (não encontrado)
                return NotFound();
            }
            
            // Se encontrou, retorna o personagem
            return Ok(personagem);
        }

        // ===== MÉTODO PUT - ATUALIZAR PERSONAGEM =====
        // [FromBody]: Indica que os dados vêm no corpo da requisição HTTP
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem(int id, [FromBody] Personagem updatedPersonagem)
        {
            // VALIDAÇÃO: Verifica se o ID da URL bate com o ID do objeto
            if (id != updatedPersonagem.Id)
            {
                return BadRequest();
            }

            // Busca o personagem existente no banco
            var personagem = await _appDbContext.DBZ.FindAsync(id);
            if (personagem == null)
            {
                return NotFound();
            }

            // ATUALIZA as propriedades do personagem existente
            // Mantém o mesmo objeto, só muda os valores
            personagem.Nome = updatedPersonagem.Nome;
            personagem.Tipo = updatedPersonagem.Tipo;

            // Salva as mudanças no banco (UPDATE na tabela)
            await _appDbContext.SaveChangesAsync();

            // Retorna o personagem atualizado
            return Ok(personagem);
        }

        // ===== MÉTODO DELETE - EXCLUIR PERSONAGEM =====
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            // Busca o personagem para ter certeza que existe
            var personagem = await _appDbContext.DBZ.FindAsync(id);
            if (personagem == null)
            {
                return NotFound();
            }

            // Remove o personagem (marca para exclusão)
            _appDbContext.DBZ.Remove(personagem);
            
            // Executa a exclusão no banco (DELETE da tabela)
            await _appDbContext.SaveChangesAsync();

            // NoContent(): Retorna 204 (sucesso, mas sem conteúdo para mostrar)
            return NoContent();
        }
    }
}