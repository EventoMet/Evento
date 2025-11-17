using DomainLayer.Model;
using MongoDB.Driver;
using RepositoryLayer.Database;
using RepositoryLayer.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(MongoDbConfig config)
        {
            var client = new MongoClient(config.ConnectionString);
            var db = client.GetDatabase(config.DatabaseName);
            _users = db.GetCollection<User>(config.UserCollection);
        }

        public async Task<User?> GetByEmail(string email) =>
            await _users.Find(u => u.Email == email).FirstOrDefaultAsync();

        public async Task Create(User user) =>
            await _users.InsertOneAsync(user);
    }
}
}
