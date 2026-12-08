using Dapper;
using HomeScope_Dapper_Api.DTOs.ContactDTOs;
using HomeScope_Dapper_Api.Models.DapperContext;

namespace HomeScope_Dapper_Api.Repositories.ContactRepository
{
    public class ContactRepository : IContactRepository
    {
        private readonly Context _context;
        public ContactRepository(Context context)
        {
            _context = context;
        }
        public async Task<int> CreateContactAsync(CreateContactDto contactDto)
        {
            const string query = """
                INSERT INTO Contact (Name, Subject, Email, Message, SendDate)
                OUTPUT INSERTED.ContactID
                VALUES (@Name, @Subject, @Email, @Message, @SendDate)
                """;
            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleAsync<int>(query, contactDto);
            }
        }

        public async Task<bool> DeleteContactAsync(int contactId)
        {
            const string query = "DELETE FROM Contact WHERE ContactID = @contactId";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { contactId }) > 0;
            }
        }

        public async Task<List<ResultContactDto>> GetAllContactsAsync()
        {
            string query = "SELECT * FROM Contact";
            using (var connection = _context.CreateConnection())
            {
                var contacts = await connection.QueryAsync<ResultContactDto>(query);
                return contacts.ToList();
            }
        }

        public async Task<GetContactDto?> GetContactByIdAsync(int contactId)
        {
            string query = "SELECT * FROM Contact WHERE ContactID = @ContactId";
            var parameters = new DynamicParameters();
            parameters.Add("@ContactId", contactId);
            using (var connection = _context.CreateConnection())
            {
                var contact = await connection.QueryFirstOrDefaultAsync<GetContactDto>(query, parameters);
                return contact;
            }
        }

        public async Task<List<ResultContactDto>> GetLatestContactsAsync()
        {
            const string query = """
                SELECT TOP (4) ContactID, Name, Subject, Email, Message, SendDate
                FROM Contact
                ORDER BY SendDate DESC, ContactID DESC
                """;
            using (var connection = _context.CreateConnection())
            {
                var contacts = await connection.QueryAsync<ResultContactDto>(query);
                return contacts.ToList();
            }
        }
    }
}
