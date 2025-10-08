using System;

namespace SistemaGestaoComercial.Domain.Entities
{
    public class MovimentacaoEstoque
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string TipoMovimentacao { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; } = DateTime.Now;
        public string Motivo { get; set; }
        public string Observacoes { get; set; }

        public virtual Produto Produto { get; set; }
    }
}