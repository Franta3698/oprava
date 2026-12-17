using UTB.Casino.Application.ViewModels;
namespace UTB.Casino.Domain.Abstraction;
public interface IAuthenticationAppService
{
 Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterViewModel model);
 Task<bool> LoginAsync(LoginViewModel model);
 Task LogoutAsync();
}
