using System.Text.Json.Serialization;

namespace Template.Models
{
    // This class is a model that representing the table structure in code
    public class User
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public DateTime CreationDate { get; private set; }
        public int? TenantId { get; private set; }
        [JsonIgnore]
        public Tenant Tenant { get; private set; }

        // Constructor of User class
        public User (string firstName, string lastName, string phone, string email)
        {
            SetFirstName(firstName);
            SetLastName(lastName);
            SetPhone(phone);
            SetEmail(email);
            SetDateTime();
        }

        public void SetFirstName(string firstName)
        {
            if (firstName == null) throw new Exception("firstName value is null");
            FirstName = firstName;
        }

        public void SetLastName(string lastName)
        {
            if (lastName == null) throw new Exception("lastName value is null");
            LastName = lastName;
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

        public void SetTenant(Tenant tenant)
        {
            if (tenant == null) throw new Exception("Tenant is null");
            Tenant = tenant;
            TenantId = tenant.Id;
        }
    }
}
