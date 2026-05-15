using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Para formatar o decimal

namespace FUTEBOL_MVC.Models // Verifique se é FUTEBOL ou Futebol
{
    public class Clube
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do clube é obrigatório")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O ano de fundação é obrigatório")]
        public int AnoFundacao { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Isso evita aquele erro amarelo no terminal!
        public decimal ValorPatrimonio { get; set; }

        public string Descricao { get; set; }
    }
}