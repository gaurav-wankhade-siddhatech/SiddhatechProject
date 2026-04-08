namespace siddhatechproject.DTO
{
    public class BankAccountDTO
    {
        public required string accountholder { get; set; }
        public decimal balance { get; set; }
        public bool salaryaccount { get; set; }
        public long mobilenumber { get; set; }
    }
}
