/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.ComponentModel.DataAnnotations;

using AutoMapper;

using Microsoft.Extensions.Logging;

using Serilog.Context;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the user management service.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMapper _mapper;
        private readonly IUserResolverService _userResolverService;
        private readonly ILogger<UserService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations.</param>
        /// <param name="passwordHasher">The service for hashing and verifying passwords.</param>
        /// <param name="mapper">The AutoMapper instance for object mapping.</param>
        /// <param name="userResolverService">Service to resolve the current user's TenantId.</param>
        /// <param name="logger">The logger for structured logging.</param>
        public UserService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IMapper mapper,
            IUserResolverService userResolverService,
            ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
            _userResolverService = userResolverService;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<UserDto> RegisterUserAsync(RegisterUserRequestDto request)
        {
            // Use LogContext to enrich all log messages within this scope with the user's email.
            // This is invaluable for tracing all operations related to a specific user registration.
            using (LogContext.PushProperty("UserEmail", request.Email))
            {
                _logger.LogInformation("Starting registration process for user.");

                // 1. Check if the email is already in use.
                var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Registration failed: A user with the email {UserEmail} already exists.", request.Email);
                    // Throws a ValidationException that can be handled by middleware to return a 409 Conflict error.
                    throw new ValidationException("A user with this email already exists.");
                }

                // 2. Create the new User domain entity using AutoMapper.
                // We pass the resolver service to the mapping operation so it's available in the mapping profile.
                var newUser = _mapper.Map<User>(request, opts => opts.Items["userResolver"] = _userResolverService);

                // 3. Hash the password and assign it to the user.
                var passwordHash = _passwordHasher.HashPassword(request.Password);
                newUser.SetPassword(passwordHash);

                // 4. Add the new user to the repository and save the changes.
                await _unitOfWork.Users.AddAsync(newUser);
                await _unitOfWork.CompleteAsync(); // Commit the transaction

                _logger.LogInformation("User {UserEmail} registered successfully with ID {UserId}.", request.Email, newUser.Id);

                // 5. Map the User entity to a UserDto and return it.
                // This prevents exposing the domain entity and the password hash.
                return _mapper.Map<UserDto>(newUser);
            }
        }

        /// <inheritdoc />
        public async Task<UserDto> GetUserByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        /// <inheritdoc />
        public async Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request)
        {
            // 1. Fetch the user by their ID.
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                // In a "update my profile" scenario, the user should always exist.
                // Throwing an exception here is appropriate for an unexpected state.
                throw new KeyNotFoundException("User not found.");
            }

            // 2. Check if the new email is already in use by ANOTHER user.
            if (!user.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingUserWithEmail = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingUserWithEmail != null && existingUserWithEmail.Id != userId)
                {
                    throw new ValidationException("The new email is already in use by another account.");
                }
            }

            // 3. Map the data from the DTO to the existing entity.
            // AutoMapper will handle this, assuming the mapping configuration exists.
            _mapper.Map(request, user);

            // 4. EF Core is already tracking the 'user' entity, so the changes will be saved on CompleteAsync.
            await _unitOfWork.CompleteAsync();

            // 5. Return the updated user DTO.
            return _mapper.Map<UserDto>(user);
        }

        /// <inheritdoc />
        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request)
        {
            // 1. Fetch the user by their ID.
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                // This should not happen in a normal flow, but it's a security check.
                return false;
            }

            // 2. Verify if the provided current password is correct.
            if (!_passwordHasher.VerifyPassword(user.PasswordHash, request.CurrentPassword))
            {
                // The current password is incorrect. Return false to indicate failure.
                return false;
            }

            // 3. Hash the new password.
            var newPasswordHash = _passwordHasher.HashPassword(request.NewPassword);

            // 4. Update the user's password in the domain entity.
            user.SetPassword(newPasswordHash);

            // 5. Save the changes to the database.
            await _unitOfWork.CompleteAsync();

            return true;
        }

        /// <inheritdoc />
        public async Task<PagedResult<UserDto>> GetAllUsersAsync(QueryParameters queryParams)
        {
            // 1. Call the repository method to get the paged result of the entity.
            var pagedUsers = await _unitOfWork.Users.GetPagedAsync(queryParams);

            // 2. Map the list of entities (User) to a list of DTOs (UserDto).
            var usersDto = _mapper.Map<IEnumerable<UserDto>>(pagedUsers.Items);

            // 3. Create a new PagedResult, but of type UserDto,
            //    forwarding the pagination metadata from the original result.
            return new PagedResult<UserDto>(
                usersDto,
                pagedUsers.TotalCount,
                pagedUsers.PageNumber,
                pagedUsers.PageSize
            );
        }

        /// <inheritdoc />
        public async Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserRequestDto request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found.");
            }

            // Check for email conflict if the email is being changed
            if (request.Email != null && !user.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingUser != null && existingUser.Id != userId)
                {
                    throw new ValidationException("A user with this email already exists.");
                }
            }

            // Use AutoMapper to update the entity from the DTO
            _mapper.Map(request, user);

            await _unitOfWork.CompleteAsync();

            return _mapper.Map<UserDto>(user);
        }

        /// <inheritdoc />
        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                // The user to be deleted does not exist. Return false to indicate failure.
                return false;
            }

            // Prevent the deletion of the last remaining administrator
            if (user.Roles.Any(r => r.Name == "Admin"))
            {
                var adminCount = await _unitOfWork.Users.CountAsync(u => u.Roles.Any(r => r.Name == "Admin"));
                if (adminCount <= 1)
                {
                    throw new InvalidOperationException("Cannot delete the last administrator account.");
                }
            }

            _unitOfWork.Users.Remove(user);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
