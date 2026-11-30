using System;
using System.Collections.Generic;
using System.Text;

namespace ObjetosPerdidosUCB.Core.DTOs
{
    public class ResolverReclamoDto
    {
        // Valores permitidos: "aprobado" o "rechazado"
        public string Estado { get; set; } = null!;

        public string? Observacion { get; set; }
    }
}
