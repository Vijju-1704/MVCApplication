using Microsoft.EntityFrameworkCore;
using ValidationDemo.Data;
using ValidationDemo.Models;

namespace ValidationDemo.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get user by ID
        public async Task<UserEntity?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        // Get user by username
        public async Task<UserEntity?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        // Get user by email
        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // Get all active users
        public async Task<IEnumerable<UserEntity>> GetAllActiveUsersAsync()
        {
            return await _context.Users
                .Where(u => u.IsActive)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // Get all deleted users
        public async Task<IEnumerable<UserEntity>> GetAllDeletedUsersAsync()
        {
            return await _context.Users
                .Where(u => !u.IsActive)
                .OrderByDescending(u => u.DeletedAt)
                .ToListAsync();
        }

        // Check if username exists (excluding specific user ID)
        public async Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                return await _context.Users
                    .AnyAsync(u => u.Username == username && u.Id != excludeUserId.Value && u.IsActive);
            }

            return await _context.Users
                .AnyAsync(u => u.Username == username && u.IsActive);///updates
        }

        // Check if email exists (excluding specific user ID)
        public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                return await _context.Users
                    .AnyAsync(u => u.Email == email && u.Id != excludeUserId.Value && u.IsActive);
            }

            return await _context.Users
                .AnyAsync(u => u.Email == email && u.IsActive);
        }

        // Create new user
        public async Task<UserEntity> CreateUserAsync(UserEntity user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // Update user
        public async Task<UserEntity> UpdateUserAsync(UserEntity user)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // Soft delete user (set IsActive = false)
        public async Task<bool> SoftDeleteUserAsync(int id)
        {
            var user = await GetByIdAsync(id);

            if (user == null || !user.IsActive)
            {
                return false;
            }

            user.IsActive = false;
            user.DeletedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;
        }

        // Restore deleted user
        public async Task<bool> RestoreUserAsync(int id)
        {
            var user = await GetByIdAsync(id);

            if (user == null || user.IsActive)
            {
                return false;
            }

            user.IsActive = true;
            user.DeletedAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;
        }

        // Save changes to database
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}