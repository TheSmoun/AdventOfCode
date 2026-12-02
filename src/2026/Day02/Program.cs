Console.WriteLine("GO");

#if DEBUG
var lines = File.ReadAllLines("input.txt");
#else
    using var reader = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);
    var lines = reader.ReadToEnd().TrimEnd('\n').Split('\n');
#endif

const string pattern = "roygbv";
const int length = 6;

var instructions = lines[0];
var index = 0;
var distance = 0;

for (var i = 0; i < instructions.Length; i++)
{
    var instruction = instructions[i];
    var nextIndex = pattern.IndexOf(instruction);

    distance += nextIndex - index;

    if (nextIndex <= index)
    {
        distance += length;
    }
    
    index = nextIndex;
}

Console.WriteLine("Part 1: " + distance);

var instructionGroups = instructions.GroupBy(x => x).ToList();

distance = 0;
index = 0;

AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'r'));
AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'v'));
AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'b'));
AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'g'));
AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'y'));
AddDistance(instructionGroups.FirstOrDefault(x => x.Key == 'o'));

Console.WriteLine("Part 2: " + distance);

return;

void AddDistance(IGrouping<char, char>? group)
{
    if (group is null)
        return;
    
    var nextIndex = pattern.IndexOf(group.Key);
    distance += (group.Count() - 1) * length;
    distance += nextIndex - index;
    if (nextIndex <= index)
    {
        distance += length;
    }
    
    index = nextIndex;
}
