namespace MercadoDeepzDesktop.Models
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        public string Origem { get; set; }
        public string Destino { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
    }
}
