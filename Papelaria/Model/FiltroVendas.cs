using System;
using System.Collections.Generic;
using System.Text;

namespace Papelaria.Model
{
    public class FiltroVendas
    {
        public DateTime De { get; set; }
        public DateTime Ate { get; set; }

        public string? Status { get; set; }
        public string? Pagamento { get; set; }
    }
}
