using AutoMapper;
using siddhatechproject.DTO;
using siddhatechproject.Entity;

namespace siddhatechproject.Mapping
{
    public class AutoMapperConfig : Profile
    {

       public AutoMapperConfig() 
        { 
            CreateMap<BankAccountDTO, BankAccount>();
        }    



    }
}
