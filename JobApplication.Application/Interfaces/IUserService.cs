using JobApplication.Application.Features.Users.DTOs;
using JobApplication.Application.Patterns;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace JobApplication.Application.Interfaces
{
    /// <summary>
    /// Abstraction for user management operations.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Get a page of users, with an optional search on name or email.
        /// </summary>
        Task<GenericResult<PaginatedResult<UserResponseDTO>>> GetAllUsersAsync(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get user by ID.
        /// </summary>
        Task<GenericResult<UserResponseDTO>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update user details.
        /// </summary>
        Task<GenericResult<UserResponseDTO>> UpdateUserAsync(Guid userId, string fullName, string? address, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete user by ID.
        /// </summary>
        Task<GenericResult<bool>> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
