using System.Diagnostics;

Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var instructions = new List<IInstruction>();
foreach (var line in lines)
{
    var parts = line[6..].Split(" if ");
    var equation = parts[0];
    
    IInstruction instruction;
    
    if (equation.StartsWith("acc"))
    {
        var operand = long.Parse(equation[6..]);
        var operation = equation[4];
        if (operation == '+')
        {
            instruction = new AddInstruction(operand);
        }
        else
        {
            throw new UnreachableException();
        }
    }
    else
    {
        var space = equation.IndexOf(' ');
        var operand = long.Parse(equation[..space]);
        var operation = equation[space + 1];
        if (operation == '+')
        {
            instruction = new AddInstruction(operand);
        }
        else
        {
            instruction = new SubInstruction(operand);
        }
    }

    if (parts.Length == 2)
    {
        var condition = parts[1];
        var comparator = condition[4] == '<' ? Comparator.Lt : Comparator.Gt;
        var comparedValue = long.Parse(condition[6..]);
        instruction = new ConditionalInstruction(instruction, comparator, comparedValue);
    }
    
    instructions.Add(instruction);
}

var part1 = instructions.Aggregate(2026L, (current, instruction) => instruction.Run(current));
Console.WriteLine($"Part 1: {part1}");

var ranges = new List<LongRange> { new(2026L, 2026L) };

instructions.Reverse();
foreach (var instruction in instructions)
{
    var newRanges = new List<LongRange>();
    foreach (var range in ranges)
    {
        var result = instruction.RunInverted(range);
        newRanges.AddRange(result);
    }
    newRanges.Sort((a, b) => a.Low.CompareTo(b.Low));
    
    ranges.Clear();
    
    var leftRange = newRanges[0];
    for (var i = 1; i < newRanges.Count; i++)
    {
        var rightRange = newRanges[i];
        if (leftRange.TryMerge(rightRange, out var merged))
        {
            leftRange = merged;
        }
        else
        {
            ranges.Add(leftRange);
            leftRange = rightRange;
        }
    }
    
    ranges.Add(leftRange);
}

Console.WriteLine($"Part 2: {ranges.Sum(range => range.Size)}");

internal interface IInstruction
{
    long Run(long acc);
    List<LongRange> RunInverted(LongRange range);
}

internal record ConditionalInstruction(IInstruction Instruction, Comparator Comparator, long ComparedValue) : IInstruction
{
    public long Run(long acc)
    {
        if (Comparator == Comparator.Lt && acc < ComparedValue || Comparator == Comparator.Gt && acc > ComparedValue)
            return Instruction.Run(acc);

        return acc;
    }

    public List<LongRange> RunInverted(LongRange range)
    {
        var (low, high) = range;
        var (newLow, newHigh) = Instruction.RunInverted(range)[0];

        if (Comparator == Comparator.Lt)
        {
            low = Math.Max(low, ComparedValue);
            newHigh = Math.Min(newHigh, ComparedValue - 1);
        }
        else
        {
            high = Math.Min(high, ComparedValue);
            newLow = Math.Max(newLow, ComparedValue + 1);
        }

        var newRanges = new List<LongRange>();
        
        if (low <= high)
        {
            newRanges.Add(new LongRange(low, high));
        }

        if (newLow <= newHigh)
        {
            newRanges.Add(new LongRange(newLow, newHigh));
        }
        
        return newRanges;
    }
}

internal record AddInstruction(long Operand) : IInstruction
{
    public long Run(long acc) => acc + Operand;
    
    public List<LongRange> RunInverted(LongRange range)
    {
        var (low, high) = range;
        return [new LongRange(low - Operand, high - Operand)];
    }
}

internal record SubInstruction(long Operand) : IInstruction
{
    public long Run(long acc) => Operand - acc;
    
    public List<LongRange> RunInverted(LongRange range)
    {
        var (low, high) = range;
        return [new LongRange(Operand - high, Operand - low)];
    }
}

internal enum Comparator
{
    Gt,
    Lt,
}

internal readonly record struct LongRange(long Low, long High)
{
    internal long Size => High - Low + 1;
    
    internal bool TryMerge(LongRange other, out LongRange merged)
    {
        merged = new LongRange(0, 0);
        
        var left = Low < other.Low ? this : other;
        var right = Low < other.Low ? other : this;

        if (left.High < right.Low - 1)
            return false;
        
        merged = left with { High = Math.Max(left.High, right.High) };
        return true;
    }
}
