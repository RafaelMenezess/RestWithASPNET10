using RestWithASPNET10.Data.DTO.V1;
using RestWithASPNET10.Hyppermedia.Utils;

namespace RestWithASPNET10.Services
{
    public interface IPersonServices
    {
        PersonDTO Create(PersonDTO person);
        PersonDTO FindById(long id);
        List<PersonDTO> FindAll();
        PersonDTO Update(PersonDTO person);
        void Delete(long id);
        PersonDTO Disable(long id);
        List<PersonDTO> FindByName(string firstName, string lastName);
        PagedSearchDTO<PersonDTO> FindWithPagedSearch(string name, string sortDirection, int pageSize, int page);

    }
}
