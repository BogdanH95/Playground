namespace Minimal.API;

public class PeopleService
{
    private readonly List<Person> _people = new ()
    {
        new Person("John"),
        new Person("Jane"),
        new Person("Jill"),
        new Person("Jake")
    };

    public IEnumerable<Person> Search(string searchTerm)
    {
        return _people.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }
}

public record Person(string Name);