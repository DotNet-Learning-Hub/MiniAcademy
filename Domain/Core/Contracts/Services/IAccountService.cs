using MiniAcademy.Common;
using MiniAcademy.Domain.Core.DTOs;

namespace MiniAcademy.Domain.Core.Contracts.Services;

public interface IAccountService
{
    Result<int> Register(string username, string password);
    Result<string> Login(string username, string password);
    Result<List<AccountDto>> Accounts();
}