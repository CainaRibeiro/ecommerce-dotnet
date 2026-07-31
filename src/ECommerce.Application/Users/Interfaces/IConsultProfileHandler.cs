using ECommerce.Application.Users.UseCases.ConsultProfile;

namespace ECommerce.Application.Users.Interfaces;

public interface IConsultProfileHandler
{
    Task<ConsultProfileResult> ExecuteAsync(ConsultProfileCommand command);
}