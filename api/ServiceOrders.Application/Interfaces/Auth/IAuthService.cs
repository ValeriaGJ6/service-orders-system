using ServiceOrders.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.Text;
using ServiceOrders.Application.DTOs.Login;

namespace ServiceOrders.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<string?> AuthenticateAsync(LoginRequest loginRequest);
    }
}
