// Importa as bibliotecas do sistema para usar funcionalidades básicas do .NET
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// NAMESPACE: Organiza nosso código em "pacotes" para evitar conflitos de nomes
// É como uma pasta que agrupa classes relacionadas
namespace ProjetoDBZ.Models
{
    // CLASSE: É um "molde" ou "planta" para criar objetos (POO - Programação Orientada a Objetos)
    // É como uma receita que define como será um personagem
    // PUBLIC: Significa que outras partes do código podem acessar esta classe
    public class Personagem
    {
        // PROPRIEDADES: São as características/atributos que todo personagem terá
        // É como os campos de uma ficha: todo personagem tem ID, Nome e Tipo
        
        // PROPRIEDADE Id - Identificador único do personagem no banco de dados
        // GET/SET: Permite ler (get) e modificar (set) o valor desta propriedade
        // INT: Tipo de dado inteiro (números sem decimal: 1, 2, 3...)
        public int Id { get; set; }
        
        // PROPRIEDADE Nome - O nome do personagem (ex: "Goku", "Vegeta")
        // STRING?: O ponto de interrogação significa que pode ser nulo (vazio)
        // STRING: Tipo de dado texto/palavra
        public string? Nome { get; set; }
        
        // PROPRIEDADE Tipo - O tipo do personagem (ex: "Sayajin", "Humano", "Namekuseijin")
        public string? Tipo { get; set; }
        
        // CONSTRUTOR IMPLÍCITO: Como não definimos um construtor, o C# cria um automaticamente
        // Construtor é um método especial que "constrói" (cria) novos objetos desta classe
        // Exemplo de uso: var goku = new Personagem();
        }
    }