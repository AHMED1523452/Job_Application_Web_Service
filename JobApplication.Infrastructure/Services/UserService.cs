using JobApplication.Application.Features.Users.DTOs;
using JobApplication.Application.Interfaces;
using JobApplication.Application.Patterns;
using JobApplication.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace JobApplication.Infrastructure.Services
{
    /// <summary>
    /// Implementation of <see cref="IUserService"/> using ASP.NET Core Identity UserManager.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<GenericResult<PaginatedResult<UserResponseDTO>>> GetAllUsersAsync(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var safePage = page <= 0 ? 1 : page;
            var safePageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);

            var query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    u.FullName.Contains(term) ||
                    (u.Email != null && u.Email.Contains(term)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var users = await query
                .OrderBy(u => u.FullName)
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .Select(u => new UserResponseDTO(
                    u.Id,
                    u.Email ?? string.Empty,
                    u.FullName,
                    u.Address,
                    u.IsActive,
                    u.IsRevoked))
                .ToListAsync(cancellationToken);

            var result = new PaginatedResult<UserResponseDTO>
            {
                IsSuccess = true,
                Items = users,
                Message = "Users retrieved successfully.",
                Pagination = new PaginationMetadata
                {
                    Page = safePage,
                    PageSize = safePageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)safePageSize)
                }
            };

            return await Result.SuccessAsync(result, "Users retrieved successfully.");
        }

        public async Task<GenericResult<UserResponseDTO>> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null)
                return await Result.FailureAsync<UserResponseDTO>("User not found.");

            return await Result.SuccessAsync(new UserResponseDTO(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                user.Address,
                user.IsActive,
                user.IsRevoked), "User retrieved successfully.");
        }

        public async Task<GenericResult<UserResponseDTO>> UpdateUserAsync(
            Guid userId,
            string fullName,
            string? address,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null)
                return await Result.FailureAsync<UserResponseDTO>("User not found.");

            user.FullName = fullName;
            user.Address = address;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return await Result.FailureAsync<UserResponseDTO>(
                    string.Join("; ", updateResult.Errors.Select(e => e.Description)));

            return await Result.SuccessAsync(new UserResponseDTO(
                user.Id,
                user.Email ?? string.Empty,
                user.FullName,
                user.Address,
                user.IsActive,
                user.IsRevoked), "User updated successfully.");
        }

        public async Task<GenericResult<bool>> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user is null)
                return await Result.FailureAsync<bool>("User not found.");

            var deleteResult = await _userManager.DeleteAsync(user);

            if (!deleteResult.Succeeded)
                return await Result.FailureAsync<bool>(
                    string.Join("; ", deleteResult.Errors.Select(e => e.Description)));

            return await Result.SuccessAsync(true, "User deleted successfully.");
        }
    }
}
