public interface IAccountService
{
    Task<AccountResponse> RegisterAsync(RegisterRequest request);
}