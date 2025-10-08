using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestaoComercial.Domain.Entities
{
    public class Fornecedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Razão Social é obrigatória")]
        [StringLength(150)]
        public string RazaoSocial { get; set; }

        [StringLength(150)]
        public string NomeFantasia { get; set; }

        [Required(ErrorMessage = "CNPJ é obrigatório")]
        [StringLength(14)]
        public string Cnpj { get; set; }

        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public bool Ativo { get; set; } = true;

        public virtual ICollection<Produto> Produtos { get; set; }
    }
}