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

var context = new Context();
var solver = context.MkSolver();
var variables = new Dictionary<string, Node>();

foreach (var line in lines)
{
    var match = fixedNodePattern.Match(line);
    if (match.Success)
    {
        var name = match.Groups["name"].Value;
        var x = int.Parse(match.Groups["x"].Value);
        var y = int.Parse(match.Groups["y"].Value);
        
        var node = GetOrCreateNode(name);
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
        
        var node = GetOrCreateNode(name);
        var referenceNode = GetOrCreateNode(reference);
        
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
        
        var node = GetOrCreateNode(name);
        var leftNode = GetOrCreateNode(left);
        var rightNode = GetOrCreateNode(right);
        
        solver.Assert(context.MkEq(node.X, leftNode.X + (rightNode.X - leftNode.X) / 2));
        solver.Assert(context.MkEq(node.Y, leftNode.Y + (rightNode.Y - leftNode.Y) / 2));

        continue;
    }
    
    throw new  UnreachableException($"Could not match line: {line}");
}

if (solver.Check() != Status.SATISFIABLE)
{
    throw new UnreachableException($"Unreachable code: {solver.Check()}");
}

var model = solver.Model;

Console.WriteLine($"Part 1: {GetOrCreateNode("SHOVEL").ToString(model)}");
Console.WriteLine($"Part 2: {GetOrCreateNode("X").ToString(model)}");

return;

Node GetOrCreateNode(string name)
{
    if (variables.TryGetValue(name, out var value))
        return value;

    var node = new Node(context, name);
    variables.Add(name, node);
    return node;
}

ArithExpr CreateConstant(int value) => context.MkReal(value);

internal class Node(Context context, string name)
{
    public ArithExpr X { get; } = context.MkRealConst($"{name}_x");
    public ArithExpr Y { get; } = context.MkRealConst($"{name}_y");

    public string ToString(Model model)
    {
        var x = ToInt(model, X);
        var y = ToInt(model, Y);
        return $"{x},{y}";
    }

    private static int ToInt(Model model, ArithExpr expr)
    {
        if (model.Eval(expr, true) is not RatNum value)
            throw new UnreachableException($"Unreachable code: {expr}");

        return (int)(value.Numerator.Int64 / value.Denominator.Int64);
    }
}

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
