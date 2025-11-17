using DomainLayer.Model;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Database
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;


        public MongoDbContext(IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            _db = client.GetDatabase(settings.DatabaseName);
        }


        public IMongoCollection<User> Users => _db.GetCollection<User>("Users");
    }
}
