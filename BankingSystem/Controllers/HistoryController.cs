using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Interfaces;
using BankingSystem.Web.Controller;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly IHistoryService _historyService;

        public HistoryController(IHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetHistory(int customerId, int page = 1, int size = 10)
        {
            var history = await _historyService.GetByCustomerId(customerId);
            return Ok(history);
        }


    }
}
