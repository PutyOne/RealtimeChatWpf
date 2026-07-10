using RealTimeChat.Application.Interfaces;
using RealTimeChat.Domain.Entities;
using RealTimeChat.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace RealTimeChat.Infrastructure.Persistence.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public MessageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SaveMessageAsync(Message message)
        {
            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<string>> GetMyChatContactsAsync(string myUsername)
        {
            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.Sender.Username == myUsername || m.Receiver.Username == myUsername)
                .ToListAsync();

            var contacts = messages
                .Select(m => m.Sender.Username == myUsername ? m.Receiver.Username : m.Sender.Username)
                .Distinct()
                .ToList();

            return contacts;
        }

        public async Task<IEnumerable<Message>> GetPrivateChatHistoryAsync(string user1, string user2)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m =>
                    (m.Sender.Username == user1 && m.Receiver.Username == user2) ||
                    (m.Sender.Username == user2 && m.Receiver.Username == user1))
                .OrderBy(m => m.SentAt) 
                .ToListAsync();
        }
    }
}
