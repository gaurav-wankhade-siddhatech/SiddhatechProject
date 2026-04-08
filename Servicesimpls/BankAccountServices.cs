using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using siddhatechproject.DTO;
using siddhatechproject.Entity;
using siddhatechproject.Exceptions;
using siddhatechproject.Respository;
using siddhatechproject.Services;

namespace siddhatechproject.Servicesimpls
{
    public class BankAccountServices : BankServices
    {
        private readonly ApplicationContext _context;


        private readonly IMapper _mapper;

        public BankAccountServices(ApplicationContext context, IMapper _mappper) 
        {
            this._context = context;
            this._mapper = _mappper;
        }

      


        async Task<BankAccount> CreateBankAccount(BankAccount bankAccount)
        {
            //_context.BankAccounts.Add(bankAccount);  
            // await _context.SaveChangesAsync();
            await _context.Database.ExecuteSqlRawAsync("execute Insert_Account_holder @name ,@accountBalance ,@isSalary ,@mobileNumber ",
                new SqlParameter("@name", bankAccount.accountholder),
                new SqlParameter("@accountBalance", bankAccount.balance),
                new SqlParameter("@isSalary", bankAccount.salaryaccount),
                new SqlParameter("@mobileNumber", bankAccount.mobilenumber)
                );
            return bankAccount;
        }

       async Task<string> DeleteBankAccount(int id)
        {
           var account= _context.BankAccounts.Find(id);
            if (account != null)
            {
                //_context.BankAccounts.Remove(account);
                //await _context.SaveChangesAsync();
                           await _context.Database.ExecuteSqlRawAsync("execute deleteById_AccountHolder @accountid",
                   new SqlParameter("@accountid", id)
                        );
                return "Bank Holder deleted";

            }
            else
            {
                throw new BankHolderNotExist("Bank Holder not exit");
            }
           // return "Bank Holder failed to delete";

        }

         async Task<IEnumerable<BankAccount>> GetAllBankHolder()
        {
            // var accounts=await _context.BankAccounts.ToListAsync();
            var accounts = await _context.BankAccounts.FromSqlRaw("execute GetAll_AccountHolder")
              .ToListAsync();
            return accounts;

        }

        async  Task<string> UpdateBankAccount(int id, BankAccount bankAccount)
        {
            var account = _context.BankAccounts.Find(id);
            if (account == null)
            {
                throw new BankHolderNotExist("Account holder not exited");
                //return "Account does not exit";
            }
            //account.accountholder = bankAccount.accountholder;
            //account.salaryaccount= bankAccount.salaryaccount;
            //account.mobilenumber= bankAccount.mobilenumber;
            //account.balance= bankAccount.balance;

            //await _context.SaveChangesAsync();

            await 
                _context.Database.ExecuteSqlRawAsync("execute Update_AccountHolder @Accountid, @name,@accountbalance,@isSalary,@mobileNumber",
                new SqlParameter("@name", bankAccount.accountholder),
                new SqlParameter("@accountbalance", bankAccount.balance),
                new SqlParameter("isSalary", bankAccount.salaryaccount),
                new SqlParameter("@mobileNumber", bankAccount.mobilenumber),
                new SqlParameter("@Accountid",id)
                );

            return "Account details updated";

        }

         async Task<BankAccount> BankServices.GetAccountHolder(int id)
        {
            //  var account=await _context.BankAccounts.FindAsync(id);
          
            
            var account = (await _context.BankAccounts
                .FromSqlRaw("EXEC GetById_AccountHolder @accountId",
                new SqlParameter("@accountId", id))
                .AsNoTracking()      
                .ToListAsync())      
                .FirstOrDefault();

            return account;

        }

        Task<IEnumerable<BankAccount>> BankServices.GetAllBankHolder()
        {
            return GetAllBankHolder();
        }

        Task<BankAccount> BankServices.CreateBankAccount(BankAccount bankAccount)
        {
            return CreateBankAccount(bankAccount);
        }

        Task<string> BankServices.UpdateBankAccount(int id, BankAccount bankAccount)
        {
            return UpdateBankAccount(id, bankAccount);
        }

        Task<string> BankServices.DeleteBankAccount(int id)
        {
            return DeleteBankAccount(id);
        }

        BankAccount BankServices.GetDTO(BankAccountDTO bankaccoundto)
        {
            return _mapper.Map<BankAccount>(bankaccoundto);
        }
    }
}
