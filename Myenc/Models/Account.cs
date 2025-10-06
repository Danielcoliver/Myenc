namespace MyEncapsulatedApi.Models
{
public class Account
{
// Campos privados (dados sensíveis protegidos)
private decimal _balance;
private string _password;


// Propriedades públicas controladas
public Guid Id { get; private set; } = Guid.NewGuid();
public string OwnerName { get; private set; }


public Account(string ownerName, string password, decimal initialBalance = 0)
{
OwnerName = ownerName;
_password = password;
_balance = initialBalance;
}


// Métodos públicos expostos (controlam o acesso ao estado interno)
public bool Deposit(decimal amount)
{
if (amount <= 0) return false;
_balance += amount;
return true;
}


public bool Withdraw(decimal amount, string password)
{
if (password != _password || amount <= 0 || amount > _balance)
return false;


_balance -= amount;
return true;
}


public decimal GetBalance(string password)
{
if (password != _password) throw new UnauthorizedAccessException("Senha incorreta.");
return _balance;
}


public void ChangePassword(string oldPass, string newPass)
{
if (oldPass != _password) throw new UnauthorizedAccessException("Senha incorreta.");
_password = newPass;
}
}
}