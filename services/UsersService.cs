using System.Text.Json;
using LibrarySystem.Models;

namespace LibrarySystem.Services
{
    public class UsersService : IUsersService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public UsersService(IWebHostEnvironment environment)
        {
            _filePath = Path.Combine(environment.ContentRootPath, "users.json");
        }

        public List<LibraryUser> GetAllUsers()
        {
            return ReadUsers();
        }

        public LibraryUser AddUser(LibraryUser user)
        {
            var users = ReadUsers();
            user.Id = users.Count == 0 ? 1 : users.Max(existingUser => existingUser.Id) + 1;
            users.Add(user);
            WriteUsers(users);

            return user;
        }

        public LibraryUser? UpdateUser(int id, LibraryUser updatedUser)
        {
            var users = ReadUsers();
            var user = users.FirstOrDefault(existingUser => existingUser.Id == id);

            if (user is null)
            {
                return null;
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Phone = updatedUser.Phone;

            WriteUsers(users);
            return user;
        }

        public bool DeleteUser(int id)
        {
            var users = ReadUsers();
            var user = users.FirstOrDefault(existingUser => existingUser.Id == id);

            if (user is null)
            {
                return false;
            }

            users.Remove(user);
            WriteUsers(users);
            return true;
        }

        private List<LibraryUser> ReadUsers()
        {
            var json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<LibraryUser>>(json, _jsonOptions)
                ?? throw new InvalidDataException("The users.json file must contain a JSON array.");
        }

        private void WriteUsers(List<LibraryUser> users)
        {
            var json = JsonSerializer.Serialize(users, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}