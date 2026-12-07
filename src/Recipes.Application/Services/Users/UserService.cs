using Recipes.Application.DTOs.Users;
using Recipes.Application.Interfaces.Admin;
using Recipes.Application.Interfaces.Auth;
using Recipes.Application.Interfaces.Users;
using Recipes.Application.Mappings;
using Recipes.Domain.Entities.Admin;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Users;
using Recipes.Domain.Interfaces.Users;

namespace Recipes.Application.Services.Users;

public class UserService(
    IUserRepository userRepository,
    IChangeLogService changeLogService,
    IUserContext userContext,
    IPasswordService passwordService,
    ILogger<UserService> logger) : IUserService
{
    public async Task<IEnumerable<UserResponse>> GetAll()
    {
        logger.LogDebug("GetAll()");

        var users = await userRepository.GetAll();

        return users.Select(user => user.ToResponse());
    }

    public async Task<UserResponse?> GetCurrent()
    {
        logger.LogDebug("GetCurrent()");

        return await GetById(userContext.GetUserId());
    }

    public async Task<UserResponse?> GetById(int id)
    {
        logger.LogDebug("GetById()");

        var user = await userRepository.GetById(id);

        return user == null ? null : user.ToResponse();
    }

    public async Task<UserResponse?> Update(UpdateUserRequest request)
    {
        logger.LogDebug("Update()");

        if (await userRepository.GetById(request.Id) is not { } existingUser)
            return null;

        var oldValue = ChangeLogBuilder.ToJsonObject(existingUser);

        existingUser.Update(request.Name);

        var updatedUser = await userRepository.Update(existingUser);

        if (updatedUser == null)
            return null;

        await changeLogService.RegisterChange(updatedUser, ChangeLogChanges.UPDATE, "User updated",
            oldValue, ChangeLogBuilder.ToJsonObject(updatedUser));

        return updatedUser.ToResponse();
    }

    public async Task<bool> Disable(int id)
    {
        logger.LogDebug("Disable()");

        var user = await userRepository.GetById(id);

        if (user == null)
            return false;

        var oldValue = ChangeLogBuilder.ToJsonObject(user);

        user.Disable();
        await userRepository.Update(user);

        await changeLogService.RegisterChange(user, ChangeLogChanges.DELETE, "User deleted",
            oldValue, ChangeLogBuilder.ToJsonObject(user));

        return true;
    }

    public async Task<UserResponse?> Create(CreateUserRequest request)
    {
        logger.LogDebug("Create()");

        var user = await userRepository.Create(
            new User(request.Name, request.Email.ToLower(), passwordService.HashPassword(request.Password)));

        if (user == null)
            return null;

        await changeLogService.RegisterChange(user, ChangeLogChanges.CREATE, "User created",
            null, ChangeLogBuilder.ToJsonObject(user));

        return user.ToResponse();
    }
}
