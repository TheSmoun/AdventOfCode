var leftOffset = new Vec2(-1, 0);
var topOffset = new Vec2(0, -1);
var rightOffset = new Vec2(1, 0);
var bottomOffset = new Vec2(0, 1);

var offsets = new List<Vec2>
{
    leftOffset,
    topOffset,
    rightOffset,
    bottomOffset,
};

Dictionary<Vec2, List<char>> offset2Trace = new()
{
    [leftOffset] = ['L', '-', 'F'],
    [rightOffset] = ['J', '-', '7'],
    [topOffset] = ['F', '|', '7'],
    [bottomOffset] = ['J', '|', 'L'],
};

Dictionary<char, List<Vec2>> trace2Offset = new()
{
    ['|'] = [topOffset, bottomOffset],
    ['-'] = [leftOffset, rightOffset],
    ['F'] = [rightOffset, bottomOffset],
    ['7'] = [leftOffset, bottomOffset],
    ['L'] = [topOffset, rightOffset],
    ['J'] = [topOffset, leftOffset],
};

var printBaseTimes = new Dictionary<char, int>
{
    ['|'] = 2,
    ['-'] = 3,
    ['F'] = 5,
    ['7'] = 7,
    ['L'] = 11,
    ['J'] = 13,
    ['.'] = 0,
    ['#'] = 0,
};

Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var height = lines.Length;
var width = lines[0].Length;
var grid = new char[height, width];
var totalCells = 0;
for (var y = 0; y < lines.Length; y++)
{
    var line = lines[y];
    for (var x = 0; x < line.Length; x++)
    {
        var c = line[x];
        grid[y, x] = line[x];

        if (c != '#')
        {
            totalCells++;
        }
    }
}

FillKnownTraces(ref grid);

Console.WriteLine($"Part 1: {GetPrintTime()}");

FillAllTraces(ref grid);

Console.WriteLine($"Part 2: {GetPrintTime()}");

return;

bool IsOnGrid(Vec2 pos)
{
    return pos.X >= 0 && pos.X < width && pos.Y >= 0 && pos.Y < height;
}

char GetTrace(char[,] currentGrid, Vec2 pos)
{
    return IsOnGrid(pos) ? currentGrid[pos.Y, pos.X] : '#';
}

(bool Found, char Trace) TryGetTrace(char[,] currentGrid, Vec2 pos)
{
    var connectable = new List<Vec2>();
    var notConnectable = new List<Vec2>();
    var unknowns = new List<Vec2>();

    foreach (var (offset, traces) in offset2Trace)
    {
        var trace = GetTrace(currentGrid, pos + offset);
        (traces.Contains(trace) ? connectable : trace == '.' ? unknowns : notConnectable).Add(-offset);
    }

    if (connectable.Count == 2)
    {
        return (true, offset2Trace[connectable[0]].Intersect(offset2Trace[connectable[1]]).First());
    }

    if (connectable.Count == 1 && notConnectable.Count == 2)
    {
        return (true, offset2Trace[connectable[0]].Intersect(offset2Trace[unknowns[0]]).First());
    }

    if (notConnectable.Count == 2)
    {
        return (true, offset2Trace[unknowns[0]].Intersect(offset2Trace[unknowns[1]]).First());
    }

    return (false, '.');
}

List<Vec2> FillKnownTraces(ref char[,] gridToFill)
{
    var queue = new Queue<Vec2>();

    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x++)
        {
            if (gridToFill[y, x] == '.')
            {
                queue.Enqueue(new Vec2(x, y));
            }
        }
    }

    var changedPositions = new List<Vec2>();
    
    while (queue.Count > 0)
    {
        var pos = queue.Dequeue();
        if (GetTrace(gridToFill, pos) != '.')
            continue;
    
        var (found, trace) = TryGetTrace(gridToFill, pos);
        if (!found)
            continue;

        gridToFill[pos.Y, pos.X] = trace;
        changedPositions.Add(pos);

        foreach (var offset in offsets)
        {
            var newPos = pos + offset;
            if (GetTrace(gridToFill, newPos) == '.')
            {
                queue.Enqueue(newPos);
            }
        }
    }
    
    return changedPositions;
}

bool HasUnknownTrace()
{
    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x++)
        {
            if (grid[y, x] == '.')
                return true;
        }
    }
    
    return false;
}

bool HasCycles(char[,] gridToCheck, List<Vec2> changedPositions)
{
    var visited = new HashSet<Vec2>();

    foreach (var start in changedPositions)
    {
        if (!visited.Add(start) || !trace2Offset.TryGetValue(GetTrace(gridToCheck, start), out var startOffsets))
            continue;
        
        var previous = start;
        var current = start + startOffsets[0];

        for (var steps = 1; steps <= totalCells; steps++)
        {
            if (!trace2Offset.TryGetValue(GetTrace(gridToCheck, current), out var currentOffsets))
                break;

            if (current == start)
            {
                if (steps < totalCells)
                    return true;

                break;
            }
            
            visited.Add(current);

            var next0 = current + currentOffsets[0];
            var next1 = current + currentOffsets[1];
            var next = next0 == previous ? next1 : next0;

            previous = current;
            current = next;
        }
    }

    return false;
}

bool IsLegal(char[,] gridToFill, Vec2 pos, char trace)
{
    var myOffsets = trace2Offset[trace];

    foreach (var offset in offsets)
    {
        var t = GetTrace(gridToFill, pos + offset);
        var pointsToMe = offset2Trace[offset].Contains(t);

        if (myOffsets.Contains(offset))
        {
            if (!pointsToMe && t != '.')
                return false;
        }
        else if (pointsToMe)
        {
            return false;
        }
    }

    return true;
}

void FillAllTraces(ref char[,] gridToFill)
{
    while (HasUnknownTrace())
    {
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (gridToFill[y, x] != '.')
                    continue;
                
                var pos = new Vec2(x, y);
                var possibleSolutions = new List<char[,]>();
            
                foreach (var trace in trace2Offset.Keys)
                {
                    if (!IsLegal(gridToFill, pos, trace))
                        continue;
                    
                    var newGrid = (char[,])grid.Clone();
                    newGrid[pos.Y, pos.X] = trace;
                    
                    var changedPositions = FillKnownTraces(ref newGrid);
                    changedPositions.Add(pos);
                
                    if (!HasCycles(newGrid, changedPositions))
                        possibleSolutions.Add(newGrid);
                    
                    if (possibleSolutions.Count > 1)
                        break;
                }

                if (possibleSolutions.Count == 1)
                {
                    gridToFill = possibleSolutions[0];
                }
            }
        }
    }
}

long GetPrintTime()
{
    var printTime = 0L;

    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x++)
        {
            var factor = 1 + y + x * 1000;
            var price = printBaseTimes[grid[y, x]];
            printTime += factor * price;
        }
    }
    
    return printTime;
}

internal readonly record struct Vec2(int X, int Y)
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
}
