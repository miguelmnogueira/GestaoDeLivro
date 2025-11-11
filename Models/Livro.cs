using System.ComponentModel.DataAnnotations;

namespace GestaoDeLivro.Models
{
    //    *-* Livro*-*
    //• Id(int)
    //• Título(string)
    //• Autor(string)
    //• AnoPublicacao(int)
    //• Estoque(int)
    //• CategoriaId(FK)
    public class Livro
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string Titulo { get; set; }
        [MaxLength(200)]
        public string Autor { get; set; }
        [Range(1500, 2026)]
        public int AnoPublicacao { get; set; }
        public int Estoque { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

    }
}
