using System;
using System.Collections.Generic;
using System.Text;

namespace Papelaria.Model
{
    public class VendaResumo
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public string ClienteNome { get; set; } = "";
        public string FormaPagamento { get; set; } = "";
        public decimal Total { get; set; }
        public string Status { get; set; } = "";

        public record FiltroListaVendas(DateTime De, DateTime Ate, string? Status, string? Pagamento);
    }
}