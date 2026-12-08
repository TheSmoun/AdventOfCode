Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var chars = new LinkedList<char>(lines[0][6..].ToCharArray());
var passwordStart = int.Parse(lines[1].AsSpan()[16..]);
var passwordLength = int.Parse(lines[2].AsSpan()[17..]);
var requiredChars = passwordStart + passwordLength + 1;

var step = 1;
while (chars.Count < requiredChars)
{
    var list = new LinkedList<char>();
    var count = step;

    var chr = chars.At(step - 1);
    while (count-- > 0 && chr is not null)
    {
        list.AddFirst(chr.Value);
        chr = chr.Next;
    }

    foreach (var c in list)
    {
        chars.AddLast(c);
    }

    step++;
}

var part1 = string.Join("", chars.Skip(passwordStart - 1).Take(passwordLength));

Console.WriteLine($"Part 1: {part1}");

internal static class Utils
{
    internal static LinkedListNode<char>? At(this LinkedList<char> chars, int index)
    {
        var node = chars.First;
        while (index-- > 0)
        {
            node = node?.Next;
        }
        
        return node;
    }
}
