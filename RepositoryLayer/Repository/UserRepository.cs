using DomainLayer.Model;
using MongoDB.Driver;
using RepositoryLayer.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repository
{
    public class UserRepository
    {
        private readonly MongoDbContext _context;


        public UserRepository(MongoDbContext context)
        {
            _context = context;
        }


        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.Find(u => u.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();
        }


        public async Task<User?> GetByIdAsync(string id)
        {
            return await _context.Users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }


        public async Task CreateAsync(User user)
        {
            await _context.Users.InsertOneAsync(user);
        }
    }
}
