using MyEncapsulatedApi.Models;


namespace MyEncapsulatedApi.Services
{
public interface IAccountService
{
Account Create(string owner, string password);
IEnumerable<Account> GetAll();
decimal GetBalance(Guid id, string password);
bool Deposit(Guid id, decimal amount);
bool Withdraw(Guid id, decimal amount, string password);
}
}