using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    public interface IUsersService
    {
        List<LibraryUser> GetAllUsers();
        LibraryUser AddUser(LibraryUser user);
        LibraryUser? UpdateUser(int id, LibraryUser updatedUser);
        bool DeleteUser(int id);
    }
}