using System.Text;

namespace Lab2;
public class Name
{
    private string? _lastName;
    private string? _firstName;
    private string? _middleName;

    public Name(string? firstName)
        : this(firstName, null, null)
    {
    }

    public Name(string? firstName, string? lastName)
        : this(firstName, lastName, null)
    {
    }

    public Name(string? firstName, string? lastName, string? middleName)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
    }

    public string? LastName
    {
        get { return _lastName; }
        set { _lastName = Normalize(value); }
    }

    public string? FirstName
    {
        get { return _firstName; }
        set { _firstName = Normalize(value); }
    }

    public string? MiddleName
    {
        get { return _middleName; }
        set { _middleName = Normalize(value); }
    }

    public override string ToString()
    {
        StringBuilder result = new();

        AppendPart(result, _lastName);
        AppendPart(result, _firstName);
        AppendPart(result, _middleName);

        return result.ToString();
    }

    private static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }

    private static void AppendPart(StringBuilder result, string? part)
    {
        if (part == null)
        {
            return;
        }

        if (result.Length > 0)
        {
            result.Append(' ');
        }

        result.Append(part);
    }
}