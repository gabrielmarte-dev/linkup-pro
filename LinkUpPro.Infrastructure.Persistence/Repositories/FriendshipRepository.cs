using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class FriendshipRepository : GenericRepository<Friendship, string>, IFriendshipRepository
    {
        public FriendshipRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Friendship?> GetByIdsAsync(string userId1, string userId2)
        {
            var id1 = string.Compare(userId1, userId2) < 0 ? userId1 : userId2;
            var id2 = string.Compare(userId1, userId2) < 0 ? userId2 : userId1;

            return await _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .FirstOrDefaultAsync(f => f.UserId1 == id1 && f.UserId2 == id2);
        }

        public async Task<List<Friendship>> GetFriendsListAsync(string userId, string? searchName = null)
        {
            var query = _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .Where(f => (f.UserId1 == userId || f.UserId2 == userId) && f.Status == FriendshipStatus.Active);

            // Filtrar para que la otra cuenta este activa
            query = query.Where(f => f.UserId1 == userId ? f.User2.IsActive : f.User1.IsActive);

            if (!string.IsNullOrEmpty(searchName))
            {
                var cleanSearch = searchName.Trim().ToLower();
                query = query.Where(f => f.UserId1 == userId 
                    ? (f.User2.FirstName.ToLower().Contains(cleanSearch) || f.User2.LastName.ToLower().Contains(cleanSearch) || f.User2.UserName.ToLower().Contains(cleanSearch))
                    : (f.User1.FirstName.ToLower().Contains(cleanSearch) || f.User1.LastName.ToLower().Contains(cleanSearch) || f.User1.UserName.ToLower().Contains(cleanSearch)));
            }

            var list = await query.ToListAsync();

            // Ordenar alfabeticamente por Nombre y Apellido del amigo
            return list.OrderBy(f => f.UserId1 == userId 
                ? $"{f.User2.FirstName} {f.User2.LastName}" 
                : $"{f.User1.FirstName} {f.User1.LastName}").ToList();
        }

        public async Task<bool> AreFriendsAsync(string userId1, string userId2)
        {
            var id1 = string.Compare(userId1, userId2) < 0 ? userId1 : userId2;
            var id2 = string.Compare(userId1, userId2) < 0 ? userId2 : userId1;

            return await _context.Friendships
                .AnyAsync(f => f.UserId1 == id1 && f.UserId2 == id2 && f.Status == FriendshipStatus.Active);
        }

        // Sobrescribir UpdateAsync para manejar clave compuesta
        public override async Task UpdateAsync(Friendship entity, string id)
        {
            var entry = await GetByIdsAsync(entity.UserId1, entity.UserId2);
            if (entry != null)
            {
                _context.Entry(entry).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AcceptRequestTransactionAsync(FriendRequest request, Friendship friendship, bool isNewFriendship)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Actualizar Solicitud
                _context.FriendRequests.Update(request);

                // Agregar o Actualizar Amistad
                if (isNewFriendship)
                {
                    await _context.Friendships.AddAsync(friendship);
                }
                else
                {
                    _context.Friendships.Update(friendship);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
