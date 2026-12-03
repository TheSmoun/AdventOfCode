using System.Collections;
using System.Drawing;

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
                trees.Contains(new Vec2(tree.X + diffX, tree.Y + diffX)))
            {
                part1++;
            }
        }
    }
}

Console.WriteLine($"Part 1: {part1}");

var rects = new HashSet<Rect>();

foreach (var tree in trees)
{
    for (var y = tree.Y; y < size; y++)
    {
        for (var x = tree.X; x < size; x++)
        {
            if (tree.X == x && tree.Y == y)
                continue;
            
            if (trees.Contains(new Vec2(x, y)))
            {
                var diffX = x - tree.X;
                var diffY = y - tree.Y;
                
                if (trees.Contains(new Vec2(tree.X - diffY, tree.Y + diffX)) &&
                    trees.Contains(new Vec2(x - diffY, y + diffX)))
                {
                    var vertices = new SortedSet<Vec2>
                    {
                        tree,
                        new(x, y),
                        new(tree.X - diffY, tree.Y + diffX),
                        new(x - diffY, y + diffX)
                    }.ToArray();
                    
                    rects.Add(new Rect(vertices[0], vertices[3]));
                }
            }
        }
    }
}

Console.WriteLine($"Part 2: {rects.Count}");

internal readonly record struct Rect(Vec2 TopLeft, Vec2 BottomRight);
internal readonly record struct Vec2(int X, int Y) : IComparable<Vec2>
{
    public int CompareTo(Vec2 other)
    {
        var xComparison = X.CompareTo(other.X);
        if (xComparison != 0) return xComparison;
        return Y.CompareTo(other.Y);
    }
}
