using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{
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
        public async Task<ActionResult<Transaction>> Create([FromBody] TransactionForm transactionForm) => Ok(await _transactionServices.Create(transactionForm));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<Transaction>> Update([FromBody] TransactionUpdate transactionUpdate, Guid id) => Ok(await _transactionServices.Update(id , transactionUpdate));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<Transaction>> Delete(Guid id) =>  Ok( await _transactionServices.Delete(id));
        
    }
}
