using Microsoft.EntityFrameworkCore;
using Template.Data;
using Template.DTOs;
using Template.Models;
using Template.Repositories.Interfaces;

namespace Template.Repositories
{
    // This class responsible for data access logic
    public class TenantRepository : ITenantRepository
    {
        private readonly AppDbContext _context;

        public TenantRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Tenant> GetAll()
        {
            return _context.Tenants.Include(t => t.Users).ToList();
        }

        public Tenant GetById(int id)
        {
            return _context.Tenants.Include(t => t.Users).FirstOrDefault(t => t.Id == id);
        }

        public void Add(TenantDto tenantDto)
        {
            if (tenantDto.Users == null)
                throw new Exception("User list is empty");

            Tenant tenant = new Tenant(tenantDto.Name, tenantDto.Phone, tenantDto.Email);

            foreach (var userDto in tenantDto.Users)
            {
                User user = new User(userDto.FirstName, userDto.LastName, userDto.Phone, userDto.Email);
                user.SetTenant(tenant);
                tenant.Users.Add(user);
            }

            _context.Tenants.Add(tenant);
            _context.SaveChanges();
        }

        public bool Update(int id, TenantDto tenantDto)
        {
            Tenant tenant = _context.Tenants.Find(id);
            if (tenant == null)
            {
                return false;
            }
            tenant.SetName(tenantDto.Name);
            tenant.SetPhone(tenantDto.Phone);
            tenant.SetEmail(tenantDto.Email);
            _context.Tenants.Update(tenant);
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            Tenant tenant = _context.Tenants.Find(id);
            if (tenant == null)
            {
                return false;
            }
            _context.Tenants.Remove(tenant);
            _context.SaveChanges();
            return true;
        }
    }
}
