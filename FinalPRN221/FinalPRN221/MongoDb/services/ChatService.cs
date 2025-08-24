using EmpManager.MongoDB.DBContext;
using FinalPRN221.MongoDb.model;
using MongoDB.Driver;

namespace FinalPRN221.MongoDb.services
{
    public class ChatService
    {
        private MongoDBContext _context;

        public ChatService(MongoDBContext context)
        {
            _context = context;
        }

        public async Task<string> SendMessageAsync(ChatMessage msg)
        {
            try
            {
                await _context.Messages.InsertOneAsync(msg);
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

        public async Task<List<ChatMessage>> GetMesagesByUserName(String userName)
        {
            if (userName == null) return new List<ChatMessage>();
            var cursor = await _context.Messages.FindAsync(u => u.ReceiverName.Equals(userName, StringComparison.OrdinalIgnoreCase));

            return await cursor.ToListAsync();
        }

        public async Task<List<ChatMessage>> GetNoticeMessage()
        {
            var cursor = await _context.Messages.FindAsync(u => string.IsNullOrEmpty(u.ReceiverName) && string.IsNullOrEmpty(u.DepartmentId));
            return await cursor.ToListAsync();
        }

        public async Task<List<ChatMessage>> GetNoticeMessageByDepartmentId(string departmentId)
        {
            var cursor = await _context.Messages.FindAsync(u => u.DepartmentId == departmentId);
            return await cursor.ToListAsync();
        }

        public async Task DeleteMesage(string id)
        {
            await _context.Messages.DeleteOneAsync(a => a.Id == id);
        }
    }
}