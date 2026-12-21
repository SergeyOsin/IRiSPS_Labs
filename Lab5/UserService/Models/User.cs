using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace User.Models
{
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        public Guid Id { get; set; }
        [BsonElement("Name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("Username")]
        [JsonIgnore]
        public string Username { get; set; } = string.Empty;

        [BsonElement("PasswordHash")]
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        [BsonElement("PasswordSalt")]
        [JsonIgnore]
        public string PasswordSalt { get; set; } = string.Empty;

        [BsonElement("RegisteredObjects")]
        public int RegisteredObjects { get; set; } = 0;
    }
}
