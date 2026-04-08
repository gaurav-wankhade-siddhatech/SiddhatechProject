
using siddhatechproject.DTO;
using siddhatechproject.Entity;

namespace siddhatechproject.Services
{
    public interface BankServices
    {
       public  Task<IEnumerable<BankAccount>> GetAllBankHolder();
        public  Task<BankAccount> CreateBankAccount(BankAccount bankAccount);
      public   Task<string> UpdateBankAccount(int id, BankAccount bankAccount);

        public Task<string> DeleteBankAccount(int id);

       public  Task<BankAccount> GetAccountHolder(int id);
        public BankAccount GetDTO(BankAccountDTO bankaccoundto);
    }
}
