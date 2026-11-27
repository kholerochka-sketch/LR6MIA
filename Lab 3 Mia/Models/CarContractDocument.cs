using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LR_3.Models;

public class CarContractDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("client_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ClientId { get; set; } = string.Empty;

    [BsonElement("car_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CarId { get; set; } = string.Empty;

    [BsonElement("days")]
    public int Days { get; set; } = 1;

    [BsonElement("insurance")]
    [BsonRepresentation(BsonType.String)]
    public InsuranceType Insurance { get; set; } = InsuranceType.Basic;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public ContractStatus Status { get; set; } = ContractStatus.Active;

    [BsonElement("start_date")]
    public DateTime StartDate { get; set; }

    [BsonElement("deposit_amount")]
    public decimal DepositAmount { get; set; }

    [BsonElement("base_price")]
    public decimal BasePrice { get; set; }

    [BsonElement("discount_percent")]
    public int DiscountPercent { get; set; }

    [BsonElement("insurance_cost")]
    public decimal InsuranceCost { get; set; }

    [BsonElement("total_price")]
    public decimal TotalPrice { get; set; }

    [BsonElement("start_mileage")]
    public int StartMileage { get; set; }

    [BsonElement("end_mileage")]
    public int? EndMileage { get; set; }

    [BsonElement("extra_mileage_fee")]
    public decimal ExtraMileageFee { get; set; }

    [BsonElement("damage_amount")]
    public decimal DamageAmount { get; set; }

    [BsonElement("damage_description")]
    public string? DamageDescription { get; set; }

    [BsonElement("deposit_refunded")]
    public decimal DepositRefunded { get; set; }
}