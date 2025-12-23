using BankingSystem.Application.Interfaces; 
using BankingSystem.Domain.Entities; 
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Web.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(CustomerDto customerDto)
        {
            var customer = new CustomerEntity
            {
                FullName = customerDto.FullName,
                Email = customerDto.Email,
                Balance = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _customerService.AddAsync(customer);

            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var customer = await _customerService.GetById(id);
            if (customer == null)
            {
                return NotFound();
            }

            return Ok();
        }


        [HttpPut("deposit")]
        public async Task<IActionResult> Deposit(decimal amount, int customerId)
        {
            await _customerService.Deposit(amount, customerId);

            return Ok();
        }

        [HttpPut("withdraw")]
        public async Task<IActionResult> Withdraw(decimal amount, int customerId)
        {
            await _customerService.Withdraw(amount, customerId);
            return Ok();
        }
    }

    public class CustomerDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
