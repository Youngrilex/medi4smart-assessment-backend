using System.Threading.Tasks;
using MediSmart.Api.Models;

namespace MediSmart.Api.Service
{
    public interface IRegistrationService
    {
        Registration Create(Registration registration);
        Registration GetById(int id);
        Registration Update(int id, Registration updated);
        bool Delete(int id);
        List<Registration> GetAll();
    }


}