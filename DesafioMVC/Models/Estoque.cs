using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesafioMVC.Models
{
    public enum TipoMovimentacao { Entrada = 1, Saida = 2 }

    public class Estoque
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }

        [Required]
        public TipoMovimentacao Tipo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero.")]
        public int Quantidade { get; set; }

        [Required]
        public DateOnly DataMovimentacao { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [StringLength(120)]
        public string? ResponsavelUserName { get; set; } // User.Identity?.Name
        public DateTime RegistradoEm { get; set; } = DateTime.UtcNow;   
    }
}
