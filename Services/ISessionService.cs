// Services/ISessionService.cs
using ArtTrainer.Data;
using ArtTrainer.Models;
using Microsoft.EntityFrameworkCore;

namespace ArtTrainer.Services
{
    public interface ISessionService
    {
        Task<T?> GetSessionDataAsync<T>(string sessionId, string dataType) where T : class;
        Task SetSessionDataAsync<T>(string sessionId, string dataType, T data, string? userId = null) where T : class;
        Task ClearSessionDataAsync(string sessionId, string dataType);
        Task CleanupExpiredSessionsAsync();
    }

    public class SessionService : ISessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SessionService> _logger;

        public SessionService(ApplicationDbContext context, ILogger<SessionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<T?> GetSessionDataAsync<T>(string sessionId, string dataType) where T : class
        {
            try
            {
                var session = await _context.UserSessions
                    .Where(s => s.SessionId == sessionId && s.DataType == dataType && s.ExpiresAt > DateTime.UtcNow)
                    .OrderByDescending(s => s.CreatedAt)
                    .FirstOrDefaultAsync();

                if (session != null)
                {
                    return System.Text.Json.JsonSerializer.Deserialize<T>(session.JsonData);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session data for session {SessionId}, type {DataType}", sessionId, dataType);
            }

            return null;
        }

        public async Task SetSessionDataAsync<T>(string sessionId, string dataType, T data, string? userId = null) where T : class
        {
            try
            {
                // Удаляем старые данные для этой сессии и типа
                var existingSessions = _context.UserSessions
                    .Where(s => s.SessionId == sessionId && s.DataType == dataType);

                _context.UserSessions.RemoveRange(existingSessions);

                // Сохраняем новые данные
                var session = new UserSession
                {
                    SessionId = sessionId,
                    UserId = userId,
                    DataType = dataType,
                    JsonData = System.Text.Json.JsonSerializer.Serialize(data),
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddHours(24)
                };

                _context.UserSessions.Add(session);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting session data for session {SessionId}, type {DataType}", sessionId, dataType);
            }
        }

        public async Task ClearSessionDataAsync(string sessionId, string dataType)
        {
            try
            {
                var sessions = _context.UserSessions
                    .Where(s => s.SessionId == sessionId && s.DataType == dataType);

                _context.UserSessions.RemoveRange(sessions);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing session data for session {SessionId}, type {DataType}", sessionId, dataType);
            }
        }

        public async Task CleanupExpiredSessionsAsync()
        {
            try
            {
                var expiredSessions = _context.UserSessions
                    .Where(s => s.ExpiresAt <= DateTime.UtcNow);

                _context.UserSessions.RemoveRange(expiredSessions);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired sessions");
            }
        }
    }
}