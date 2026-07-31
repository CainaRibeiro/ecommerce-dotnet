namespace ECommerce.Application.Users.UseCases.ConsultProfile;

using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Users.Interfaces;

public class ConsultProfileHandler(IUserRepository userRepository): IConsultProfileHandler
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<ConsultProfileResult> ExecuteAsync(ConsultProfileCommand command)
    {
        var user = await _userRepository.UserByIdAsync(command.UserId) ?? throw new UserNotFoundException("User not found");

        return new ConsultProfileResult(
            user.Id,
            user.Name,
            user.Email.ToString(),
            user.Role,
            user.Status
        );
    }
}