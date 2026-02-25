using System.Security.Claims;

namespace ABC.Employees.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(int userId, string username, string role);
    ClaimsPrincipal? ValidateToken(string token);
    int? GetUserIdFromToken(string token);
}
