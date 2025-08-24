using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace FinalPRN221.MongoDb.model
{
    public class ChatMessage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string SenderName { get; set; }
        public string? ReceiverName { get; set; } // Để lưu user nhận tin nhắn (Admin hoặc User)
        public string Message { get; set; }
        public string? DepartmentId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}