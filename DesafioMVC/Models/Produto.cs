using System.ComponentModel.DataAnnotations;

namespace DesafioMVC.Models
{
    public class Produto
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Categoria { get; set; } 

        [Range(0, double.MaxValue)]
        public double PesoKg { get; set; }      

        public DateOnly? Validade { get; set; } 

        [Range(0, int.MaxValue)]
        public int EstoqueMinimo { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int QuantidadeAtual { get; set; } = 0;
    }
}
