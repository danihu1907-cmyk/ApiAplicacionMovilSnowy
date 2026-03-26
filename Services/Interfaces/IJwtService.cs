using System;

namespace AReyes.Services.Interfaces
{
    public interface IJwtService
    {
        // Genera un token JWT para un usuario
        string GenerateToken(string userId, string email, string tipoUsuario, string? nombre = null);
    }
}