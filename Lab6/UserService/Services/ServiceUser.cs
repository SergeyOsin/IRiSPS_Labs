using System.Security.Cryptography;
using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using UserService.Models;

namespace User.Models;

public class ServiceUser
{
    private const int PasswordIterations = 210_000;
    private readonly IMongoCollection<User> _users;

    public ServiceUser(IOptions<DBSettings> dataSet)
    {
        var client = new MongoDBContext(dataSet);
        _users = client.Users;
        _users.Indexes.CreateOne(new CreateIndexModel<User>(
            Builders<User>.IndexKeys.Ascending(user => user.Username),
            new CreateIndexOptions<User>
            {
                Unique = true,
                PartialFilterExpression = Builders<User>.Filter.Type(
                    user => user.Username,
                    BsonType.String)
            }));
    }

    public async Task<User?> FindByUsernameAsync(string username) =>
        await _users.Find(user => user.Username == NormalizeUsername(username)).FirstOrDefaultAsync();

    public async Task<User?> RegisterAsync(RegisterRequest request)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var passwordHash = Rfc2898DeriveBytes.Pbkdf2(
            request.Password,
            salt,
            PasswordIterations,
            HashAlgorithmName.SHA256,
            32);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = NormalizeUsername(request.Username),
            Name = request.Name.Trim(),
            PasswordHash = Convert.ToBase64String(passwordHash),
            PasswordSalt = Convert.ToBase64String(salt)
        };

        try
        {
            await _users.InsertOneAsync(user);
            return user;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Code == 11000)
        {
            return null;
        }
    }

    public static bool VerifyPassword(string password, User user)
    {
        try
        {
            var salt = Convert.FromBase64String(user.PasswordSalt);
            var expectedHash = Convert.FromBase64String(user.PasswordHash);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                PasswordIterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public async Task<List<User>> GetAllAsync() =>
        await _users.Find(_ => true).ToListAsync();

    public async Task<User?> GetByIdAsync(Guid id) =>
        await _users.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(Guid id, string newName)
    {
        var update = Builders<User>.Update
            .Set(x => x.Name, newName);

        await _users.UpdateOneAsync(x => x.Id == id, update);
    }

    public async Task DeleteAsync(Guid id) =>
        await _users.DeleteOneAsync(x => x.Id == id);

    public async Task IncrementRegisteredObjects(Guid userId)
    {
        var update = Builders<User>.Update
            .Inc(x => x.RegisteredObjects, 1);

        await _users.UpdateOneAsync(
            x => x.Id == userId,
            update);
    }

    public async Task DecrementRegisteredObjects(Guid userId)
    {
        var delete = Builders<User>.Update.Inc(x=>x.RegisteredObjects, -1);
        await _users.UpdateOneAsync(x => x.Id == userId, delete);
    }
    
    public async Task ResetAllRegisteredObjectsAsync()
    {
        var filter = Builders<User>.Filter.Gt(x => x.RegisteredObjects, 0);
        var update = Builders<User>.Update.Set(x => x.RegisteredObjects, 0);
    
        await _users.UpdateManyAsync(filter, update);
    }

    private static string NormalizeUsername(string username) => username.Trim().ToLowerInvariant();
}