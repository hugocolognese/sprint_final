using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class PedidoSincronizacaoDTO
    {
        [Required(ErrorMessage = "Informe o canal")]
        public string Canal { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o código do pedido externo")]
        public string CodigoPedidoExterno { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o SKU do produto")]
        public string Sku { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "A quantidade deve ser ao menos 1")]
        public int Quantidade { get; set; }
    }

    public class SincronizarPedidosDTO
    {
        [Required(ErrorMessage = "Informe ao menos um pedido para sincronizar")]
        public List<PedidoSincronizacaoDTO> Pedidos { get; set; } = new();
    }
}
