using System.Collections.Concurrent;
using System.Diagnostics;

var topDirection = new Vec2(0, -1);
var bottomDirection = new Vec2(0, 1);
var leftDirection = new Vec2(-1, 0);
var rightDirection = new Vec2(1, 0);

var directions = new List<Vec2>
{
    topDirection,
    bottomDirection,
    leftDirection,
    rightDirection,
};

Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var mode = 'n';
var currentRoomName = ' ';
var mapStart = -1;
var template = new char[0, 0];
var map = new char[0, 0];
var rooms = new Dictionary<char, Room>();

for (var i = 0; i < lines.Length; i++)
{
    var line = lines[i];
    if (line == string.Empty)
    {
        mode = mode switch
        {
            'n' => 'r',
            'r' => 'm',
            'm' => 'n',
            _ => throw new UnreachableException()
        };

        if (mode == 'n')
        {
            rooms.Add(currentRoomName, new Room(currentRoomName, template, map));
            i++;
        }
        
        mapStart = i + 1;
        
        continue;
    }
    
    if (mode == 'n')
    {
        currentRoomName = line[6];
    }
    else if (mode == 'r')
    {
        if (mapStart == i)
            template = new char[line.Length, line.Length];

        for (var x = 0; x < line.Length; x++)
        {
            template[i - mapStart, x] = line[x];
        }
    }
    else if (mode == 'm')
    {
        if (mapStart == i)
            map = new char[line.Length, line.Length];

        for (var x = 0; x < line.Length; x++)
        {
            map[i - mapStart, x] = line[x];
        }
    }
}

rooms.Add(currentRoomName, new Room(currentRoomName, template, map));

var roomT = rooms['T'];
var cache = new ConcurrentDictionary<(Room, Vec2, Vec2, int), long>();

var mapSize = roomT.Map.GetLength(0);
var mapMiddle = mapSize / 2;
var doorGridSize = 2 * mapSize;

var doorTiles = new Dictionary<Vec2, Vec2>
{
    [topDirection] = new(mapMiddle, 0),
    [bottomDirection] = new(mapMiddle, mapSize - 1),
    [leftDirection] = new(0, mapMiddle),
    [rightDirection] = new(mapSize - 1, mapMiddle),
};

var recursiveDoors = new Dictionary<Vec2, Vec2>
{
    [topDirection] = new(mapSize, 0),
    [bottomDirection] = new(mapSize, doorGridSize),
    [leftDirection] = new(0, mapSize),
    [rightDirection] = new(doorGridSize, mapSize),
};

var part1 = Solve(roomT, leftDirection, rightDirection, 9);
Console.WriteLine($"Part 1: {part1}");

return;

bool IsInside(Vec2 pos)
{
    return pos.X > 0 && pos.X < doorGridSize && pos.Y > 0 && pos.Y < doorGridSize;
}

bool IsCellCentre(Vec2 pos)
{
    return IsInside(pos) && pos.X % 2 == 1 && pos.Y % 2 == 1;
}

long SolveRecursive(Room room, Vec2 fromSide, Vec2 toSide, int level)
{
    var from = recursiveDoors[fromSide];
    var to = recursiveDoors[toSide];
    
    var seen = new HashSet<Vec2>();
    var queue = new PriorityQueue<Vec2, long>();
    queue.Enqueue(from, 0);

    while (queue.TryDequeue(out var door, out var dist))
    {
        if (door == to)
            return dist;
        
        if (!seen.Add(door))
            continue;

        foreach (var direction in directions)
        {
            var centre = door + direction;
            if (!IsCellCentre(centre))
                continue;

            var cell = centre / 2;
            var newRoom = rooms[room.Template[cell.Y, cell.X]];
            var entrySide = -direction;

            foreach (var exitSide in directions)
            {
                if (entrySide == exitSide)
                    continue;
                
                var cost = Solve(newRoom, entrySide, exitSide, level - 1);
                if (cost == long.MaxValue)
                    continue;
                
                var newDoor = centre + exitSide;
                if (IsInside(newDoor))
                    cost++;
                
                queue.Enqueue(newDoor, dist + cost);
            }
        }
    }
    
    return long.MaxValue;
}

long SolveMundane(Room room, Vec2 fromSide, Vec2 toSide)
{
    var from = doorTiles[fromSide];
    var to = doorTiles[toSide];
    
    var seen = new HashSet<Vec2> { from };
    var queue = new Queue<(Vec2 Pos, long Dist)>();
    queue.Enqueue((from, 0));

    while (queue.TryDequeue(out var current))
    {
        var (pos, dist) = current;
        if (pos == to)
            return dist;

        foreach (var offset in directions)
        {
            var newPos = pos + offset;
            if (newPos.X < 0 || newPos.X >= mapSize || newPos.Y < 0 || newPos.Y >= mapSize)
                continue;
            
            if (room.Map[pos.Y, pos.X] == '#' || !seen.Add(newPos))
                continue;
            
            queue.Enqueue((newPos, dist + 1));
        }
    }
    
    return long.MaxValue;
}

long Solve(Room room, Vec2 fromSide, Vec2 toSide, int level)
{
    return cache.GetOrAdd((room, fromSide, toSide, level), _ =>
        level == 0 ? SolveMundane(room, fromSide, toSide) : SolveRecursive(room, fromSide, toSide, level));
}

internal record Room(char Name, char[,] Template, char[,] Map);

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
