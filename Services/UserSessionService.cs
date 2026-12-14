using EventEase.Models;

namespace EventEase.Services;

public class UserSessionService
{
    public string UserName { get; private set; } = "";
    public string Email { get; private set; } = "";

    public bool IsRegistered =>
        !string.IsNullOrWhiteSpace(Email);

    public List<RegistrationModel> Registrations { get; }
        = new();

    public void Register(RegistrationModel registration)
    {
        UserName = registration.Name;
        Email = registration.Email;

        Registrations.Add(registration);
    }

    public void MarkAttendance(RegistrationModel registration)
    {
        registration.IsAttended = true;
    }
}