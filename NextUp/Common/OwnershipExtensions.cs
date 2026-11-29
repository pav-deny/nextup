using Microsoft.EntityFrameworkCore;
using NextUp.Common.Interfaces;

namespace NextUp.Common
{
    public static class OwnershipExtensions
    {
        public static IQueryable<T> OwnedBy<T>(this IQueryable<T> query, string userId)
            where T : class, IUserOwned
        {
            return query.Where(q => q.UserId == userId);
        }

        public static IQueryable<T> OwnedByOrShared<T>(this IQueryable<T> query, string userId)
            where T : class, IUserOwned
        {
            return query.Where(q => q.UserId == userId || q.UserId == null);
        }

        public static async Task<T?> FindOwnedAsync<T>(this IQueryable<T> query, int id, string userId)
             where T : class, IUserOwned, IEntity
        {
            return await query.OwnedBy(userId).FirstOrDefaultAsync(q => q.Id == id);
        }

        public static async Task<T?> FindOwnedOrSharedAsync<T>(this IQueryable<T> query, int id, string userId)
            where T : class, IUserOwned, IEntity
        {
            return await query.OwnedByOrShared(userId).FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}
