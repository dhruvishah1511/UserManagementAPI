namespace UserManagementAPI.Exceptions;

public sealed class DuplicateEmailException : InvalidOperationException
{
    public DuplicateEmailException(string email)
        : base($"A user with the email '{email}' already exists.")
    {
    }
}
