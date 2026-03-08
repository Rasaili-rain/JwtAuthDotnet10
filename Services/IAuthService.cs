using JwtAuthDotnet10.Entities;
using JwtAuthDotnet10.Models;

namespace JwtAuthDotnet10.Services;

public interface IAuthService
{
    Task<User?> RegisterAsync(UserDto req);
    Task<TokenResponseDto?> LoginAsync(UserDto req);
    Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto req);
}
