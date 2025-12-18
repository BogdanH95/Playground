// See https://aka.ms/new-console-template for more information

// take each pet and print pet name - petowner


using System.Diagnostics;

var counter = 0;

foreach (var perm in GetPermutations([1, 2, 3, 4, 5, 6, 7, 8, 9], 9))
{
    Console.WriteLine($"{counter++}: [{string.Join(", ", perm)}]");
}


// get all permutations from list by k 
IEnumerable<List<int>> GetPermutations(List<int> list, int k)
{
    if (k == 1)
        return list.Select(x => new List<int> { x }).ToList();

    List<List<int>> a = GetPermutations(list, k - 1)
        .SelectMany(x => list.Where(e => !x.Contains(e)) // Select all elements different than current if e=> 1, select
            , (x, e) => x.Concat(new List<int> { e }).ToList()) // With EACH element from above make pairs. 
        .ToList();
    return a;
}


Console.WriteLine("asdfsadf");

Console.Read();


class PetOwner
{
    public string Name { get; set; }
    public List<string> Pets { get; set; }
}