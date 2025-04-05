using System.ComponentModel.DataAnnotations;

namespace API_Projeto.Models
{
    public class Consoles
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(35, ErrorMessage = "O nome do console deve ter no máximo 35 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int AnoLancamento { get; set; }

        public ICollection<Jogo>? Jogos { get; set; }
    }
}
