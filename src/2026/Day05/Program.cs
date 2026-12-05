Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

var instructions = lines[0].Split(' ');
var buttons = new List<Button>();

foreach (var instruction in instructions)
{
    if (instruction.Length == 3)
    {
        buttons.Add(new AddButton(instruction));
    }
    else if (instruction.Length == 4)
    {
        if (instruction[1] == '*')
        {
            buttons.Add(new MulButton(instruction));
        }
        else if (instruction[1] == '/')
        {
            buttons.Add(new DivButton(instruction));
        }
    }
    else if (instruction[2] == '-')
    {
        buttons.Add(new ReplaceButton(instruction));
    }
    else if (instruction[1] == 'o')
    {
        buttons.Add(new OctButton(instruction));
    }
    else if (instruction[1] == 'b')
    {
        buttons.Add(new BkspButton(instruction));
    }
}

var part1 = new HashSet<int>();

foreach (var button1 in buttons)
{
    foreach (var button2 in buttons)
    {
        foreach (var button3 in buttons)
        {
            var number = button3.Press(button2.Press(button1.Press(0)));
            part1.Add(number);
        }
    }
}

Console.WriteLine($"Part 1: {part1.Sum()}");

var part2 = new HashSet<int>();
PressButtons(0);

Console.WriteLine($"Part 2: {part2.Sum()}");

return;

void PressButtons(int state)
{
    foreach (var button in buttons)
    {
        var number = button.Press(state);
        if (part2.Add(number))
        {
            PressButtons(number);
        }
    }
}

internal abstract class Button(string label)
{
    internal abstract int Press(int state);

    protected static int Clamp(int state, int newValue)
    {
        return newValue > 9999 ? state : newValue;
    }
    
    public override string ToString()
    {
        return label;
    }
}

internal class AddButton(string label) : Button(label)
{
    private readonly int _digit = label[1] - '0';

    internal override int Press(int state)
    {
        return Clamp(state, state * 10 + _digit);
    }
}

internal class MulButton(string label) : Button(label)
{
    private readonly int _digit = label[2] - '0';
    
    internal override int Press(int state)
    {
        return Clamp(state, state * _digit);
    }
}

internal class DivButton(string label) : Button(label)
{
    private readonly int _digit = label[2] - '0';
    
    internal override int Press(int state)
    {
        return state / _digit;
    }
}

internal class ReplaceButton(string label) : Button(label)
{
    private readonly char _firstChar = label[1];
    private readonly char _secondChar = label[4];
    
    internal override int Press(int state)
    {
        return int.Parse(state.ToString().Replace(_firstChar, _secondChar));
    }
}

internal class OctButton(string label) : Button(label)
{
    internal override int Press(int state)
    {
        return Clamp(state, int.Parse(Convert.ToString(state, 8)));
    }
}

internal class BkspButton(string label) : Button(label)
{
    internal override int Press(int state)
    {
        return state / 10;
    }
}
