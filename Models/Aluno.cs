using System.ComponentModel.DataAnnotations;

namespace GestaoDeLivro.Models
{

    //*-* Aluno*-*
    //• Id(int)
    //• Nome(string)
    //• Matricula(string)
    public class Aluno
    {
        public int Id { get; set; }
        [MaxLength(200)]
        [Required]
        public string Nome { get; set; }
        [Required]
        public string Matricula { get; set; }
    }
}
