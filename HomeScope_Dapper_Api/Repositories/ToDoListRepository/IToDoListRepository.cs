using HomeScope_Dapper_Api.DTOs.ToDoListDTOs;

namespace HomeScope_Dapper_Api.Repositories.ToDoListRepository
{
    public interface IToDoListRepository
    {
        Task<List<ResultToDoListDto>> GetAllToDoListsAsync();
        Task CreateToDoList(CreateToDoListDto createToDoListDto);

        Task<bool> DeleteToDoList(int toDoListId);
        Task<bool> UpdateToDoList(int toDoListId, UpdateToDoListDto updateToDoListDto);
        Task<GetToDoListDto?> GetToDoListByIdAsync(int toDoListId);
        Task<List<ResultToDoListDto>> GetLatestToDoListsAsync();
    }
}
