using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class TransactionsController : BaseController
    {
        private readonly ITransactionServices _transactionServices;

        public TransactionsController(ITransactionServices transactionServices)
        {
            _transactionServices = transactionServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<TransactionDto>>> GetAll([FromQuery] TransactionFilter filter) => Ok(await _transactionServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<Transaction>> Create([FromBody] TransactionForm transactionForm) => Ok(await _transactionServices.Create(transactionForm, Language));

        
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDto>> Get(Guid id) => Ok(await _transactionServices.GetById(id, Language));
        [HttpGet("PriceRange")]
        public async Task<ActionResult<PriceRangeDto>> GetPriceRange() => Ok(await _transactionServices.GetPriceRange());

        
      
        
    }
}
