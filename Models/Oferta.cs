using System.ComponentModel.DataAnnotations.Schema;
using OffFoodApi.Models.Enuns;

namespace OffFoodApi.Models
{
    public class Oferta
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecoOriginal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecoPromocional { get; set; }

        public int Quantidade { get; set; }
        public DateTime JanelaInicio { get; set; }
        public DateTime JanelaFim { get; set; }
        public StatusOfertaEnum Status { get; set; } = StatusOfertaEnum.Ativa;
    }
}
