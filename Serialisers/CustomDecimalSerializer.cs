using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace MongoDBMinimalAPI.Serialisers;

public class CustomDecimalSerializer : SerializerBase<decimal>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, decimal value)
    {
        context.Writer.WriteDecimal128((Decimal128)value);
    }

    public override decimal Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var type = context.Reader.GetCurrentBsonType();

        if (type == BsonType.String)
        {
            var str = context.Reader.ReadString();
            return ConvertToDecimal(str);
        }

        if (type == BsonType.Decimal128)
        {
            return (decimal)context.Reader.ReadDecimal128();
        }

        if (type == BsonType.Double)
        {
            return (decimal)context.Reader.ReadDouble();
        }

        return 0;
    }

    private static decimal ConvertToDecimal(string input)
    {
        if (decimal.TryParse(input, out var result))
        {
            return result;
        }

        return 0;
    }
}