using Template.DTOs;
using Template.Models;

namespace Template.Repositories.Interfaces
{
    public interface ITenantRepository
    {
        IEnumerable<Tenant> GetAll();
        Tenant GetById(int id);
        void Add(TenantDto tenantDto);
        bool Update(int id, TenantDto tenantDto);
        bool Delete(int id);
    }
}
