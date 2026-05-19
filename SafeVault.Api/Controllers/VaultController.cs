using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeVault.Api.Data;
using SafeVault.Api.Models;
using System.Text.Encodings.Web;

namespace SafeVault.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Base authentication required
    public class VaultController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VaultController(AppDbContext context)
        {
            _context = context;
        }

        // RBAC: Only Admin can access all secrets
        [HttpGet("admin-secrets")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllSecrets()
        {
            var secrets = await _context.VaultItems.ToListAsync();
            return Ok(secrets);
        }

        // Input Validation & SQL Injection Prevention
        [HttpPost("add-secret")]
        [Authorize(Roles = "Admin,User")] // Both roles can add
        public async Task<IActionResult> AddSecret([FromBody] VaultItem item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid input format.");
            }

            // XSS Prevention: Sanitizing output before saving/processing
            var sanitizedName = HtmlEncoder.Default.Encode(item.SecretName);
            var sanitizedValue = HtmlEncoder.Default.Encode(item.SecretValue);

            var safeItem = new VaultItem
            {
                SecretName = sanitizedName,
                SecretValue = sanitizedValue
            };

            // SQL Injection Prevention: 
            // Using Entity Framework Core's native .Add() method. 
            // It automatically parameterizes the inputs, inherently preventing SQL injection.
            _context.VaultItems.Add(safeItem);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Secret securely added to the vault." });
        }
    }
}