using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestaoComercial.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required]
        public string Perfil { get; set; } // Admin, Vendedor, Gerente

        public bool Ativo { get; set; } = true;
        public DateTime? UltimoAcesso { get; set; }
    }
}