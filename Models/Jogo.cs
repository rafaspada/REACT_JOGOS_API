using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API_Projeto.Models
{
    public class Jogo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "O nome do jogo deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(50, ErrorMessage = "O nome do desenvolvedor deve ter no máximo 50 caracteres.")]
        public string Desenvolvedor { get; set; } = string.Empty;

        [Required]
        [StringLength(35, ErrorMessage = "O nome do diretor deve ter no máximo 35 caracteres.")]
        public string Diretor { get; set; } = string.Empty;

        [Required]
        public int AnoLancamento { get; set; }

        [ForeignKey("Console")]
        public int ConsoleId { get; set; }

        [JsonIgnore]
        public Consoles? Console { get; set; }
    }
}
