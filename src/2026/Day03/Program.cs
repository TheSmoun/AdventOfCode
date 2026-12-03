Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var trees = new HashSet<Vec2>();
var size = lines.Length;

for (var y = 0; y < lines.Length; y++)
{
    var line = lines[y];
    for (var x = 0; x < line.Length; x++)
    {
        if (line[x] == '#')
        {
            trees.Add(new Vec2(x, y));
        }
    }
}

var part1 = 0;

foreach (var tree in trees)
{
    for (var x = tree.X + 1; x < size; x++)
    {
        if (trees.Contains(tree with { X = x }))
        {
            var diffX = x - tree.X;
            if (trees.Contains(tree with { Y = tree.Y + diffX }) &&
                trees.Contains(new Vec2(X: tree.X + diffX, Y: tree.Y + diffX)))
            {
                part1++;
            }
        }
    }
}

Console.WriteLine($"Part 1: {part1}");

internal readonly record struct Vec2(int X, int Y);
