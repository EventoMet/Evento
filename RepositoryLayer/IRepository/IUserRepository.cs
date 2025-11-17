using DomainLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.IRepository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmail(string email);
        Task Create(User user);
    }
}
