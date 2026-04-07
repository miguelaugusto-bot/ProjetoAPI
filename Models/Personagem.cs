using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoAPI.Models
{
    public class Personagem //classe de modelo para apresentar os dados dos personagens
    {
        public int Id { get; set; } //id do personagem, chave primária

        public string Nome { get; set; } //nome

        public string Tipo { get; set; } //tipo
    }
}