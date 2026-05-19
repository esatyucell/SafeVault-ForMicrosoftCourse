using System.ComponentModel.DataAnnotations;

namespace SafeVault.Api.Models
{
    public class VaultItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string SecretName { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string SecretValue { get; set; } = string.Empty;
    }
}