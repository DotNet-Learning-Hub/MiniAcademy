using MiniAcademy.Domain.Core.DTOs;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface IAccountRepository
{
    int Create(string username, string hash);
    string? GetHash(string username);
    List<AccountDto> List();
}