using System.Diagnostics;

Console.WriteLine("GO");

#if DEBUG
var text = File.ReadAllText("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var text = reader.ReadToEnd().TrimEnd('\n');
#endif

var maps = new List<Map>();

foreach (var chunk in text.Split("\n\n"))
{
    var lines = chunk.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    var height = lines.Length;
    var width = lines[0].Length;
    var robots = new List<Vec2>();
    var shelters = new List<Vec2>();
    var grid = new char[height, width];

    for (var y = 0; y < height; y++)
    {
        var line = lines[y];
        for (var x = 0; x < width; x++)
        {
            var c = line[x];
            switch (c)
            {
                case '@':
                    robots.Add(new Vec2(x, y));
                    grid[y, x] = '.';
                    break;
                case 'S':
                    shelters.Add(new Vec2(x, y));
                    grid[y, x] = '.';
                    break;
                default:
                    grid[y, x] = c;
                    break;
            }
        }
    }
    
    maps.Add(new Map(robots, shelters, width, height, grid));
}

var part1 = maps.Aggregate(1L, (current, map) => current * map.FindShelters());
Console.WriteLine($"Part 1: {part1}");

var part2 = maps.Aggregate(1L, (current, map) => current * map.FindSheltersBroadcasted());
Console.WriteLine($"Part 2: {part2}");

internal record Map(List<Vec2> Robots, List<Vec2> Shelters, int Width, int Height, char[,] Grid)
{
    public int FindShelters()
    {
        return Robots.Select((t, i) => FindShelter(t, Shelters[i])).Sum();
    }

    private int FindShelter(Vec2 robot, Vec2 shelter)
    {
        var seen = new HashSet<Vec2>();
        var queue = new PriorityQueue<Vec2, int>();
        queue.Enqueue(robot, 0);

        while (queue.TryDequeue(out var pos, out var cost))
        {
            if (pos == shelter)
                return cost;
            
            if (!seen.Add(pos))
                continue;

            foreach (var direction in Utils.Directions)
            {
                var newPos = pos + direction;
                if (Contains(newPos) && Grid[newPos.Y, newPos.X] == '.')
                    queue.Enqueue(newPos, cost + 1);
            }
        }

        throw new UnreachableException();
    }

    public int FindSheltersBroadcasted()
    {
        var distanceMaps = BuildDistanceMaps();
        var bestCosts = new Dictionary<List<Vec2>, int>(new ListEqualityComparer<Vec2>());
        var queue = new PriorityQueue<List<Vec2>, int>();
        queue.Enqueue(Robots, GetMaxDistance(Robots, distanceMaps));
        bestCosts[Robots] = 0;

        while (queue.TryDequeue(out var positions, out _))
        {
            if (positions.SequenceEqual(Shelters))
                return bestCosts[positions];

            foreach (var direction in Utils.Directions)
            {
                var newPositions = new List<Vec2>();
                foreach (var pos in positions)
                {
                    var newPos = pos + direction;
                    if (Contains(newPos) && Grid[newPos.Y, newPos.X] == '.')
                        newPositions.Add(newPos);
                    else
                        newPositions.Add(pos);
                }
                
                var newCosts = bestCosts[positions] + 1;
                if (bestCosts.TryGetValue(newPositions, out var currentCosts) && currentCosts <= newCosts)
                    continue;
                
                bestCosts[newPositions] = newCosts;
                queue.Enqueue(newPositions, newCosts + GetMaxDistance(newPositions, distanceMaps));
            }
        }
        
        throw new UnreachableException();
    }

    private List<int[,]> BuildDistanceMaps()
    {
        return [.. Shelters.Select(BuildDistanceMap)];
    }

    private int[,] BuildDistanceMap(Vec2 shelter)
    {
        var distances = new int[Height, Width];

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                distances[y, x] = int.MaxValue;
            }
        }
        
        distances[shelter.Y, shelter.X] = 0;
        
        var seen = new HashSet<Vec2>();
        var queue = new PriorityQueue<Vec2, int>();
        queue.Enqueue(shelter, 0);

        while (queue.TryDequeue(out var pos, out var distance))
        {
            if (!seen.Add(pos))
                continue;
            
            distances[pos.Y, pos.X] = distance;

            foreach (var direction in Utils.Directions)
            {
                var newPos = pos + direction;
                if (Contains(newPos) && Grid[newPos.Y, newPos.X] == '.')
                    queue.Enqueue(newPos, distance + 1);
            }
        }

        return distances;
    }

    private int GetMaxDistance(List<Vec2> positions, List<int[,]> distances)
    {
        var max = 0;
        for (var i = 0; i < positions.Count; i++)
        {
            var distance = distances[i][positions[i].Y, positions[i].X];
            max = Math.Max(max, distance);
        }
        
        return max;
    }

    private bool Contains(Vec2 pos)
    {
        return pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;
    }
}

internal readonly record struct Vec2(int X, int Y) : IComparable<Vec2>
{
    public static Vec2 operator +(Vec2 left, Vec2 right)
    {
        return new Vec2(left.X + right.X, left.Y + right.Y);
    }
    
    public static Vec2 operator -(Vec2 left, Vec2 right)
    {
        return new Vec2(left.X - right.X, left.Y - right.Y);
    }
    
    public static Vec2 operator -(Vec2 vec)
    {
        return new Vec2(-vec.X, -vec.Y);
    }

    public static Vec2 operator /(Vec2 vec, int value)
    {
        return new Vec2(vec.X / value, vec.Y / value);
    }

    public int CompareTo(Vec2 other)
    {
        var xComparison = X.CompareTo(other.X);
        if (xComparison != 0) return xComparison;
        return Y.CompareTo(other.Y);
    }
}

internal static class Utils
{
    private static readonly Vec2 TopDirection = new(0, -1);
    private static readonly Vec2 BottomDirection = new(0, 1);
    private static readonly Vec2 LeftDirection = new(-1, 0);
    private static readonly Vec2 RightDirection = new(1, 0);

    public static readonly List<Vec2> Directions =
    [
        TopDirection,
        BottomDirection,
        LeftDirection,
        RightDirection
    ];
}

internal class ListEqualityComparer<T> : IEqualityComparer<List<T>>
{
    public bool Equals(List<T>? x, List<T>? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null) return false;
        if (y is null) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.SequenceEqual(y);
    }

    public int GetHashCode(List<T> obj)
    {
        var hash = new HashCode();
        foreach (var item in obj)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
