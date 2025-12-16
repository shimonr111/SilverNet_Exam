using Template.Data;
using Template.DTOs;
using Template.Models;
using Template.Repositories.Interfaces;

namespace Template.Repositories
{
    // This class responsible for data access logic
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) 
        {
            _context = context;
        }

        public IEnumerable<User> GetAll()
        {
            IEnumerable<User> list = _context.Users.ToList();
            return list;
        }

        public User GetById(int id)
        {
            User User = _context.Users.Find(id);
            return User;
        }

        public User Add(UserDto userDto)
        {
            User user = new User(userDto.FirstName, userDto.LastName, userDto.Phone, userDto.Email);
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool Update(int id, UserDto userDto)
        {
            User user = _context.Users.Find(id);
            if (user == null)
            {
                return false;
            }
            user.SetFirstName(userDto.FirstName);
            user.SetFirstName(userDto.LastName);
            user.SetPhone(userDto.Phone);
            user.SetEmail(userDto.Email);
            _context.Users.Update(user);
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            User User = _context.Users.Find(id);
            if (User == null)
            {
                return false;
            }
            _context.Users.Remove(User);
            _context.SaveChanges();
            return true;
        }
    }
}
