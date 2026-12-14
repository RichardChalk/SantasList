namespace SantasList;

public class SantaList
{
    private readonly List<Person> _people =
    [
        new("Liam", Status.Naughty),
        new("Noah", Status.Naughty),
        new("Lucas", Status.Naughty),
        new("Emma", Status.Nice),
        new("Olivia", Status.Nice),
        new("Alice", Status.Nice)
    ];

    public List<Person> GetAll() => _people;

    public void Add(string name, Status status)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Any(char.IsWhiteSpace))
            throw new ArgumentException("Please enter a first name only.");
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Status must be naughty or nice.");

        _people.Add(new Person(name.Trim(), status));
    }
}

