using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {

        private readonly UserManager<UserEM> _userManager;
        private readonly IEntityMapper<User, UserEM> _userMapper;

        public AuthRepository(UserManager<UserEM> userManager, IEntityMapper<User, UserEM> userMapper)
        {
            _userManager = userManager;
            _userMapper = userMapper;
        }

        public async Task<User> RegisterUserAsync(User user, string password)
        {

            try
            {

                // Map the domain User entity to the UserEM model
                var userEM = _userMapper.ToModel(user);

                // Attempt to create the user using UserManager
                var result = await _userManager.CreateAsync(userEM, password);

                if (!result.Succeeded)
                {
                    // If the creation failed, throw an exception with the error details
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    throw new AuthRepositoryException("User registration failed.", errors);
                }

                var createdUser = await _userManager.FindByEmailAsync(user.Email);

                return _userMapper.ToDomain(createdUser);
            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during user registration.", ex);
            }

        }

        public async Task<User> LoginUserAsync(string email, string password)
        {
            try
            {
                // Attempt to find the user by email
                var userEM = _userManager.FindByEmailAsync(email).Result;
                if (userEM == null)
                {
                    throw new AuthRepositoryException("User not found.");
                }

                // Check if the provided password is valid for the found user
                var passwordValid = _userManager.CheckPasswordAsync(userEM, password).Result;
                if (!passwordValid)
                {
                    throw new AuthRepositoryException("Invalid password.");
                }

                // If the user is found and the password is valid, return the mapped domain User entity
                return _userMapper.ToDomain(userEM);

            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during user login.", ex);
            }
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            var userEM = await _userManager.FindByEmailAsync(email) ?? throw new AuthRepositoryException("User not found.");
            
            // UserManager generates a cryptographically secure token tied to this user.
            // Identity will validate this token when the user clicks the confirmation link.
            return await _userManager.GenerateEmailConfirmationTokenAsync(userEM);
        }
    }
}
