using System.ComponentModel.DataAnnotations;

namespace JetWay.Business.DTOs
{
    public class PaymentInputDto
    {
        [Required]
        public string CardBrand { get; set; } = string.Empty;

        [Required]
        [StringLength(4, MinimumLength = 4)]
        public string CardLast4 { get; set; } = string.Empty;
    }
}
