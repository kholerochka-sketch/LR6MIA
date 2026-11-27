using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LR_3.Models;

public class CarDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("brand")]
    public string Brand { get; set; } = string.Empty;

    [BsonElement("model")]
    public string Model { get; set; } = string.Empty;

    [BsonElement("license_plate")]
    public string LicensePlate { get; set; } = string.Empty;

    [BsonElement("class")]
    [BsonRepresentation(BsonType.String)]
    public CarClass Class { get; set; } = CarClass.Economy;

    [BsonElement("daily_rate")]
    public decimal DailyRate { get; set; }

    [BsonElement("mileage")]
    public int Mileage { get; set; }

    [BsonElement("is_available")]
    public bool IsAvailable { get; set; } = true;
}