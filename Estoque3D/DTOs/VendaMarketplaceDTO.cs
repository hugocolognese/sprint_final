using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class VendaMarketplaceDTO
    {
        [Required(ErrorMessage = "Informe o canal de venda")]
        public string Canal { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o código do pedido externo")]
        [MaxLength(60)]
        public string CodigoPedidoExterno { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o produto")]
        public int ProdutoEstoqueId { get; set; }

        [Range(1, 10000, ErrorMessage = "A quantidade vendida deve ser ao menos 1")]
        public int QuantidadeVendida { get; set; }

        [Range(0.01, 100000, ErrorMessage = "O valor unitário deve ser maior que zero")]
        public decimal? ValorUnitarioPersonalizado { get; set; }

        [Range(0, 99, ErrorMessage = "A taxa personalizada deve estar entre 0 e 99")]
        public decimal? TaxaMarketplacePersonalizada { get; set; }

        public string StatusPedido { get; set; } = "Pago";
    }
}
