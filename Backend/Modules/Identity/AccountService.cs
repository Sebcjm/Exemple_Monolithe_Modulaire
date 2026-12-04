using ECommerce.Identity;
using Microsoft.EntityFrameworkCore;

public class AccountService : IAccountService
{
    private readonly IdentityDbContext _db;

    public AccountService(IdentityDbContext db)
    {
        _db = db;
    }

    public async Task<AccountResponse> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.MotDePasse)
            || string.IsNullOrWhiteSpace(request.Societe))
        {
            throw new ArgumentException("Tous les champs sont obligatoires.");
        }

        string email = request.Email.Trim();

        bool existe = await _db.Accounts.AnyAsync(account => account.Email == email);
        // règle métier pour le cas où un compte avec cet email existe.
        if (existe)
        {
            throw new InvalidOperationException("Cet email est déjà utilisé.");
        }

        var account = new Account
        {
            Email = email,
            MotDePasse = request.MotDePasse,
            Societe = request.Societe.Trim(),
            DateDeCreation = DateTimeOffset.UtcNow
        };

        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();

        return new AccountResponse(account.Id, account.Email, account.Societe);
    }
}