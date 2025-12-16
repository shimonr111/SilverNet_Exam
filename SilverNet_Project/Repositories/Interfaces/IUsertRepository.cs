using Template.DTOs;
using Template.Models;

namespace Template.Repositories.Interfaces
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User GetById(int id);
        User Add(UserDto user);
        bool Update(int id, UserDto userDto);
        bool Delete(int id);
    }
}
