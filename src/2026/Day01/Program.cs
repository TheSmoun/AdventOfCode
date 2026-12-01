Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var ids = lines.Select(long.Parse).ToArray();

var part1 = ids
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Select(x => x.Key)
    .Take(3)
    .Aggregate((x, y) => x * y);

Console.WriteLine("Part 1: " + part1);

var part2 = ids
    .GroupBy(x => x)
    .OrderBy(x => x.Count())
    .Select(x => x.Key)
    .Take(3)
    .Aggregate((x, y) => x * y);

Console.WriteLine("Part 2: " + part2);
