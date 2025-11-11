using System.ComponentModel.DataAnnotations;

namespace GestaoDeLivro.Models
{
    //    *-* Emprestimo*-*
    //• Id(int)
    //• LivroId(FK)
    //• AlunoId(FK)
    //• DataEmprestimo(DateTime)
    //• DataDevolucao(DateTime?)
    public class Emprestimo
    {
        public int Id { get; set; }
        [Required]
        public int LivroId { get; set; }
        public Livro? Livro { get; set; }
        [Required]
        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }
        [Required]
        [Display(Name = "Data de Empréstimo")]
        public DateOnly DataEmprestimo { get; set; }
        [Required]
        [Display(Name = "Data de Devolução")]
        public DateOnly DataDevolucao { get; set; }
        [Required]
        [Display(Name = "Status")]
        public bool IsDevolvido { get; set; }

    }
}
