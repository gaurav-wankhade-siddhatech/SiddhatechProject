
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using siddhatechproject.DTO;
using siddhatechproject.Entity;
using siddhatechproject.Mapping;
using siddhatechproject.Services;

    namespace siddhatechproject.Controllers
    {
        [ApiController]
        [Route("bank")]
        public class BankAccountController: ControllerBase
        {

            private readonly BankServices _services;


             
            public BankAccountController(BankServices services)
            {
                this._services = services;
           }
            [HttpPost("Create-Holder")]
            public async Task<IActionResult> CreateBankHolder( [FromBody] BankAccountDTO bankAccountDTO)
            {
            var bankaccount=_services.GetDTO(bankAccountDTO);
        
            var message = await _services.CreateBankAccount(bankaccount);
               
                return Ok(message);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetAccountHolder(int id)
            {
                var message = await _services.GetAccountHolder(id);
                if (message != null)
                    return Ok(message);
                else
                    return NotFound("Account Holder does not exist");
            }

            [HttpGet("All-Holder")]
                public async Task<IActionResult> GetAllAccount()
                {
                var message = await _services.GetAllBankHolder();
                return Ok(message);
                }

            [HttpPut("Update-Holder/{id}")]
            public async Task<IActionResult> UpdateBankHolder(int id,[FromBody] BankAccountDTO bankAccountDTO)
            {

            var bankaccount = _services.GetDTO(bankAccountDTO);

            var message = await _services.UpdateBankAccount(id, bankaccount);
                return Ok(message);
            }

            [HttpDelete("Delete-Holder/{id}")]
            public async Task<IActionResult> DeleteBankHolder(int id)
            {
                var message = await _services.DeleteBankAccount(id);
                return Ok(message);
            }


            [HttpGet]
            public async Task<IActionResult> Greeting()
        {
            return Ok("welcome !!");
        }
        }
    }
