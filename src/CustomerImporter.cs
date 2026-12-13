namespace Sandbox;

/// <summary>
/// Imports customers from the CSV file exported by the old CRM.
/// Expected columns: name, email.
/// </summary>
public class CustomerImporter
{
    public ImportResult Import(string path)
    {
        var imported = new List<Customer>();
        var rejected = new List<string>();

        var reader = new StreamReader(path);
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(',');
            var name = parts[0].Trim();
            var email = parts.Length > 1 ? parts[1].Trim() : string.Empty;

            if (!IsValidEmail(email))
            {
                rejected.Add($"Invalid email: {email}");
                continue;
            }

            imported.Add(new Customer(name, email));
        }

        return new ImportResult(imported, rejected);
    }

    private static bool IsValidEmail(string email) =>
        System.Net.Mail.MailAddress.TryCreate(email, out _);
}

public record Customer(string Name, string Email);

public record ImportResult(IReadOnlyList<Customer> Imported, IReadOnlyList<string> Rejected);
