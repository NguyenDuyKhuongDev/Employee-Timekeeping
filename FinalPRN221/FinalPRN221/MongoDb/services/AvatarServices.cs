using EmpManager.MongoDB.DBContext;
using EmpManager.MongoDB.model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace EmpManager.MongoDB.Service
{
    public interface IAvatarServices
    {
        public Task<string> UpLoadAvatarsAsync(List<UserAvatar> avatars);

        public Task<string> UploadAvatarAsync(UserAvatar avatar);

        public Task<string> SetAvatarAsync(string userID, string imageID);

        //cho user
        public Task<string> DeleteAvatarByIDAsync(string imageID);

        //cho quan tri vien
        public Task<string> DeleteAvatarUserIDAsync(string userID);

        public Task<UserAvatar> LoadAvatarAsync(string userID);

        public Task<string?> GetAvatarByImageIDAsync(string imageID);

        public Task<ICollection<UserAvatar>> LoadAllAvatarAsync();
    }

    public class AvatarServices : IAvatarServices
    {
        private MongoDBContext _context;

        public AvatarServices(MongoDBContext context)
        {
            _context = context;
        }

        public async Task<string> DeleteAvatarByIDAsync(string imageID)
        {
            try
            {
                var filter = Builders<UserAvatar>.Filter.Eq(a => a.ID, imageID);
                await _context.Avatars.DeleteOneAsync(filter);
                return "";
            }
            catch (MongoWriteException ex)
            {
                return $"MongoWriteException: {ex.Message}";
            }
            catch (MongoBulkWriteException ex)
            {
                return $"MongoBulkWriteException: {ex.Message}";
            }
            catch (MongoException ex)
            {
                return $"MongoException: {ex.Message}";
            }
        }

        public async Task<string> DeleteAvatarUserIDAsync(string userID)
        {
            try
            {
                var filter = Builders<UserAvatar>.Filter.Eq(a => a.UserID, userID);
                await _context.Avatars.DeleteManyAsync(filter);
                return "";
            }
            catch (MongoWriteException ex)
            {
                return $"MongoWriteException: {ex.Message}";
            }
            catch (MongoBulkWriteException ex)
            {
                return $"MongoBulkWriteException: {ex.Message}";
            }
            catch (MongoException ex)
            {
                return $"MongoException: {ex.Message}";
            }
        }

        public async Task<ICollection<UserAvatar>> LoadAllAvatarAsync()
        {
            return await _context.Avatars.Find(a => true).ToListAsync();
        }

        public async Task<UserAvatar> LoadAvatarAsync(string userID)
        {
            return await _context.Avatars.Find(a => a.UserID == userID).FirstOrDefaultAsync();
        }

        public async Task<string> UpLoadAvatarsAsync(List<UserAvatar> avatars)
        {
            try
            {
                await _context.Avatars.InsertManyAsync(avatars);
                return "";
            }
            catch (MongoWriteException ex)
            {
                return $"MongoWriteException: {ex.Message}";
            }
            catch (MongoBulkWriteException ex)
            {
                return $"MongoBulkWriteException: {ex.Message}";
            }
            catch (MongoException ex)
            {
                return $"MongoException: {ex.Message}";
            }
        }

        public async Task<string> UploadAvatarAsync(UserAvatar avatar)
        {
            try
            {
                var filter = Builders<UserAvatar>.Filter.Eq(a => a.UserID, avatar.UserID);
                var existingAvatar = await _context.Avatars.Find(filter).FirstOrDefaultAsync();

                if (existingAvatar != null)
                {
                    // Nếu đã có avatar, cập nhật ảnh mới
                    var update = Builders<UserAvatar>.Update.Set(a => a.AvatarURL, avatar.AvatarURL);
                    await _context.Avatars.UpdateOneAsync(filter, update);
                }
                else
                {
                    // Nếu chưa có avatar, thêm mới
                    await _context.Avatars.InsertOneAsync(avatar);
                }

                return "";
            }
            catch (MongoException ex)
            {
                return $"MongoException: {ex.Message}";
            }
        }

        public async Task<string> SetAvatarAsync(string userID, string imageID)
        {
            try
            {
                var filter = Builders<UserAvatar>.Filter.Eq(a => a.UserID, userID);
                var update = Builders<UserAvatar>.Update.Set(a => a.ID, imageID);
                await _context.Avatars.UpdateOneAsync(filter, update);
                return "";
            }
            catch (MongoWriteException ex)
            {
                return $"MongoWriteException: {ex.Message}";
            }
            catch (MongoBulkWriteException ex)
            {
                return $"MongoBulkWriteException: {ex.Message}";
            }
            catch (MongoException ex)
            {
                return $"MongoException: {ex.Message}";
            }
        }

        public async Task<string?> GetAvatarByImageIDAsync(string imageID)
        {
            try
            {
                if (imageID == null) return null;
                UserAvatar avatar = await _context.Avatars.Find(a => a.ID == imageID).FirstOrDefaultAsync();
                return avatar.AvatarURL;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}