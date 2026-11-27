using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LR_3.Models;

public class ClientDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("full_name")]
    public string FullName { get; set; } = string.Empty;

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("age")]
    public int Age { get; set; }

    [BsonElement("driving_experience_years")]
    public int DrivingExperienceYears { get; set; }

    [BsonElement("balance")]
    public decimal Balance { get; set; }

    [BsonElement("blocked_deposit")]
    public decimal BlockedDeposit { get; set; }
}