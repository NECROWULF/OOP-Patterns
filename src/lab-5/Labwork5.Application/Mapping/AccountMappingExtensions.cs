using Lab5.Domain.Accounts;
using Labwork5.Application.Contracrs.Accounts.Models;

namespace Labwork.Application.Mapping;

public static class AccountMappingExtensions
{
    public static AccountDto MapToDto(this Account account)
    {
        return new AccountDto(account.Number.Number, account.Pin.Value, account.Balance.Amount);
    }
}
