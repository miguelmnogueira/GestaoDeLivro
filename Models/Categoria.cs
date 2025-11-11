using System.ComponentModel.DataAnnotations;

namespace GestaoDeLivro.Models
{
    //    *-* Categoria*-*
    //• Id(int)
    //• Nome(string)
    public class Categoria
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Nome { get; set; }
    }
}
