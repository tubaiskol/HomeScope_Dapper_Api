using HomeScope_Dapper_Api.DTOs.ContactDTOs;

namespace HomeScope_Dapper_Api.Repositories.ContactRepository
{
    public interface IContactRepository
    {
        Task<List<ResultContactDto>> GetAllContactsAsync();
        Task<List<ResultContactDto>> GetLatestContactsAsync();
        Task<int> CreateContactAsync(CreateContactDto contactDto);
        Task<bool> DeleteContactAsync(int contactId);
        Task<GetContactDto?> GetContactByIdAsync(int contactId);
    }
}
