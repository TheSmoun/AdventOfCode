Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var seed = lines[0][6..];
var seedLength = seed.Length;
var passwordStart = int.Parse(lines[1].AsSpan()[16..]);
var passwordLength = int.Parse(lines[2].AsSpan()[17..]);

Console.WriteLine($"Part 1: {BuildPassword(passwordStart)}");
Console.WriteLine($"Part 2: {BuildPassword(passwordStart + 100_000_000_000_000L)}");

return;

string BuildPassword(long start)
{
    var password = new char[passwordLength];
    var end = start + passwordLength;
    var j = 0;
    for (var i = start; i < end; i++)
    {
        password[j++] = GetCharAt(i - 1);
    }
    
    return new string(password);
}

char GetCharAt(long index)
{
    while (index >= seedLength)
    {
        var k = index - seedLength;
        var n = (long)((-1 + Math.Sqrt(1 + 8 * k)) / 2);
        var lastInBlock = (n + 1) * (n + 2) / 2 - 1;
        var distanceToEnd = lastInBlock - k;
        index = n + distanceToEnd;
    }
    
    return seed[(int)index];
}
