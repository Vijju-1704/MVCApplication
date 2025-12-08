using ValidationDemo.Models;
using ValidationDemo.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace ValidationDemo.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Register new user
        public async Task<(bool Success, string Message, UserEntity? User)> RegisterUserAsync(UserRegistrationModel model)
        {
            // Check if username exists
            if (await _userRepository.UsernameExistsAsync(model.Username))
            {
                return (false, "Username already exists", null);
            }

            // Check if email exists
            if (await _userRepository.EmailExistsAsync(model.Email))
            {
                return (false, "Email already exists", null);
            }

            // Create user entity
            var user = new UserEntity
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                Age = model.Age,
                PhoneNumber = model.PhoneNumber,
                Website = model.Website ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Save to database
            var createdUser = await _userRepository.CreateUserAsync(user);

            return (true, $"User {model.Username} registered successfully", createdUser);
        }

        // Update user
        public async Task<(bool Success, string Message, UserEntity? User)> UpdateUserAsync(EditUserModel model)
        {
            // Get user
            var user = await _userRepository.GetByIdAsync(model.Id);

            if (user == null || !user.IsActive)
            {
                return (false, "User not found", null);
            }

            // Check username availability (excluding current user)
            if (await _userRepository.UsernameExistsAsync(model.Username, model.Id))
            {
                return (false, "Username already exists", null);
            }

            // Check email availability (excluding current user)
            if (await _userRepository.EmailExistsAsync(model.Email, model.Id))
            {
                return (false, "Email already exists", null);
            }

            // Update properties
            user.Username = model.Username;
            user.Email = model.Email;
            user.Age = model.Age;
            user.PhoneNumber = model.PhoneNumber;
            user.Website = model.Website ?? string.Empty;

            // Update password if provided
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                user.PasswordHash = HashPassword(model.NewPassword);
            }

            // Save changes
            var updatedUser = await _userRepository.UpdateUserAsync(user);

            return (true, $"User {model.Username} updated successfully", updatedUser);
        }

        // Get user by ID
        public async Task<UserEntity> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        // Get all active users
        public async Task<IEnumerable<UserEntity>> GetAllActiveUsersAsync()
        {
            return await _userRepository.GetAllActiveUsersAsync();
        }

        // Get all deleted users
        public async Task<IEnumerable<UserEntity>> GetAllDeletedUsersAsync()
        {
            return await _userRepository.GetAllDeletedUsersAsync();
        }

        // Soft delete user
        public async Task<(bool Success, string Message)> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return (false, "User not found");
            }

            if (!user.IsActive)
            {
                return (false, "User is already deleted");
            }

            var success = await _userRepository.SoftDeleteUserAsync(id);

            if (success)
            {
                return (true, $"User {user.Username} has been deleted successfully");
            }

            return (false, "Failed to delete user");
        }

        // Restore deleted user
        public async Task<(bool Success, string Message)> RestoreUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return (false, "User not found");
            }

            if (user.IsActive)
            {
                return (false, "User is not deleted");
            }

            var success = await _userRepository.RestoreUserAsync(id);

            if (success)
            {
                return (true, $"User {user.Username} has been restored successfully");
            }

            return (false, "Failed to restore user");
        }

        // Validate username
        public async Task<(bool IsValid, string ErrorMessage)> ValidateUsernameAsync(string username, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return (false, "Username is required");
            }

            if (await _userRepository.UsernameExistsAsync(username, excludeUserId))
            {
                return (false, "Username already exists");
            }

            return (true, string.Empty);
        }

        // Validate email
        public async Task<(bool IsValid, string ErrorMessage)> ValidateEmailAsync(string email, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return (false, "Email is required");
            }

            if (await _userRepository.EmailExistsAsync(email, excludeUserId))
            {
                return (false, "Email already exists");
            }

            return (true, string.Empty);
        }

        // Helper method to hash password
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}