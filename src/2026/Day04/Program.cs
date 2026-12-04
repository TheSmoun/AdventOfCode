using System.Diagnostics;

Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var part1 = lines.Sum(l => GetInstructionCost(l));
var part2 = GetInstructionCost(string.Join(string.Empty, lines));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");

return;

int GetInstructionCost(ReadOnlySpan<char> barcode)
{
    for (var i = 1; i <= barcode.Length; i++)
    {
        if (AllChunksEqual(barcode, i))
        {
            return i;
        }
    }

    throw new UnreachableException();
}

bool AllChunksEqual(ReadOnlySpan<char> barcode, int length)
{
    for (var i = 0; i < barcode.Length - length; i += length)
    {
        var chunk = barcode.Slice(i, Math.Min(barcode.Length - i, length));
        var rest = barcode[(i + length)..];
        if (!ChunkEqualsWithRest(chunk, rest))
            return false;
    }
    
    return true;
}

bool ChunkEqualsWithRest(ReadOnlySpan<char> chunk, ReadOnlySpan<char> rest)
{
    if (rest.Length == 0)
        return true;
    
    for (var i = 0; i < rest.Length; i += chunk.Length)
    {
        var right = rest.Slice(i, Math.Min(rest.Length - i, chunk.Length));
        
        if (!ChunkEquals(chunk, right))
            return false;
    }
    
    return true;
}

bool ChunkEquals(ReadOnlySpan<char> left, ReadOnlySpan<char> right)
{
    var length = Math.Min(left.Length, right.Length);
    for (var i = 0; i < length; i++)
    {
        if (left[i] != right[i] && left[i] != '?' && right[i] != '?')
            return false;
    }

    return true;
}
