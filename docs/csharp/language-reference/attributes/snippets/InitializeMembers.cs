using System.Diagnostics.CodeAnalysis;

namespace attributes;

class InitializeMembers
{
}

// <MemberNotNullExample>
public class Container
{
    private string _uniqueIdentifier; // must be initialized.
    private string? _optionalMessage;

    public Container()
    {
        Helper();
    }

    public Container(string message)
    {
        Helper();
        _optionalMessage = message;
    }

    [MemberNotNull(nameof(_uniqueIdentifier))]
    private void Helper()
    {
        _uniqueIdentifier = DateTime.Now.Ticks.ToString();
    }
}
// </MemberNotNullExample>

// <MemberNotNullWhenExample>
public class User
{
    private string _name;
    private string _email;

    public User(string? name)
    {
        if (!TryInitialize(name, null))
        {
            throw new ArgumentException("Name cannot be null.", nameof(name));
        }

        Console.WriteLine(_name.Length);
        Console.WriteLine(_email.Length);
    }

    public User(string? name, string email)
    {
        if (!TryInitialize(name, email))
        {
            _name = email.Split('@')[0];
            _email = email;
        }

        Console.WriteLine(_name.Length);
        Console.WriteLine(_email.Length);
    }

    [MemberNotNullWhen(true, nameof(_name), nameof(_email))]
    private bool TryInitialize(string? name, string? email)
    {
        if (name is null)
        {
            return false;
        }

        _name = name;
        _email = email ?? $"{name}@microsoft.com";

        return true;
    }
}
// </MemberNotNullWhenExample>
