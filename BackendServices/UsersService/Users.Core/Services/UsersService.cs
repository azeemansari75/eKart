using AutoMapper;
using Users.Core.DTOs;
using Users.Core.Entities;
using Users.Core.Repositories;
using Users.Core.ServiceContracts;

namespace Users.Core.Services;

public class UsersService : IUsersService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UsersService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        // Map RegisterRequest to ApplicationUser
        var user = _mapper.Map<ApplicationUser>(registerRequest);

        // Generate password hash
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password);

        // Save user in database
        var createdUser = await _userRepository.AddUser(user);

        if (createdUser == null)
        {
            return null;
        }

        // Return authentication response
        return _mapper.Map<AuthenticationResponse>(createdUser)
            with
        { Token = "", Success = true };
    }

    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        // Find user using email
        ApplicationUser? login = await _userRepository.GetUserByEmail(loginRequest.Email);

        // User does not exist
        if (login == null)
        {
            return null;
        }

        // Verify password against stored BCrypt hash
        if (string.IsNullOrEmpty(login.PasswordHash) ||
            !BCrypt.Net.BCrypt.Verify(loginRequest.Password, login.PasswordHash))
        {
            return null;
        }

        // Return authentication response
        return _mapper.Map<AuthenticationResponse>(login)
            with
        { Token = "", Success = true };
    }

    public async Task<bool> Delete(Guid id)
    {
        return await _userRepository.DeleteUser(id);
    }

    public async Task<UserResponse?> GetUserById(Guid userId)
    {
        ApplicationUser? user = await _userRepository.GetUserById(userId);
        if (user == null)
        {
            return null;
        }

        return _mapper.Map<UserResponse>(user);
    }
}