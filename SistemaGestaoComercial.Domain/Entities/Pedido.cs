using System;
using System.Collections.Generic;

namespace SistemaGestaoComercial.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public string NumeroPedido { get; set; }
        public int ClienteId { get; set; }
        public int FuncionarioId { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public DateTime? DataEntrega { get; set; }
        public string Status { get; set; }
        public decimal ValorTotal { get; set; }
        public string Observacoes { get; set; }

        public virtual Cliente Cliente { get; set; }
        public virtual Funcionario Funcionario { get; set; }
        public virtual ICollection<ItemPedido> ItensPedido { get; set; }
    }
}