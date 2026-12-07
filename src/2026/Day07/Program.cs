using System.Diagnostics;
using System.Text.RegularExpressions;

var fixedNodePattern = Utils.FixedNodePattern();
var offsetNodePattern = Utils.OffsetNodePattern();
var betweenNodePattern = Utils.BetweenNodePattern();

Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var nodes = new Dictionary<string, Node>();

foreach (var line in lines)
{
    var match = fixedNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var node = nodes.GetOrAdd(name, new Node(name));
        node.X = int.Parse(match.Groups["x"].Value);
        node.Y = int.Parse(match.Groups["y"].Value);
        
        continue;
    }
    
    match = offsetNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var reference = match.Groups["reference"].Value;
        var xOffset = int.Parse(match.Groups["xOffset"].Value);
        var yOffset = int.Parse(match.Groups["yOffset"].Value);
        
        var node = nodes.GetOrAdd(name, new Node(name));
        node.Relations.Add(new OffsetRelation(reference, xOffset, yOffset));

        var referenceNode = nodes.GetOrAdd(reference, new Node(reference));
        referenceNode.Relations.Add(new OffsetRelation(name, -xOffset, -yOffset));
        
        continue;
    }
    
    match = betweenNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var node = nodes.GetOrAdd(name, new Node(name));
        var left = match.Groups["left"].Value;
        var right = match.Groups["right"].Value;
        
        node.Relations.Add(new BetweenRelation(left, right));
        
        continue;
    }

    throw new UnreachableException($"Could not match line: {line}");
}

var queue = new Queue<Node>(nodes.Values);

while (queue.Count > 0 && !nodes["SHOVEL"].HasKnownCoordinates)
{
    var node = queue.Dequeue();
    if (node.HasKnownCoordinates || node.Relations.Count == 0)
        continue;
    
    foreach (var relation in node.Relations)
    {
        if (relation is OffsetRelation offsetRelation)
        {
            if (!nodes.TryGetValue(offsetRelation.Reference, out var referenceNode) || !referenceNode.HasKnownCoordinates)
                continue;
            
            node.X = referenceNode.X + offsetRelation.XOffset;
            node.Y = referenceNode.Y + offsetRelation.YOffset;
        }
        else if (relation is BetweenRelation betweenRelation)
        {
            if (!nodes.TryGetValue(betweenRelation.Left, out var leftNode) || !nodes.TryGetValue(betweenRelation.Right, out var rightNode))
                continue;
            
            if (!leftNode.HasKnownCoordinates || !rightNode.HasKnownCoordinates)
                continue;
            
            node.X = leftNode.X + (rightNode.X - leftNode.X) / 2;
            node.Y = leftNode.Y + (rightNode.Y - leftNode.Y) / 2;
        }
    }
    
    if (!node.HasKnownCoordinates)
        queue.Enqueue(node);
}

var shovelNode = nodes["SHOVEL"];

Console.WriteLine($"Part 1: {shovelNode.X},{shovelNode.Y}");

var x = 0;
var y = 0;

var knownNodes = nodes.Values.Where(n => n.HasKnownCoordinates).ToList();

foreach (var node in knownNodes)
{
    var nodeX = node.X;
    var nodeY = node.Y;

    if (knownNodes.Any(n => n.X == nodeX - 1 && n.Y == nodeY - 1)
        && knownNodes.Any(n => n.X == nodeX + 1 && n.Y == nodeY - 1)
        && knownNodes.Any(n => n.X == nodeX - 1 && n.Y == nodeY + 1)
        && knownNodes.Any(n => n.X == nodeX + 1 && n.Y == nodeY + 1))
    {
        x = nodeX;
        y = nodeY;
        break;
    }
}

Console.WriteLine($"Part 2: {x},{y}");

internal sealed class Node(string name)
{
    public string Name { get; } = name;
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;
    public bool HasKnownCoordinates => X > -1 && Y > -1;
    public List<INodeRelation> Relations { get; } = [];
}

internal interface INodeRelation;
internal record OffsetRelation(string Reference, int XOffset, int YOffset) : INodeRelation;
internal record BetweenRelation(string Left, string Right) : INodeRelation;

internal static partial class Utils
{
    [GeneratedRegex("^(?<name>[A-Z]+) is at (?<x>[0-9]+),(?<y>[0-9]+)$")]
    public static partial Regex FixedNodePattern();

    [GeneratedRegex("^(?<name>[A-Z]+) is (?<xOffset>[-+][0-9]+),(?<yOffset>[-+][0-9]+) from (?<reference>[A-Z]+)$")]
    public static partial Regex OffsetNodePattern();
    
    [GeneratedRegex("^(?<name>[A-Z]+) is between (?<left>[A-Z]+) and (?<right>[A-Z]+)$")]
    public static partial Regex BetweenNodePattern();
    
    public static TValue GetOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
    {
        if (dictionary.TryGetValue(key, out var val))
            return val;
        
        dictionary.Add(key, value);
        return value;
    }
}
