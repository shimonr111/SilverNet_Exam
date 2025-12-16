using Template.DTOs;

namespace Template.Models
{
    public class Tenant
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public DateTime CreationDate { get; private set; }
        public List<User> Users { get; private set; } = new List<User>();

        // Constructor of Tenant class
        public Tenant(string name, string phone, string email)
        {
            SetName(name);
            SetPhone(phone);
            SetEmail(email);
            SetDateTime();
        }

        public void SetName(string name)
        {
            if (name == null) throw new Exception("name value is null");
            Name = name;
        }

        public void SetPhone(string phone)
        {
            //if (!phone.StartsWith("05")) throw new Exception("Wrong phone pattern");
            Phone = phone;
        }

        public void SetEmail(string email)
        {
            //if (!email.Contains("@")) throw new Exception("Wrong email pattern");
            Email = email;
        }

        public void SetDateTime()
        {
            CreationDate = DateTime.Now;
        }
    }
}
