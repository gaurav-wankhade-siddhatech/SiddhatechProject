using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace siddhatechproject.Entity
{
    public class BankAccount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; private set; }

        public   required string  accountholder { get; set; }
        public  decimal balance { get; set; }
        public  bool salaryaccount { get; set; }
        public  long mobilenumber { get; set; }


    }
}
