using RepositoryLayer.Database;
using RepositoryLayer.IRepository;
using RepositoryLayer.Repository;
using ServiceLayer.Service;

var builder = WebApplication.CreateBuilder(args);

// Read Mongo config
var mongoConfig = builder.Configuration.GetSection("MongoDbConfig").Get<MongoDbConfig>();
builder.Services.AddSingleton(mongoConfig);

// Repos
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddScoped<AuthService>();

// Controllers
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();