using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Contracts.Services;
using MiniAcademy.Domain.Core.DTOs;
using MiniAcademy.Helper;

namespace MiniAcademy.Domain.Services;

public class AccountService(IAccountRepository repo) : IAccountService
{
    public Result<int> Register(string username, string password)
    {
        username = username.Trim();
        if (username.Length < 3 || username.Length > 50)
            return Result<int>.Failure("Username must be 3-50 characters.");
        if (password.Length < 15 || password.Length > 128 || string.IsNullOrWhiteSpace(password))
            return Result<int>.Failure("Use a passphrase of 15-128 characters.");
        string hash = PasswordHelper.Hash(password);
        return Result<int>.Success(repo.Create(username, hash));
    }

    public Result<string> Login(string username, string password)
    {
        username = username.Trim();
        string? stored = repo.GetHash(username);
        if (stored == null || !PasswordHelper.Verify(password, stored))
            return Result<string>.Failure("Invalid username or password.");
        return Result<string>.Success(username);
    }

    public Result<List<AccountDto>> Accounts() => Result<List<AccountDto>>.Success(repo.List());
}