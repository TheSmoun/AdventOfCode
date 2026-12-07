using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.Z3;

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

var context = new Context();
var solver = context.MkSolver();

var variables = new Dictionary<string, (ArithExpr X, ArithExpr Y)>();

foreach (var line in lines)
{
    var match = fixedNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var x = int.Parse(match.Groups["x"].Value);
        var y = int.Parse(match.Groups["y"].Value);
        
        var node = GetOrCreateVariable(name);
        solver.Assert(context.MkEq(node.X, CreateConstant(x)));
        solver.Assert(context.MkEq(node.Y, CreateConstant(y)));
        
        continue;
    }
    
    match = offsetNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var reference = match.Groups["reference"].Value;
        var xOffset = int.Parse(match.Groups["xOffset"].Value);
        var yOffset = int.Parse(match.Groups["yOffset"].Value);
        
        var node = GetOrCreateVariable(name);
        var referenceNode = GetOrCreateVariable(reference);
        
        solver.Assert(context.MkEq(node.X, referenceNode.X + CreateConstant(xOffset)));
        solver.Assert(context.MkEq(node.Y, referenceNode.Y + CreateConstant(yOffset)));

        continue;
    }
    
    match = betweenNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var left = match.Groups["left"].Value;
        var right = match.Groups["right"].Value;
        
        var node = GetOrCreateVariable(name);
        var leftNode = GetOrCreateVariable(left);
        var rightNode = GetOrCreateVariable(right);
        
        solver.Assert(context.MkEq(node.X, leftNode.X + (rightNode.X - leftNode.X) / 2));
        solver.Assert(context.MkEq(node.Y, leftNode.Y + (rightNode.Y - leftNode.Y) / 2));
    }
    
    throw new  UnreachableException($"Could not match line: {line}");
}

if (solver.Check() != Status.SATISFIABLE)
{
    throw new UnreachableException($"Unreachable code: {solver.Check()}");
}

var model = solver.Model;
var target = GetOrCreateVariable("X");

Console.WriteLine($"Part 2: {ToInt(target.X)},{ToInt(target.Y)}");

return;

(ArithExpr X, ArithExpr Y) GetOrCreateVariable(string name)
{
    if (variables.TryGetValue(name, out var value))
        return value;

    var x = context.MkRealConst($"{name}_x");
    var y = context.MkRealConst($"{name}_y");
    variables.Add(name, (x, y));
    return (x, y);
}

ArithExpr CreateConstant(int value) => context.MkReal(value);

int ToInt(ArithExpr expr)
{
    if (model.Eval(expr, true) is not RatNum value)
        throw new UnreachableException($"Unreachable code: {expr}");

    return (int)(value.Numerator.Int64 / value.Denominator.Int64);
}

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
