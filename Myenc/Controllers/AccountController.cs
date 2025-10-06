using Microsoft.AspNetCore.Mvc;
using MyEncapsulatedApi.Services;


namespace MyEncapsulatedApi.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
private readonly IAccountService _service;


public AccountController(IAccountService service)
{
_service = service;
}


[HttpPost]
public IActionResult Create(string owner, string password)
{
var acc = _service.Create(owner, password);
return Created($"/api/account/{acc.Id}", acc);
}


[HttpGet]
public IActionResult GetAll() => Ok(_service.GetAll());


[HttpGet("{id}/balance")]
public IActionResult GetBalance(Guid id, string password)
{
try
{
var balance = _service.GetBalance(id, password);
return Ok(new { balance });
}
catch (UnauthorizedAccessException ex)
{
return Unauthorized(ex.Message);
}
}


[HttpPost("{id}/deposit")]
public IActionResult Deposit(Guid id, decimal amount)
{
return _service.Deposit(id, amount) ? Ok("Depósito realizado.") : BadRequest("Falha no depósito.");
}


[HttpPost("{id}/withdraw")]
public IActionResult Withdraw(Guid id, decimal amount, string password)
{
return _service.Withdraw(id, amount, password) ? Ok("Saque realizado.") : BadRequest("Falha no saque.");
}
}
}