using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestaoComercial.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SKU é obrigatório")]
        [StringLength(20)]
        public string Sku { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(500)]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "Preço de compra é obrigatório")]
        [Range(0.01, 999999.99)]
        public decimal PrecoCompra { get; set; }

        [Required(ErrorMessage = "Preço de venda é obrigatório")]
        [Range(0.01, 999999.99)]
        public decimal PrecoVenda { get; set; }

        [Required(ErrorMessage = "Quantidade em estoque é obrigatória")]
        [Range(0, int.MaxValue)]
        public int QuantidadeEstoque { get; set; }

        [Range(0, int.MaxValue)]
        public int EstoqueMinimo { get; set; }

        [StringLength(50)]
        public string Categoria { get; set; }

        public int? FornecedorId { get; set; }
        public bool Ativo { get; set; } = true;

        public virtual Fornecedor Fornecedor { get; set; }
        public virtual ICollection<ItemPedido> ItensPedido { get; set; }
        public virtual ICollection<MovimentacaoEstoque> Movimentacoes { get; set; }
    }
}