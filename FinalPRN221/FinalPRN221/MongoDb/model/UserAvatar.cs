using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections;

namespace EmpManager.MongoDB.model
{
    public class UserAvatar
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public string UserID { get; set; }

            public string? AvatarURL { get; set; }
    }
}