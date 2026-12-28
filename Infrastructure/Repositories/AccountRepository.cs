using Dapper;
using Microsoft.Data.SqlClient;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.DTOs;

namespace MiniAcademy.Infrastructure.Repositories;

public class AccountRepository(string connectionString) : IAccountRepository
{
    public int Create(string username, string hash)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.ExecuteScalar<int>("""
                                     INSERT dbo.Accounts(Username,PasswordHash)
                                     OUTPUT INSERTED.AccountId VALUES(@Username,@Hash)
                                     """, new { Username=username, Hash=hash });
    }

    public string? GetHash(string username)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.QuerySingleOrDefault<string>(
            "SELECT PasswordHash FROM dbo.Accounts WHERE Username=@Username", new { Username=username });
    }

    public List<AccountDto> List()
    {
        using var cn = new SqlConnection(connectionString);
        return cn.Query<AccountDto>(
            "SELECT AccountId,Username FROM dbo.Accounts ORDER BY AccountId").ToList();
    }
}