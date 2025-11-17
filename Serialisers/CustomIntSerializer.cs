using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace MongoDBMinimalAPI.Serialisers;

public class CustomIntSerializer : SerializerBase<int?>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, int? value)
    {   
        int val = value ?? 0;
        context.Writer.WriteInt32(val);
    }
    
    public override int? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var type = context.Reader.GetCurrentBsonType();

        if (type == BsonType.String)
        {
            var str = context.Reader.ReadString();
            return string.IsNullOrEmpty(str) ? null : ConvertToInt(str);
        }
        
        if (type == BsonType.Int32)
        {
            return context.Reader.ReadInt32();
        }
        
        return null;
    }

    private static string GetNumbers(string input)
    {
        return new string([.. input.Where(char.IsDigit)]);
    }

    private static int ConvertToInt(string input)
    {
        if (int.TryParse(input, out int inputInt))
        {
            return inputInt;
        }
        else
        {
            string trimmedStr = GetNumbers(input);
            return ConvertToInt(trimmedStr);
        }
    }
}


